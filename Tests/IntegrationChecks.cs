using System.Text.Json;

namespace Cdm.DesignPatterns;

internal static class IntegrationChecks
{
    public static void Run()
    {
        int passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new Exception($"FAIL: {name}");
            Console.WriteLine($"PASS: {name}");
            passed++;
        }
        void Reject(Action action, string name)
        {
            try { action(); }
            catch (InvalidOperationException) { Check(true, name); return; }
            throw new Exception($"FAIL: {name}");
        }

        void RejectNull(Action action, string name)
        {
            try { action(); }
            catch (ArgumentNullException) { Check(true, name); return; }
            throw new Exception($"FAIL: {name}");
        }

        var source = new DuckCreekPolicy("POL-DEMO-1", new DateOnly(2027, 1, 1), 3);
        var contact = new MdmContact("MDM-42", "Example Company", "DEMO-TAX-ID");
        var builder = new CanonicalPolicyBuilder(source, contact)
            .WithCoverage("AUTO-LIABILITY").WithEnrichedAddress("Example address");
        var p = builder.Build();
        Check(p.PolicyNumber == source.Number && p.Insured.MasterId == contact.MasterId,
            "Builder copies core policy and party data");
        Check(p.Insured.VerifiedAddress == "Example address" && p.CoverageCode == "AUTO-LIABILITY",
            "Builder includes optional enrichment and coverage");
        var minimal = new CanonicalPolicyBuilder(source, contact).Build();
        Check(minimal.Insured.VerifiedAddress is null && minimal.CoverageCode is null,
            "Builder allows absent optional data and does not leak prior state");
        Reject(() => builder.Build(), "Builder rejects a second build");
        Reject(() => builder.WithCoverage("OTHER"), "Builder rejects mutation after build");
        Reject(() => new CanonicalPolicyBuilder(source with { Number = "" }, contact).Build(), "Missing policy number");
        Reject(() => new CanonicalPolicyBuilder(source with { EffectiveDate = default }, contact).Build(), "Missing effective date");
        Reject(() => new CanonicalPolicyBuilder(source with { VehicleCount = -1 }, contact).Build(), "Negative vehicle count");
        Reject(() => new CanonicalPolicyBuilder(source, contact with { MasterId = "" }).Build(), "Missing master party ID");
        Reject(() => new CanonicalPolicyBuilder(source, contact with { LegalName = " " }).Build(), "Missing legal name");

        using var billing = JsonDocument.Parse(new CommercialAutoBillingExporter().Export(p));
        using var claims = JsonDocument.Parse(new ClaimsPolicyExporter().Export(p));
        Check(billing.RootElement.GetProperty("VehicleCount").GetInt32() == 3 &&
            billing.RootElement.GetProperty("InsuredName").GetString() == "Example Company",
            "Factory Method produces billing payload");
        Check(claims.RootElement.GetProperty("PartyMasterId").GetString() == "MDM-42" &&
            !claims.RootElement.TryGetProperty("VehicleCount", out _), "Factory Method produces different claims payload");
        Check(!billing.RootElement.TryGetProperty("FEIN", out _) &&
            !claims.RootElement.TryGetProperty("FEIN", out _), "Consumer payloads omit FEIN");

        var context = new ExportContext(p, "LEG-200");
        IIntegrationModelFactory legacy = new LegacyModelFactory();
        IIntegrationModelFactory modern = new ModernModelFactory();
        var lp = (LegacyParty)legacy.CreateParty(context);
        var lpol = (LegacyPolicy)legacy.CreatePolicy(context);
        var mp = (ModernParty)modern.CreateParty(context);
        var mpol = (ModernPolicy)modern.CreatePolicy(context);
        Check(lp.CustomerId == lpol.CustomerId && lp.CustomerId == "LEG-200", "Legacy family shares resolved legacy ID");
        Check(mp.MasterId == mpol.PartyMasterId && mp.MasterId == "MDM-42", "Modern family shares enterprise ID");
        Check(lp.CustomerId != mpol.PartyMasterId, "Mixing families would produce an unmatched ID in this example");
        Reject(() => legacy.CreateParty(new ExportContext(p)), "Legacy party creation rejects unresolved ID");
        Reject(() => legacy.CreatePolicy(new ExportContext(p)), "Legacy policy creation rejects unresolved ID");
        Reject(() => builder.WithEnrichedAddress("other"), "Builder rejects address changes after build");
        Check(!billing.RootElement.TryGetProperty("VerifiedAddress", out _) &&
            !claims.RootElement.TryGetProperty("VerifiedAddress", out _), "Consumer payloads omit verified address");
        Check(billing.RootElement.EnumerateObject().Count() == 3 &&
            claims.RootElement.EnumerateObject().Count() == 2, "Payloads contain only intended fields");
        Check(billing.RootElement.GetProperty("PolicyNumber").GetString() == p.PolicyNumber &&
            claims.RootElement.GetProperty("PolicyNumber").GetString() == p.PolicyNumber, "Exports retain policy identity");
        Check(mpol.EffectiveDate == p.EffectiveDate && lpol.Number == p.PolicyNumber &&
            mpol.Number == p.PolicyNumber, "Abstract Factory maps policy details");
        Reject(() => legacy.CreateParty(new ExportContext(p, " ")), "Legacy factory rejects blank ID");
        RejectNull(() => new CanonicalPolicyBuilder(null!, contact), "Builder rejects null policy");
        RejectNull(() => new CanonicalPolicyBuilder(source, null!), "Builder rejects null contact");
        RejectNull(() => new CommercialAutoBillingExporter().Export(null!), "Exporter rejects null canonical policy");
        Console.WriteLine($"{passed} checks passed.");
    }
}
