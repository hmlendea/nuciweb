# Security Policy

This document describes the security policy for the NuciWeb library, including supported versions, vulnerability reporting procedures, and disclosure expectations.

## 📑 Table of Contents

- [Supported Versions](#supported-versions)
- [Reporting a Vulnerability](#reporting-a-vulnerability)
- [Scope](#scope)
- [Disclosure Policy](#disclosure-policy)
- [Dependency Updates](#dependency-updates)
- [Automated Security Scanning](#automated-security-scanning)

## 🛡️ Supported Versions

Use this table to indicate which project versions currently receive security maintenance.

| Version | Distribution Channel | Supported |
|---------|--------------------|-----------|
| Latest version | NuGet | ✅ |
| Latest version | GitHub Releases | ✅ |
| Preceding versions | Any distribution channel | ❌ |

## 🚨 Reporting a Vulnerability

Please do not disclose suspected vulnerabilities publicly before maintainers have had an opportunity to validate and remediate them.

To report a vulnerability:
- [GitHub Security Advisories](https://github.com/hmlendea/nuciweb/security/advisories)
- Contact the maintainers directly

## 📌 Scope

The original maintainers are not responsible for changes, modifications, or security issues introduced by downstream forks.

The subsequent report categories are in scope for this repository:
- NuciWeb library vulnerabilities
- Selector-construction security issues

The subsequent categories are out of scope unless explicitly stated to the contrary:
- Third-party dependency vulnerabilities
- .NET runtime vulnerabilities

## 📢 Disclosure Policy

This project follows coordinated disclosure:
1. Vulnerabilities are investigated privately.
2. A remediation plan is prepared and validated.

## 📦 Dependency Updates

[Dependabot](https://github.com/hmlendea/nuciweb/blob/master/.github/dependabot.yml) opens weekly pull requests to keep NuGet package references current. Each pull request is validated by the [`.NET`](https://github.com/hmlendea/nuciweb/actions/workflows/dotnet.yml) workflow before merge.

## 🔍 Automated Security Scanning

This repository runs automated security scans on every push and pull request targeting `master`, together with a weekly scheduled run. The scan includes:
- **Vulnerable dependency checks** NuGet package references, including transitive dependencies, are listed for known vulnerabilities.
- **CodeQL analysis** C# source is analysed for security-relevant code patterns.

Results are published to the [Security](https://github.com/hmlendea/nuciweb/security) tab and the [Actions](https://github.com/hmlendea/nuciweb/actions/workflows/security.yml) workflow page.
3. Public disclosure is published after a fix, mitigation, or agreed risk decision is available.
4. Credit is attributed in accordance with reporter preference and project policy.