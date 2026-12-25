# Code signing policy

[StarrLightt01](https://github.com/StarrLightt01) is the maintainer, committer, reviewer and release approver. Changes from contributors require maintainer review. The maintainer must inspect the exact commit and manually approve every signing request in SignPath. Use MFA on both services.

Version 0.1.0 is unsigned. The following attribution applies only to releases signed through the Foundation after acceptance.

Free code signing provided by [SignPath.io](https://signpath.io), certificate by [SignPath Foundation](https://signpath.org).

[Privacy policy](README.md#privacy). Starlight Companions does not transmit data to other systems.

## Cloud setup

1. After Foundation approval, confirm the new Starlight Companions name and executable are covered by the Echo Desktop Moth application. Then follow the [SignPath GitHub setup](https://docs.signpath.io/trusted-build-systems/github). Restrict the app to this repository. Bind the production signing policy to GitHub Actions, this repository, main and the Windows workflow. Configure the default artifact as a ZIP containing only StarlightCompanions.exe for Authenticode signing with timestamping and manual approval.
2. In GitHub Settings > Secrets and variables > Actions, add SIGNPATH_API_TOKEN as a submitter-only secret. Set variables SIGNPATH_ORGANIZATION_ID, SIGNPATH_PROJECT_SLUG and SIGNPATH_SIGNING_POLICY_SLUG. Never put credentials in commits or chat.
3. The first signed release is triggered by a single main-branch commit with the exact message `Request signed Starlight Companions v0.3.0` after onboarding. It should add only the public release request file .github/starlight-v0.3.0.md. Subsequent releases use Actions > Starlight Companions Windows > Run workflow on main with signing and publishing checked and an unused version.
4. Review the source and approve in SignPath within five hours. If the job times out, check the signing request and release status before retrying. A failed signing job cannot publish an unsigned fallback.
5. GitHub checks the publisher, timestamp and Authenticode status, publishes the executable and its SHA-256 checksum, then downloads and verifies both. Users can confirm with Get-FileHash and Get-AuthenticodeSignature in PowerShell.
