namespace Cdm.DesignPatterns;

// Illustrative contracts, not vendor schemas.
public sealed record DuckCreekPolicy(string Number,
    DateOnly EffectiveDate, int VehicleCount);
public sealed record MdmContact(string MasterId,
    string LegalName, string? FEIN);
