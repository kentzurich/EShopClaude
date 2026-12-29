---
name: start-spec
description: Start work on one finished spec. Creates its feature branch, commits the spec on it, and plans the implementation for approval. Use only when the user types /start-spec or /auto-spec calls it, never on your own judgment.
argument-hint: '<service> <NN>'
arguments: [service, nn]
allowed-tools: Read, Glob, Bash(git status *), Bash(git branch *), Bash(git checkout *), Bash(git add *), Bash(git commit *)
---

# Start one spec

Service: `$service`. Number: `$nn`.

Current branch:

```!
git branch --show-current
```

Working tree (blank means clean):

```!
git status --porcelain
```

## Rules

- Never push, merge, or delete a branch or file. Feature branches stay local.
- Use `git checkout` only to create the branch, never to discard changes.
- Run each git command on its own with the Bash tool, from the repository root.
- When you refuse, name every check that failed and say what I should do next. Change nothing.

## Steps

1. **Find the spec.** Glob `_agenticdev/microservices/$service/$nn-*.md`. If an argument is missing, or there isn't exactly one match, stop and say so. If there is no match, suggest `/new-spec`.
2. **Preflight.** Read the spec, `_agenticdev/WOW.md` and `_agenticdev/microservices/README.md`. Stop if any of these is true:
   - The current branch is not `main`.
   - The working tree has any change other than the spec file. If git shows only an untracked folder, run `git status --porcelain --untracked-files=all` to see the files in it.
   - A "Depends on" entry is not Done in the README status table. If an entry is not a spec, confirm it in the code; if you can't, treat it as not done.
   - A section is empty, still holds template guidance text or a bare checkbox, or is missing: Context, Data model (or Response), Tasks and Files touched are required too. Tell me to run `/new-spec $service $nn` first.
   - The spec is marked Done, in its own file or in the README.
3. **Derive the branch name** from the naming rule in `WOW.md`, using the spec's folder and file name. Never invent one or ask me for one. If `git branch --list <branch>` shows that it already exists, stop.
4. **Create the branch** from `main`: `git checkout -b <branch> main`.
5. **Commit the spec alone** as the branch's first commit: `git add <spec file>`, then `git commit`. Subject: `Add the spec for $service $nn: <name>`. Body: `Spec commit, before any implementation.` If the spec has no changes, it is already on `main`: skip the commit and tell me.
6. **Plan.** Enter plan mode with EnterPlanMode and read the code the spec touches. Plan only the spec's Tasks, stay inside its Explicit non-goals, and finish with its Definition of Done checks. If something in the spec doesn't match the code, say so in the plan instead of working around it.
7. **Stop at the plan.** Present it with ExitPlanMode for my approval. Write no code before I approve it.
