# Way of Working

How our team and Claude Code both work on this repository. Commands, architecture and code rules are in [CLAUDE.md](../CLAUDE.md).

## Principles

- One spec is one sub-feature, one feature branch, one merge to `main`.
- A spec changes exactly one microservice and its own AppHost registration.
- `main` always builds and runs. Every merge leaves a working solution.
- Every spec is self-contained, so a fresh session only needs to read that one file.
- A spec's Definition of Done lists checks you can run, each with the exact command or request and the expected result. "It works" is not a definition of done.

## Branches and merges

- One spec is one feature branch, named `feature/<service>-<NN>-<short-name>`, branched from `main`.
- `<service>`, `<NN>` and `<short-name>` match the spec's folder and file name.
- The spec is the first commit on the branch, before any code.
- Merge into `main` with `git merge --no-ff`, then delete the branch.
- Feature branches stay local and are never pushed.
- No direct commits to `main`.

## Folder layout

```text
_agenticdev/
  WOW.md
  templates/
    spec-template.md
  microservices/
    README.md
    <service>/
      NN-<short-name>.md
```

- Specs live in `_agenticdev/microservices/<service>/NN-<short-name>.md`.
- Specs are numbered per service in build order. Once a spec is merged, its number never changes.
- Every spec follows `_agenticdev/templates/spec-template.md`.
- To write a new spec, copy the [spec template](templates/spec-template.md) and fill in every section.
- `_agenticdev/microservices/README.md` holds the status table for all specs. Update it in the same change as any spec that is added, split or renamed.

## The cycle, per spec

1. **Pick** the next spec, following the ordering rules below.
2. **Branch:** create the feature branch from `main`.
3. **Start** a fresh Claude Code session.
4. **Plan** in plan mode, and approve the plan.
5. **Implement** in auto mode.
6. **Verify** manually, using the pre-commit checks below.
7. **Commit and merge:** commit on the branch, then merge to `main` with `git merge --no-ff`.
8. **Mark the spec Done** in the spec file and in the microservices README status table.
9. **Delete** the feature branch.

## Ordering rules

- Specs run in number order inside a service.
- A spec does not start until every spec it depends on is merged to `main`.

## Session hygiene

- One spec, one fresh session. Clear the context between specs.
- Plan mode before implementing, and a human approves the plan.
- Before any commit:
  - `dotnet build` passes.
  - `aspire run` starts every resource healthy.
  - The spec's Definition of Done passes.
