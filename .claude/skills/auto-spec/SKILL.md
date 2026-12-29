---
name: auto-spec
description: Guide one spec from start to finish. Works out its stage and names the next command to type - /new-spec, /start-spec or /finish-spec.
argument-hint: '<service> <NN>'
arguments: [service, nn]
disable-model-invocation: true
allowed-tools: Read, Glob, Bash(git branch --show-current), Bash(git branch --list *), Bash(git status *)
---

# Guide one spec from start to finish

Service: `$service`. Number: `$nn`. If either is missing, ask for it.

Current branch, feature branches and working tree:

```!
git branch --show-current
git branch --list "feature/*"
git status --porcelain
```

`/new-spec`, `/start-spec` and `/finish-spec` do the work, and only I can start them. Never call them, copy their steps or do their work by hand. This skill changes nothing.

## When not to use this

Use the three commands on their own, with more care at each step, if:

- the spec introduces a pattern this repository has not built before
- the spec touches more than one service
- the spec's Definition of Done contains a check nobody can actually run

## Find the stage

Read the spec, `_agenticdev/microservices/$service/$nn-*.md`, and its row in `_agenticdev/microservices/README.md`. Its branch name follows `_agenticdev/WOW.md`. Use the first stage that matches:

1. **On the spec's branch:** next is `/finish-spec $service $nn`.
2. **Its branch exists, but another is checked out:** if the spec is Done on `main`, it is finished, so say the branch is left over. Otherwise tell me to check the branch out, then type `/finish-spec $service $nn`.
3. **Marked Done:** nothing is left to do.
4. **Not on `main`:** tell me to switch to `main` first.
5. **Missing or incomplete**, judged by the preflight in `.claude/skills/start-spec/SKILL.md`: next is `/new-spec $service $nn`.
6. **Complete, with no branch:** this is **gate one**. Summarise the spec, say if any case under "When not to use this" applies, and ask me with AskUserQuestion whether it is buildable. After a clear yes, next is `/start-spec $service $nn`. Otherwise stop.

End with the stage, the reason, and the one command to type next.

## After each command

- **Finished normally:** if we are still in this conversation, name the next command. Otherwise I run `/auto-spec` again.
- **`/start-spec` shows its plan:** this is **gate two**. If I say no, stop. If I approve, write no code; tell me to type `/finish-spec $service $nn`.
- **Refused or stopped early:** stop too. Say which command it was, its reason and what it says to do. Never work around a refusal.
- **`/finish-spec` completes:** its report is the close-out summary.
