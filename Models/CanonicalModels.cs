namespace Cdm.DesignPatterns;

// Illustrative contracts, not vendor schemas.
public sealed record CanonicalParty(string MasterId,
    string Name, string? FEIN, string? VerifiedAddress);
public sealed record CanonicalPolicy(string PolicyNumber,
    DateOnly EffectiveDate, CanonicalParty Insured,
    int VehicleCount, string? CoverageCode);
