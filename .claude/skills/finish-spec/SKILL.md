---
name: finish-spec
description: Finish one started spec. Implements it on its feature branch, verifies it, marks it Done, then merges it into main after confirmation. Use only when the user types /finish-spec or /auto-spec calls it, never on your own judgment.
argument-hint: '<service> <NN>'
arguments: [service, nn]
allowed-tools:
  - Read
  - Write
  - Edit
  - Glob
  - Bash(dotnet build *)
  - Bash(git status *)
  - Bash(git log *)
  - Bash(git diff *)
  - Bash(git rev-parse *)
  - Bash(git remote)
  - Bash(git branch --show-current)
  - Bash(git branch --list *)
  - Bash(git add *)
  - Bash(git commit *)
  - Bash(git checkout main)
  - Bash(git merge --no-ff *)
  - Bash(git branch -d *)
  - Bash(git push origin main)
---

# Finish one spec

Service: `$service`. Number: `$nn`.

Current branch:

```!
git branch --show-current
```

Commits so far (blank means none):

```!
git log --oneline main..HEAD
```

Working tree (blank means clean):

```!
git status --porcelain
```

## Rules

- Never push a feature branch, force a push, or force-delete a branch.
- Stage files by explicit path. Never use `git add -A` or `git add .`.
- Run each git command on its own with the Bash tool, from the repository root.
- Ask with AskUserQuestion and wait for the answer. Never assume a yes.
- When you stop, say which step stopped, why, and what I should do next.

## Steps

1. **Preflight.** Find the spec with Glob: `_agenticdev/microservices/$service/$nn-*.md`. Derive its branch name from the naming rule in `_agenticdev/WOW.md`. Stop if:
   - an argument is missing, or there isn't exactly one matching spec
   - the current branch is not that branch. If `git branch --list` shows the branch doesn't exist, tell me to run `/start-spec $service $nn` first; if it does, tell me to check it out. Never work on `main`.
   - the working tree has changes that don't belong to this spec
2. **Develop.** Implement the spec, following the plan I approved, its Explicit non-goals and the conventions in `CLAUDE.md`. If the approved plan isn't in this conversation, show me a short one and get my approval first. Build on the commits already on the branch; don't redo them. Commit as you go, with `dotnet build source/EShopClaude.sln` passing before each commit. If the spec asks for a "Current state" update in `CLAUDE.md`, commit it here.
3. **Verify.** Run `dotnet build source/EShopClaude.sln` and stop on any error. Then take the spec's Definition of Done line by line:
   - Run the checks you can.
   - Ask me about the ones you can't, such as a healthy `aspire run`, a table or row in pgAdmin, or an HTTP request to the running app. Give me the exact command or query and the expected result.
   - Record how each line was verified. A failed check or any "no" stops the skill here, before anything is merged.
4. **Mark the spec Done.** With all work committed, get the SHA from `git rev-parse HEAD`. Set the spec's status line to `**Status:** Done (<SHA>)`, and tick its Scope and Definition of Done boxes.
5. **Update the README.** Set the Status cell of this spec's row in `_agenticdev/microservices/README.md` to the same `Done (<SHA>)`.
6. **Commit the two documents**, and nothing else: `git add <spec file> _agenticdev/microservices/README.md`, then `git commit`.
7. **Confirm, then merge.** Run `git remote`. Then ask me to confirm, showing the branch, the target `main`, and that the branch will be deleted and `main` pushed (or not pushed, if there is no `origin`). Without a clear yes, stop. After a yes, run in order, and stop at the first failure:
   1. `git checkout main`
   2. `git merge --no-ff <branch> -m "Merge <branch> into main"`. On a conflict, don't resolve or abort it: list the conflicting files and stop.
   3. `dotnet build source/EShopClaude.sln`
   4. `git push origin main`, only if `origin` exists
   5. `git branch -d <branch>`
8. **Report** the merge commit SHA, the files changed (`git diff --stat HEAD^1 HEAD`), whether `main` was pushed, and each Definition of Done line with how it was verified: run by you, or confirmed by me.
