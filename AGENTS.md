# AGENTS.md (awssescredgen)

Read the workspace root `AGENTS.md` first, including its C#/.NET section. This file covers what is specific to this repo. The repo is public.

## What this is

A small Windows Forms utility (2014) that converts an IAM user's secret access key into an Amazon SES SMTP password. One form, `KeyGenForm`, with the derivation in `KeyGenForm.GenerateCredentials`. It does not store or send the key anywhere.

- Project: `AWS.SMTP.CredentialGenerator.csproj` (SDK-style, `net10.0-windows`, `UseWindowsForms`, nullable enabled), solution `AWS.SMTP.CredentialGenerator.sln`. No NuGet dependencies.
- The algorithm is the original version 2 derivation: HMAC-SHA256 of `SendRawEmail` keyed by the secret, prefixed with `0x02`, base64. The SES Developer Guide now documents a different, region-specific version 4 derivation (SigV4-style key chain over date `11111111`, the region, `ses`, `aws4_request`, then `SendRawEmail`, prefixed with `0x04`): https://docs.aws.amazon.com/ses/latest/dg/smtp-credentials.html. Whether SES still accepts version 2 passwords is unverified. Before changing the algorithm, check it against that page and a live SMTP login, not from memory.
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
