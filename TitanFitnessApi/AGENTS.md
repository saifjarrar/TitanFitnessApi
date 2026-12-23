# Titan Fitness API

Read and follow the [backend agent guide](.agent/AGENTS.md) for this project.
Use the [code review skill](.agent/skills/code-review/SKILL.md) for every code change and review.
Use the [GitHub push skill](.agent/skills/github-push/SKILL.md) for commits and pushes.
Each commit must change exactly one file. Write a clear subject describing the action and its purpose. Commit related files separately, even for the same page.

# AGENTS.md — TitanFitnessApi Engineering Standards

## 1. General Engineering Principles

All code written or modified in this project MUST follow these principles:

- Clean Code and Clean Architecture principles.
- SOLID principles.
- DRY (Don't Repeat Yourself).
- KISS (Keep It Simple, Stupid).
- YAGNI (You Aren't Gonna Need It).
- Separation of Concerns.
- High cohesion and low coupling.
- Maintainability, readability, testability, and scalability.

Do not introduce unnecessary abstractions, complexity, or design patterns without a clear justification.

## 2. SOLID Principles

Apply all five SOLID principles:

- **Single Responsibility:** Every class and method should have one clear responsibility.
- **Open/Closed:** Prefer extending behavior without unnecessarily modifying existing stable code.
- **Liskov Substitution:** Derived classes must remain substitutable for their base types.
- **Interface Segregation:** Prefer small, focused interfaces over large interfaces.
- **Dependency Inversion:** High-level business logic must depend on abstractions rather than concrete infrastructure implementations.

Use Dependency Injection for managing dependencies.

## 3. Architecture and Separation of Concerns

- Controllers must handle HTTP requests and responses only.
- Business logic belongs in the appropriate service or application layer.
- Database access must be separated from business logic.
- Keep Entity Framework Core concerns within the data access layer.
- Use DTOs for API requests and responses.
- Do not expose EF Core entities directly from API endpoints.
- Avoid putting business logic inside controllers, entities, or `Program.cs`.
- Organize code consistently and avoid circular dependencies.
- Introduce interfaces when they provide meaningful abstraction, testability, or decoupling. Do not create interfaces unnecessarily.

## 4. Classes and Objects

- Every class must have a clear and meaningful responsibility.
- Keep classes focused and reasonably small.
- Prefer composition over inheritance when appropriate.
- Encapsulate internal state and avoid unnecessary public setters.
- Use appropriate access modifiers (`public`, `private`, `protected`, `internal`).
- Avoid God Classes and classes with unrelated responsibilities.
- Use constructors for required dependencies.
- Prefer immutable objects and `init` properties where appropriate.
- Use records for suitable immutable DTOs and value objects.

## 5. Methods and Functions

- Each method should perform one logical task.
- Keep methods short, readable, and focused.
- Use meaningful method names that describe their behavior.
- Avoid excessive parameters; introduce parameter objects when appropriate.
- Avoid deeply nested conditions.
- Prefer guard clauses and early returns where they improve readability.
- Avoid duplicated logic.
- Do not use meaningless or overly generic method names.
- Do not create methods that simply wrap another method without adding value.
- Use asynchronous methods for I/O operations.
- Follow the `Async` suffix convention for asynchronous methods.
- Pass `CancellationToken` through asynchronous application and data-access operations when appropriate.

## 6. Naming Conventions

Follow standard C# naming conventions consistently:

- Classes, records, interfaces, enums, and public methods: `PascalCase`.
- Public properties: `PascalCase`.
- Interfaces: Prefix with `I` (e.g., `IMemberService`).
- Private fields: `_camelCase`.
- Local variables and method parameters: `camelCase`.
- Constants: `PascalCase`.
- Boolean names should communicate a true/false condition (e.g., `IsActive`, `HasSubscription`).
- Async methods must end with `Async`.

Use descriptive names. Avoid unclear abbreviations, unnecessary prefixes, and single-letter names except for conventional short scopes such as loop indices.

Names must communicate intent rather than implementation details.

## 7. Comments and Documentation

- Write comments only when they add meaningful context.
- Explain WHY something is done, not WHAT the code obviously does.
- Do not add redundant comments that repeat the code.
- Remove or update outdated comments whenever code changes.
- Use XML documentation (`///`) for public APIs and members when useful, especially reusable public interfaces and complex behavior.
- Document non-obvious business rules and important design decisions.
- Do not use comments as a substitute for clean and readable code.
- Avoid commented-out code.

## 8. Formatting and Code Style

- Follow standard .NET and C# formatting conventions.
- Use consistent indentation and spacing.
- Keep one primary type per file unless there is a good reason otherwise.
- Ensure file names match their primary class or type names.
- Organize `using` directives consistently.
- Use braces for control-flow statements, even when the body contains one statement.
- Avoid unnecessarily long lines and complex expressions.
- Use nullable reference types correctly.
- Keep formatting consistent with the existing project and `.editorconfig`, if present.
- Do not reformat unrelated files unnecessarily.

## 9. Error Handling and Validation

- Validate external input at application boundaries.
- Use appropriate validation mechanisms for DTOs and business rules.
- Never silently swallow exceptions.
- Avoid using exceptions for normal control flow.
- Do not expose internal exception details, stack traces, or sensitive information to API clients.
- Use consistent API error responses.
- Log meaningful errors with appropriate context.
- Do not duplicate validation rules across multiple layers without a clear reason.

## 10. Entity Framework Core and Database

- Keep database operations out of controllers.
- Use asynchronous EF Core methods for database I/O.
- Use `AsNoTracking()` for read-only queries where appropriate.
- Avoid N+1 query problems.
- Avoid loading unnecessary data.
- Use database transactions when multiple operations must succeed or fail together.
- Define relationships, indexes, constraints, and delete behaviors intentionally.
- Use appropriate decimal precision for monetary values.
- Do not store sensitive information in plain text.
- Do not modify existing migrations casually.
- Never apply destructive schema changes without explicit approval.

## 11. Security

- Never hardcode secrets, passwords, API keys, or connection credentials.
- Use secure configuration and environment-specific settings.
- Enforce authentication and authorization where required.
- Validate and sanitize untrusted input appropriately.
- Avoid exposing sensitive user or system information.
- Follow secure password and token handling practices.
- Do not trust client-provided identifiers or permissions without authorization checks.

## 12. Testing and Quality

- Write unit tests for important business logic.
- Write integration tests for critical API and database behavior.
- Tests must be readable and independent.
- Cover success cases, failure cases, and relevant edge cases.
- Avoid tests that depend on execution order.
- Do not modify or remove existing tests just to make a build pass.

## 13. Before and After Every Change

Before implementing a task:

1. Inspect the relevant existing code.
2. Understand the current architecture and conventions.
3. Identify dependencies and potential side effects.
4. Choose the simplest maintainable solution.
5. Avoid unrelated modifications.

After implementing a task:

1. Review the changed code for SOLID and Clean Code compliance.
2. Check naming, formatting, comments, and responsibilities.
3. Check for duplicated logic and unnecessary abstractions.
4. Build the solution.
5. Run relevant tests when available.
6. Report what changed and mention any remaining issues.

## 14. Mandatory Rules

- Do not sacrifice readability for shorter code.
- Do not overengineer simple requirements.
- Do not introduce unnecessary NuGet packages.
- Do not duplicate existing functionality.
- Do not modify unrelated files.
- Do not make breaking architectural changes without explaining them.
- Do not assume a feature is complete without checking its implementation.
- If a requirement is ambiguous and could affect architecture or data integrity, ask for clarification before making a risky decision.

**Final principle: Every change must make the codebase more understandable, maintainable, testable, and consistent — not merely make it work.**
