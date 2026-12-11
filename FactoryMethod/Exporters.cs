using System.Text.Json;

namespace Cdm.DesignPatterns;

public interface IConsumerPayload { }
public sealed record AutoBillingPayload(string PolicyNumber,
    string InsuredName, int VehicleCount) : IConsumerPayload;
public sealed record ClaimsPolicyPayload(string PolicyNumber,
    string PartyMasterId) : IConsumerPayload;

public abstract class CanonicalPolicyExporter
{
    public string Export(CanonicalPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        var payload = CreatePayload(policy);
        return JsonSerializer.Serialize(payload, payload.GetType());
    }

    protected abstract IConsumerPayload CreatePayload(CanonicalPolicy policy);
}

public sealed class CommercialAutoBillingExporter : CanonicalPolicyExporter
{
    protected override IConsumerPayload CreatePayload(CanonicalPolicy p)
        => new AutoBillingPayload(p.PolicyNumber, p.Insured.Name, p.VehicleCount);
}

public sealed class ClaimsPolicyExporter : CanonicalPolicyExporter
{
    protected override IConsumerPayload CreatePayload(CanonicalPolicy p)
        => new ClaimsPolicyPayload(p.PolicyNumber, p.Insured.MasterId);
}
