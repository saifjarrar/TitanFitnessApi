# Titan Fitness API agent guide

These instructions apply to the whole `TitanFitnessApi.slnx` solution.
The Angular staff portal lives in a separate repository. Use its routes, models and services to confirm which screen consumes a change. Keep edits in the requested project.

## Working on the API

- Read the [code review skill](skills/code-review/SKILL.md) before implementing, refactoring or reviewing backend code. Apply it during the work and review the final diff.
- Trace requests through the web host, `TitanFitnessApi.Services`, `TitanFitnessApi.Repos/Data/AppDBContext.cs` and the relevant models in `TitanFitnessApi.Entities`.
- From the solution root run `dotnet test TitanFitnessApi.slnx`. For EF commands specify `--project TitanFitnessApi.Repos --startup-project TitanFitnessApi`.
- Report what was verified and any remaining uncertainty. A successful build alone cannot confirm that a database migration was applied.

## Commits and GitHub

- Follow the [GitHub push skill](skills/github-push/SKILL.md) and [page boundaries](rules/page-scopes.md) whenever preparing, creating or publishing commits.
- Each commit must change exactly one file. Write a clear subject describing the action and its purpose. Commit related files separately, even for the same page.
- A request to edit or review code leaves Git history and the remote untouched unless the user also requests a commit or push.
