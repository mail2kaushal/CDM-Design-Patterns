using System.Text.Json;

namespace Cdm.DesignPatterns;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Contains("--test", StringComparer.Ordinal))
        {
            IntegrationChecks.Run();
            return;
        }

        // Simulated source data. Retrieval, identity matching, and reuse checks
        // are assumed to have been performed by the integration service.
        var source = new DuckCreekPolicy("CA-10001", new DateOnly(2027, 1, 1), 10);
        var contact = new MdmContact("MDM-42", "Example Transportation LLC", "DEMO-FEIN");
        var policy = new CanonicalPolicyBuilder(source, contact)
            .WithEnrichedAddress("100 Example Street")
            .WithCoverage("AUTO-LIABILITY")
            .Build();

        // Factory Method: export two different payloads from the same policy.
        CanonicalPolicyExporter billing = new CommercialAutoBillingExporter();
        CanonicalPolicyExporter claims = new ClaimsPolicyExporter();
        Console.WriteLine("Billing: " + billing.Export(policy));
        Console.WriteLine("Claims:  " + claims.Export(policy));

        // Abstract Factory: use one factory and one context per export family.
        var context = new ExportContext(policy, "LEG-200");
        PrintFamily("Legacy", new LegacyModelFactory(), context);
        PrintFamily("Modern", new ModernModelFactory(), context);
    }

    private static void PrintFamily(string name, IIntegrationModelFactory factory,
        ExportContext context)
    {
        var party = factory.CreateParty(context);
        var policy = factory.CreatePolicy(context);
        // Serialize the concrete runtime types, not the marker interfaces.
        Console.WriteLine($"{name} party:  {JsonSerializer.Serialize(party, party.GetType())}");
        Console.WriteLine($"{name} policy: {JsonSerializer.Serialize(policy, policy.GetType())}");
    }
}
