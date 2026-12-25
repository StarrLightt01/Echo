# Release and signing

The maintainer is [StarrLightt01](https://github.com/StarrLightt01). Only reviewed main-branch builds should be released. The project does not yet have a SignPath certificate.

1. In Actions, select Echo Windows and run the workflow on main. For the first public release enable release, leave sign off and use v0.1.0.
2. Review [Foundation requirements](https://signpath.org/terms) and [apply](https://signpath.org/apply) with the public executable release URL. Enable account MFA. After acceptance, document the approved signing policy, team roles, required attribution and privacy commitments on the download page.
3. Follow [SignPath GitHub setup](https://docs.signpath.io/trusted-build-systems/github). Restrict its GitHub App to this repository. Configure GitHub.com as the trusted build system and restrict the policy to this repository, main and the Windows workflow. Configure the default artifact as a ZIP containing only Echo.exe for Authenticode signing with timestamping. Require approval for production signing.
4. In repository Settings > Secrets and variables > Actions, add the submitter-only secret SIGNPATH_API_TOKEN. Set variables SIGNPATH_ORGANIZATION_ID, SIGNPATH_PROJECT_SLUG and SIGNPATH_SIGNING_POLICY_SLUG from the approved account. Never commit credentials.
5. Run the workflow on main with sign enabled and release disabled to verify integration. Review the exact commit before approving in SignPath. For publication enable both inputs with a fresh version. A failed signing request blocks publication.
6. Compare Get-FileHash .\Echo.exe with SHA256SUMS.txt and inspect Get-AuthenticodeSignature .\Echo.exe for Valid status and the expected publisher on signed releases.
