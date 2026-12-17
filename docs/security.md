# Security model

This document complements the root [SECURITY.md](../SECURITY.md), which defines reporting and disclosure policy.

## Runtime exposure

Production code performs no network, file, database, process, browser, or logging operations. It receives caller strings and returns constructed XPath strings.

## Trust boundary

The caller controls selector input and the document against which the output may later be evaluated. Direct interpolation means untrusted values can alter XPath syntax or selection semantics if passed without suitable caller-side handling.

## Maintenance considerations

Changes involving escaping, validation, external integrations, or logging require security review and updated tests. Do not place secrets or personal data in selector examples or test output.

## Automated scanning

The [Security workflow](../.github/workflows/security.yml) runs on pushes and pull requests targeting `master` and on a weekly schedule. It restores dependencies, checks NuGet package references (including transitive dependencies) for known vulnerabilities, and runs CodeQL analysis for C#. Results are published to the repository Security tab and the workflow page.

[Dependabot](../.github/dependabot.yml) opens weekly pull requests to keep NuGet package references current; each pull request is validated by the [`.NET` workflow](../.github/workflows/dotnet.yml).