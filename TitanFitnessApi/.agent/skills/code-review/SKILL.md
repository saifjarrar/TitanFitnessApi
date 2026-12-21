---
name: code-review
description: Review Titan Fitness API code for correctness, clean design, SOLID, the Law of Demeter and Angular compatibility. Use while writing or changing C# code, reviewing existing code or diffs, and checking the final changes before a commit.
---

# Titan Fitness API code review

## Trace the behavior

Read the requested files or diff, including new files. Identify the screen, request, expected response and persisted state. Trace the relevant controller, service, DTO, entity and EF Core mapping. Compare with the Angular caller when available. Distinguish new regressions from existing issues.

Check the successful path and relevant failures. For example, verify that missing members produce a useful response, filtered lists return the total before paging, and concurrent bookings cannot take the last seat twice. Look for misleading success responses, lost updates and partial writes.

## Review design and readability

- **Single responsibility** — Keep HTTP binding and response mapping at the boundary. Give business decisions such as freeze eligibility one owner. Separate unrelated reasons for a class to change.
- **Open/closed** — Look for duplicated decisions that must change together when a plan or status is added. Consolidate a rule when repetition creates a real risk.
- **Liskov substitution** — Check whether each implementation honors the inputs, results, side effects and failure behavior promised by its contract.
- **Interface segregation** — Check that each caller depends only on operations and fields it needs. Use focused request and response types to prevent accidental changes to server-managed values.
- **Dependency inversion** — Keep business decisions independent of HTTP and storage details. Inject collaborators at meaningful boundaries. Justify new layers by a concrete need.
- **Law of Demeter** — Watch for code reaching through several collaborators to change another object's state. Move the operation to the object or service that owns the rule. Ordinary EF projections and read-only DTO access can be appropriate.
- **Naming** — Use consistent terms such as `MemberId`, `PlanId` and `Subscription`. Name methods with verbs and predicates as clear questions. Follow C# conventions and check serialized names before renaming public fields.
- **Classes and objects** — Check cohesion, visibility, initialization, nullability and ownership of mutable collections. Protect valid state transitions. Verify that a partial update preserves unrelated values such as enrollment counts.
- **Functions** — Identify each function's purpose, inputs, result and side effects. Separate validation, calculation and persistence when it improves clarity or testing. Prefer early returns for failure cases. Avoid arbitrary length limits and unnecessary wrappers.
- **Formatting** — Follow the applicable formatter and nearby C# style for indentation, braces, spacing and ordering. Keep unrelated formatting out of the diff.
- **Comments** — Explain the reason for a subtle rule, constraint or trade-off. Flag stale comments and use clear names to replace comments that repeat the code.

## Verify the result

1. Check relevant HTTP status codes, validation, permissions and JSON shapes. Verify string statuses, date and time formats, and `{ items, total }` where the Angular service expects a paged list.
2. For persistence changes, check foreign keys, uniqueness, query shape, transactions and migration consistency. Verify IDs against the owning record. Names can repeat.
3. For implementation work, run `dotnet build TitanFitnessApi.csproj` and relevant tests when available. Exercise the affected behavior in a safe development environment when needed. Review the final diff and fix regressions introduced by the change.
4. For a review-only request, leave files unchanged. Report findings by severity with file and line, triggering scenario, impact and a focused fix. Separate optional cleanup from defects. If no actionable findings remain, say so. State which checks ran and what remains unverified.
