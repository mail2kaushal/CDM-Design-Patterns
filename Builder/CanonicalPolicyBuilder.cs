namespace Cdm.DesignPatterns;

// One builder per policy construction. Not thread-safe or registered as a singleton.
public sealed class CanonicalPolicyBuilder
{
    private readonly DuckCreekPolicy _policy;
    private readonly MdmContact _contact;
    private string? _address;
    private string? _coverage;
    private bool _built;

    public CanonicalPolicyBuilder(DuckCreekPolicy policy, MdmContact contact)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(contact);
        _policy = policy;
        _contact = contact;
    }

    public CanonicalPolicyBuilder WithEnrichedAddress(string? address)
    {
        EnsureOpen();
        _address = address;
        return this;
    }

    public CanonicalPolicyBuilder WithCoverage(string? coverageCode)
    {
        EnsureOpen();
        _coverage = coverageCode;
        return this;
    }

    public CanonicalPolicy Build()
    {
        EnsureOpen();
        if (string.IsNullOrWhiteSpace(_policy.Number) ||
            _policy.EffectiveDate == default || _policy.VehicleCount < 0 ||
            string.IsNullOrWhiteSpace(_contact.MasterId) ||
            string.IsNullOrWhiteSpace(_contact.LegalName))
        {
            throw new InvalidOperationException("Invalid policy or party data.");
        }

        var party = new CanonicalParty(_contact.MasterId, _contact.LegalName,
            _contact.FEIN, _address);
        var result = new CanonicalPolicy(_policy.Number, _policy.EffectiveDate,
            party, _policy.VehicleCount, _coverage);
        _built = true;
        return result;
    }

    private void EnsureOpen()
    {
        if (_built)
            throw new InvalidOperationException("Use a new builder for each policy.");
    }
}
