namespace Cdm.DesignPatterns;

public sealed record ExportContext(CanonicalPolicy Policy,
    string? LegacyPartyId = null);
public interface IPartyModel { }
public interface IPolicyModel { }
public sealed record LegacyParty(string CustomerId, string Name) : IPartyModel;
public sealed record LegacyPolicy(string Number, string CustomerId) : IPolicyModel;
public sealed record ModernParty(string MasterId, string Name) : IPartyModel;
public sealed record ModernPolicy(string Number, DateOnly EffectiveDate,
    string PartyMasterId) : IPolicyModel;

public interface IIntegrationModelFactory
{
    IPartyModel CreateParty(ExportContext context);
    IPolicyModel CreatePolicy(ExportContext context);
}

public sealed class LegacyModelFactory : IIntegrationModelFactory
{
    private static string CustomerId(ExportContext c)
        => !string.IsNullOrWhiteSpace(c.LegacyPartyId)
            ? c.LegacyPartyId!
            : throw new InvalidOperationException("Legacy party ID not resolved.");

    public IPartyModel CreateParty(ExportContext c)
        => new LegacyParty(CustomerId(c), c.Policy.Insured.Name);
    public IPolicyModel CreatePolicy(ExportContext c)
        => new LegacyPolicy(c.Policy.PolicyNumber, CustomerId(c));
}

public sealed class ModernModelFactory : IIntegrationModelFactory
{
    public IPartyModel CreateParty(ExportContext c)
        => new ModernParty(c.Policy.Insured.MasterId, c.Policy.Insured.Name);
    public IPolicyModel CreatePolicy(ExportContext c)
        => new ModernPolicy(c.Policy.PolicyNumber, c.Policy.EffectiveDate,
            c.Policy.Insured.MasterId);
}
