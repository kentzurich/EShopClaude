---
name: auto-spec
description: Run one spec from start to finish. Works out its stage, then runs /new-spec, /start-spec and /finish-spec in order, stopping at two approval gates.
argument-hint: '<service> <NN>'
arguments: [service, nn]
disable-model-invocation: true
allowed-tools: Read, Glob, Skill(new-spec *), Skill(start-spec *), Skill(finish-spec *), Bash(git branch --show-current), Bash(git branch --list *), Bash(git status *)
---

# Run one spec from start to finish

Service: `$service`. Number: `$nn`. If either is missing, ask for it.

Current branch, feature branches and working tree:

```!
git branch --show-current
git branch --list "feature/*"
git status --porcelain
```

`/new-spec`, `/start-spec` and `/finish-spec` do the work. Call each one with the Skill tool, passing `$service $nn`, and follow it as written. Let it ask me its own questions; never answer them for me. Never copy a skill's steps or do its work by hand.

## When not to use this

Use the three commands on their own, with more care at each step, if:

- the spec introduces a pattern this repository has not built before
- the spec touches more than one service
- the spec's Definition of Done contains a check nobody can actually run

## Find the stage

Read the spec, `_agenticdev/microservices/$service/$nn-*.md`, and its row in `_agenticdev/microservices/README.md`. Its branch name follows `_agenticdev/WOW.md`. Use the first stage that matches:

1. **On the spec's branch:** call `finish-spec`.
2. **Its branch exists, but another is checked out:** if the spec is Done on `main`, it is finished, so say the branch is left over. Otherwise tell me to check the branch out and run `/auto-spec` again. Stop either way.
3. **Marked Done:** nothing is left to do. Stop.
4. **Not on `main`:** tell me to switch to `main` first. Stop.
5. **Missing or incomplete**, judged by the preflight in `.claude/skills/start-spec/SKILL.md`: say what is missing, then call `new-spec`.
6. **Complete, with no branch:** this is **gate one**. Summarise the spec, say if any case under "When not to use this" applies, and ask me with AskUserQuestion whether it is buildable. After a clear yes, call `start-spec`. Otherwise stop.

## After each skill

- **`new-spec` finishes:** read the spec again. If it is still incomplete or has open decisions, list them and stop. Otherwise run **gate one** (stage 6). Never call `start-spec` before I have said yes there.
- **`start-spec` shows its plan:** this is **gate two**. If I say no, stop. If I approve, write no code yourself; call `finish-spec`. Never call it before I have approved the plan.
- **`finish-spec` completes:** its report is the close-out summary. Its merge confirmation is mine to answer.
- **Refused or stopped early:** stop too. Say which skill it was, its reason and what it says to do. Never work around a refusal.

If we stop, I can run `/auto-spec` again later to pick up from the current stage.
