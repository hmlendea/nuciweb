# Build and deployment

## Build

The SDK-style solution targets .NET 10 and can be built from the repository root:

```bash
dotnet build
```

## Distribution

`NuciWeb.csproj` sets `IsPackable=false`. The repository does not contain a production host, installer, container image, deployment target, or release script. Consumers use the source project or an externally managed distribution process.

## Runtime requirements

The library has no native dependency or platform-specific code. Its declared target is `net10.0`.

## Continuous integration and security scanning

The [`.NET` workflow](../.github/workflows/dotnet.yml) restores, builds, and tests pushes and pull requests targeting `master` on Linux and Windows. The [Security workflow](../.github/workflows/security.yml) restores dependencies, checks for vulnerable NuGet packages, and runs CodeQL analysis for C# on pushes and pull requests targeting `master` and on a weekly schedule. Published GitHub releases trigger package creation in [github-release.yml](../.github/workflows/github-release.yml) and NuGet publication in [nuget-release.yml](../.github/workflows/nuget-release.yml).