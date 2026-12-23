---
name: github-push
description: Prepare and verify Titan Fitness commits with exactly one file and a clear message per commit. Use for commit planning, history checks and authorized GitHub pushes.
---

# Titan Fitness GitHub push

Each commit must change exactly one file. Write a clear subject describing the action and its purpose. Commit related files separately, even for the same page.

## Plan

- Commit only when requested. Push only when publication is authorized. Keep the API and Angular repositories separate.
- From the repository root, confirm the branch, upstream and destination. Inspect `git status --short --branch`, `git diff`, `git diff --cached` and outgoing history.
- Apply the [code review skill](../code-review/SKILL.md). Exclude secrets, local settings and build artifacts. Order files by dependency. Use [page scopes](../../rules/page-scopes.md) to name the affected behavior.
- Separate unrelated edits within a shared file using `git add -p -- <path>`. Preserve existing staged work using a temporary index when needed.

## Commit and verify

1. Stage only the intended file with `git add -- <path>` or selected hunks. Review `git diff --cached` and run `git diff --cached --check`.
2. Run `git diff --cached --name-only --no-renames`. Stop unless it succeeds and lists exactly one intended path. A move changes two paths, so commit the addition and deletion separately. Avoid empty commits and multi-file merges.
3. Write a plain English sentence starting with an action verb. Omit type and scope prefixes, parentheses and colons. Identify what changed in this file and why it matters. Explain non-obvious reasons in the body. Avoid vague subjects like `update files` or repeated generic messages.
4. After committing, check `git show --format=fuller HEAD` and run the single-file check below for HEAD. Stop on a mismatch. Repeat for each remaining file. Run relevant builds and tests on the complete change.

## Example subjects for separate commits

```text
Reject duplicate visits before saving
Cover repeated visits by the same member
```

## Verify and publish

- Fetch the destination and inspect every commit in `git rev-list <base>..HEAD` using the remote tip or agreed base. Review each subject and patch. For each commit run `git diff-tree --root --no-commit-id --name-only --no-renames -r <commit>`. Require exactly one path. For a merge, compare against each parent with `git diff --name-only --no-renames <parent> <commit>` and require the same single path across all comparisons.
- Block the push on failed checks, unrelated history or unclear messages. Never rewrite existing history without explicit authorization. Prefer fast-forward integration and never squash multiple files together.
- A normal push can publish multiple verified commits. If the remote advances, inspect divergence before retrying. Never force push. Confirm the remote hash with `git ls-remote` and report the branch, commit hashes, files, subjects, checks and remaining local changes.
