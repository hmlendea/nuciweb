# Testing

## Strategy

The NUnit unit tests assert complete output strings from pure string-producing methods rather than partial fragments.

The [architecture-test project](../NuciWeb.ArchitectureTests/NuciWeb.ArchitectureTests.csproj) checks dependency direction, framework-only assembly references, stateless public utilities, the versioned public API, XML summaries, source-file/type correspondence, NUnit fixture structure, and project/solution configuration. ArchUnit.NET loads only the production assembly; Roslyn inspects embedded handwritten sources from all three projects. Required inputs are embedded at build time, so test execution does not depend on the current directory or a source checkout.

The suite does not constitute a complete coding-style analyser or establish runtime purity. Controller, persistence, network, and layered-application rules are inapplicable to this static selector library.

## Commands

```bash
dotnet test
```

To run only the unit-test project:

```bash
dotnet test NuciWeb.UnitTests/NuciWeb.UnitTests.csproj
```

## Coverage

The test project includes `coverlet.collector`, but is marked `ExcludeFromCodeCoverage=true` in its project file. Current tests cover every `HtmlAttributeNames` property and the principal tested `Select` methods. `ByExactValue` and `ByPartialValue` require additional dedicated tests, as noted in the root architecture document.

## Test boundaries

No browser, HTML parser, network service, database, or external process is required. Tests therefore cannot prove behaviour of a consumer's XPath engine.