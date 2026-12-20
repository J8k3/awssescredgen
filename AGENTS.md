# AGENTS.md (awssescredgen)

Read the workspace root `AGENTS.md` first, including its C#/.NET section. This file covers what is specific to this repo. The repo is public.

## What this is

A small Windows Forms utility (2014) that converts an IAM user's secret access key into an Amazon SES SMTP password. One form, `KeyGenForm` (secret key, Region, password), with the derivation in `SmtpPassword.Derive`, which has no UI code. It does not store or send the key anywhere.

- Project: `AWS.SMTP.CredentialGenerator.csproj` (SDK-style, `net10.0-windows`, `UseWindowsForms`, nullable enabled), solution `AWS.SMTP.CredentialGenerator.sln`. No NuGet dependencies.
- The algorithm is the version 4 derivation from the SES Developer Guide (https://docs.aws.amazon.com/ses/latest/dg/smtp-credentials.html): an HMAC-SHA256 key chain over date `11111111`, the Region, `ses`, `aws4_request`, then `SendRawEmail`, prefixed with `0x04` and base64-encoded. Passwords are Region-specific. Until 2026-12-20 the tool produced the old version 2 password (one HMAC of `SendRawEmail`, prefix `0x02`), which the guide no longer documents.
- Verified 2026-12-20: `SmtpPassword.Derive` gives the same output as the guide's Python reference for the guide's example key in us-east-1, us-west-2 and eu-west-1 (compiled on macOS in a scratch console project). Not verified with a live SMTP login. If you change the algorithm, compare it against that page again, not from memory.
- The Region list in the form is the guide's list of Regions with an SMTP endpoint; the box is editable for Regions not listed.
- Never commit a real access key or secret, even in a test.

## Building

Needs the .NET 10 SDK. It runs only on Windows. On macOS or Linux it builds with Windows targeting turned on:

```
dotnet build AWS.SMTP.CredentialGenerator.csproj -c Release -p:EnableWindowsTargeting=true
```

Verified on macOS (2026-12-20): 0 warnings, 0 errors. The app itself has not been run since the move to .NET 10 (no Windows machine).

There are no tests and no CI workflow. If you add tests (for example, pinning `GenerateCredentials` against the AWS documented example), add a CI workflow per the root `AGENTS.md`.

## Landing and releases

- Default branch `main`. Work on a branch, open a PR and merge it; with no CI, the local build is the check.
- There are no releases. If one is ever published, its assets must carry a GitHub artifact attestation as the root `AGENTS.md` describes, and tag only when I say so.
