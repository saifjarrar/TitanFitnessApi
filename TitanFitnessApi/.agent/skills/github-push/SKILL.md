---
name: github-push
description: Prepare, review and publish Titan Fitness API changes to GitHub with exactly one clear commit per page. Use when grouping changes by screen, creating commits, checking outgoing history or pushing a branch.
---

# Titan Fitness GitHub push

**One page, one commit per delivery.** Include every intended change for a page in its single commit. Never put two pages in one commit. A single push can publish several verified commits.

## Plan the commits

1. Check the user's requested action and scope. Planning leaves Git untouched. A local commit request ends locally. Only push when the user requested publication.
2. Identify the repository, branch, upstream and intended GitHub destination. Inspect `git status --short --branch`, `git diff`, `git diff --cached`, untracked files and existing outgoing commits. The API project can be nested below the Git root. Keep the Angular repository separate.
3. Use the [page boundaries](../../rules/page-scopes.md) to map each requested change to its screen. List the files and individual hunks for each page, including tests and migrations. Count existing outgoing work for that page before creating another commit.
4. For changes spanning a file such as `MembersController.cs`, isolate each page's hunks. Keep a reusable prerequisite with the first page that needs it. Never combine two screens under a broad label such as `members`. If a mixed change cannot yet be separated, resolve the dependency before committing.

## Create one commit per page

- Apply the [code review skill](../code-review/SKILL.md) to code changes. Check for secrets, local settings and accidental build output. Preserve unrelated edits and pre-existing staged work.
- Stage explicit paths for the current page. Use `git add -p` or a targeted index patch for shared files. Avoid staging the entire working tree. If unrelated work is already staged, isolate the commit with a temporary index or another method that preserves the user's index.
- Inspect the exact staged patch with `git diff --cached` and `git diff --cached --check`. Verify it covers the whole page and contains no other page. Check that the commit works without relying on unstaged changes for later pages. Run focused checks when applicable.
- Write a concise subject that names the page, action and outcome. Prefer `type(page): imperative summary`. Explain a non-obvious reason in the body. Avoid vague subjects like `update API` or `fixes`.
- Commit once, then inspect `git show --stat HEAD` and the actual patch. Repeat for the next page. Never automatically amend, squash, reset or rewrite existing commits to fix a grouping problem. If an existing commit needs rewriting, obtain authorization for that specific change first.

For example, a delivery covering member search and profile details produces two commits, even when both edit the same controller.

```text
feat(members-list): filter members by branch before pagination
feat(member-profile): return the current subscription end date
```

## Verify and publish

1. Compare the entire outgoing range with the intended remote branch or the agreed base for a new branch. Inspect each patch and subject, including commits already present before this task. Verify one commit per page, one page per commit and no unrelated history. Resolve any mismatch before publishing. Never squash different pages together.
2. For an authorized push, use a normal push to the intended remote and branch. Avoid force pushes. If the remote has advanced, inspect the divergence and preserve both sides before retrying. After an ambiguous network failure, check the remote tip before retrying.
3. Verify the remote branch points to the expected commit. Report the branch, each page's short hash and subject, checks run and any remaining local changes. Distinguish local commits from a confirmed push.
