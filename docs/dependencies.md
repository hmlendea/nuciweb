# Dependencies

## Production dependencies

`NuciWeb/NuciWeb.csproj` has no explicit package references. Production code uses only C# language features and the `net10.0` framework-provided `string` type.

## Test dependencies

`NuciWeb.UnitTests/NuciWeb.UnitTests.csproj` references:

| Package | Role |
|---------|------|
| `NUnit` | Test framework and assertions. |
| `NUnit3TestAdapter` | Test discovery integration. |
| `Microsoft.NET.Test.Sdk` | .NET test execution infrastructure. |
| `coverlet.collector` | Coverage collection support. |
| `Moq` | Test mocking package; current tests do not require a mock boundary. |

`NuciWeb.ArchitectureTests/NuciWeb.ArchitectureTests.csproj` references:

| Package | Role |
|---------|------|
| `Microsoft.CodeAnalysis.CSharp` | Roslyn source inspection for architecture conventions. |
| `Microsoft.NET.Test.Sdk` | .NET test execution infrastructure. |
| `NUnit` | Test framework and assertions. |
| `NUnit3TestAdapter` | Test discovery integration. |
| `TngTech.ArchUnitNET.NUnit` | Architecture dependency rules. |

## Dependency direction

The test project references the production project. The production project does not reference the test project. No third-party runtime integration exists.

## Dependency updates

`/.github/dependabot.yml` configures GitHub Dependabot to check the NuGet ecosystem at the repository root on a weekly schedule, opening at most five pull requests with the `deps` commit prefix. Consequential restore, build, and test checks run through the existing `.NET` workflow on every pull request.