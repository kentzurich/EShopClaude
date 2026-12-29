---
name: new-spec
description: Create a feature spec, or fill the gaps in an existing one, so it is ready to build from. Writes Markdown under _agenticdev only. Use only when the user types /new-spec or /auto-spec calls it, never on your own judgment.
argument-hint: '<service> <NN> [slug] ["title"]'
arguments: [service, nn, slug, title]
allowed-tools: Read, Write, Edit, Glob
---

# Prepare one spec

Service: `$service`. Number: `$nn`. Slug: `$slug`. Title: `$title`. (Blank means not given.)

## Rules

- Change only the spec file and `_agenticdev/microservices/README.md`. You may read code under `source/`, but never change it.
- Never create a branch or commit. Never use Bash or PowerShell in this skill.
- Status stays `Not started`, and every checkbox stays unticked.
- Never invent a design decision. Take it from the documents, or ask.

## Steps

1. **Find the spec.** Glob `_agenticdev/microservices/$service/$nn-*.md`. If the service or number is missing, or several files match, ask. Then read `_agenticdev/WOW.md`, `PROJECT.md`, `PLAN.md` and `microservices/README.md`.
2. **No file: draft a new spec.** Start from `_agenticdev/templates/spec-template.md` and draft each section from the matching parts of `PROJECT.md` and `PLAN.md`. The file will be `$nn-<slug>.md`. Derive a missing slug from the title, or the title from the slug; if both are missing, ask. Don't write the file yet.
3. **File exists: review it.** Report section by section: complete, stub, too vague to build from, or missing. If its status is not `Not started`, stop after the report. Otherwise keep what is complete and work only on the gaps.
4. **Work out the dependencies.** From the README status table, list the specs that must be merged first: the previous one in this service, and any in other services that this one needs. Note whether this spec needs a new table row.
5. **Ask before writing.** Use AskUserQuestion, one question per decision, for whatever the documents leave open. Always check these three:
   - field names and their types
   - how the database schema is created
   - how the service gets its connection string

   If a document already answers one, don't ask; say what it says and where.
6. **Write the spec.** Use Write for a new file and Edit for an existing one. Follow the section order and level of detail of `_agenticdev/microservices/catalog-api/01-product-store.md`, which adds four sections to the template:
   - **Context** (after Depends on): what the service's code and AppHost registration contain today.
   - **Data model** (after Scope): every field, type and rule. If the spec stores nothing, use **Response** instead, as in `catalog-api/03-list-products.md`.
   - **Tasks**: short numbered steps, in build order.
   - **Files touched**: exact paths, with new files marked.

   Make every Definition of Done line a check a person can run: the exact command, request or query, and the expected result. Take ports from the service's `launchSettings.json`. Leave no template guidance text behind. Then add the README row if it is missing, with the branch name from `WOW.md` and status `Not started`.
7. **Report.** Print the spec path, then everything still to be decided by hand, or "nothing". If `PLAN.md` doesn't list this spec, include that.
