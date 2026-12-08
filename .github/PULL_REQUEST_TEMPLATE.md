## Summary

Describe the problem and the change in a few sentences.

## Related issue

Closes #

## Change type

- [ ] Bug fix
- [ ] Feature
- [ ] Refactoring
- [ ] Documentation
- [ ] Developer tooling / CI

## Validation

List the exact commands you ran and their results.

- [ ] `dotnet restore BusinessOS.slnx`
- [ ] `dotnet build BusinessOS.slnx --configuration Release --no-restore`
- [ ] `dotnet test BusinessOS.slnx --configuration Release --no-build`
- [ ] Relevant frontend checks (if the UI repository is affected)
- [ ] SQL Server provider validation (if database behavior is affected)

If a check could not be run, explain why.

## Risk and compatibility

- Configuration, migration, or environment-variable changes:
- API or database compatibility considerations:
- Tenant isolation / authorization impact:

## Screenshots

Add screenshots or a short recording for user-interface changes. Write "Not applicable" otherwise.

## Checklist

- [ ] My change is focused and follows the existing architecture.
- [ ] I added or updated tests for changed behavior.
- [ ] I updated documentation where needed.
- [ ] I did not commit secrets, local environment files, certificates, database files, or generated build output.
- [ ] I reviewed the diff and resolved all merge-conflict markers.
