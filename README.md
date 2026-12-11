# Beyond Canonical Data Models — Part 2

An illustrative C# implementation of Factory Method, Abstract Factory and Builder in a commercial insurance integration. All patterns use the same canonical model and the same policy instance in the demonstration. This is not a real vendor schema or production insurance implementation. All names and identifiers in the sample are fictional.

## Requirements

- .NET 10 SDK
- No third-party NuGet packages

## Build and run

From the repository root:

```sh
dotnet build Cdm.DesignPatterns.csproj --configuration Release
dotnet run --project Cdm.DesignPatterns.csproj --configuration Release --no-build
dotnet run --project Cdm.DesignPatterns.csproj --configuration Release --no-build -- --test
```

The last command runs the built-in integration assertion harness; a failed assertion exits with an error. This is not an xUnit or MSTest project, and `dotnet test` is not the test command. The included GitHub Actions workflow runs all three steps on pushes and pull requests. Compilation and execution must be confirmed by a successful workflow or local run; they have not been executed in the source-generation environment.

## Code layout

| File | Role |
| --- | --- |
| `Models/CanonicalModels.cs` | Shared canonical Party and Policy records, declared once |
| `Models/SourceModels.cs` | Illustrative Duck Creek and MDM source contracts |
| `Builder/CanonicalPolicyBuilder.cs` | Staged construction, basic validation, single-use lifecycle |
| `FactoryMethod/Exporters.cs` | Common export operation and concrete Billing / Claims payload creation |
| `AbstractFactory/IntegrationFactories.cs` | Legacy / modern families with matching identifiers |
| `Program.cs` | Single entry point and integrated demo |
| `Tests/IntegrationChecks.cs` | Dependency-free assertion harness |

## Expected demo output (not an observed execution result)

```text
Billing: {"PolicyNumber":"CA-10001","InsuredName":"Example Transportation LLC","VehicleCount":10}
Claims:  {"PolicyNumber":"CA-10001","PartyMasterId":"MDM-42"}
Legacy party:  {"CustomerId":"LEG-200","Name":"Example Transportation LLC"}
Legacy policy: {"Number":"CA-10001","CustomerId":"LEG-200"}
Modern party:  {"MasterId":"MDM-42","Name":"Example Transportation LLC"}
Modern policy: {"Number":"CA-10001","EffectiveDate":"2027-01-01","PartyMasterId":"MDM-42"}
```

## Architectural boundaries

- Source retrieval, identity resolution, the legacy ID lookup, third-party licensing/freshness decisions and storage are outside these patterns. The demo supplies resolved values.
- The builder is single-use after success and is not thread-safe. Its validation is illustrative, not full insurance validation.
- Factory Method delegates payload construction to concrete creators. Routing and destination validation are separate.
- Abstract Factory uses one factory and context per family. The interfaces do not prevent mixing families at compile time. Validate destination contracts before sending.
- Only the selected fields are exported. FEIN and verified address are not emitted in the sample exports. Real data governance must also enforce authorization, retention and provenance.

Review and test all code before using it or publishing it. No license is assigned here; the repository owner should choose a license if desired.
