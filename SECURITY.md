# Security Policy

## Supported versions

Security fixes are developed against the latest code on the `master` branch. If you use an older commit or fork, update to the latest supported code before reporting an issue.

## Reporting a vulnerability

Please do **not** publish exploitable vulnerability details, credentials, tokens, private customer data, or proof-of-concept attacks in a public GitHub issue.

Use GitHub's **Report a vulnerability** option on the repository's Security tab when private vulnerability reporting is available. If that option is unavailable, contact the repository maintainer privately through the contact details on the maintainer's GitHub profile.

Include:
- A concise description of the affected component and impact.
- Steps to reproduce in a local or test environment.
- The affected commit, branch, or release.
- Any suggested mitigation, if known.

Please allow reasonable time for investigation and a fix before public disclosure. Do not access, modify, or retain data that does not belong to you while validating a report.

## Security expectations for contributions

- Enforce authorization and tenant isolation on the server.
- Treat user input, uploaded files, external service responses, and AI model output as untrusted.
- Never commit API keys, passwords, private certificates, production connection strings, or real customer data.
- Avoid logging credentials, authentication tokens, or sensitive personal information.
