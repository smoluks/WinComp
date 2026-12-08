---
description: "Use when writing or reviewing C# code, async operations, file I/O, hashing, DTOs, or exception handling in this .NET 10 project."
applyTo: "**/*.cs"
---

# C# Guidelines

- Enable and preserve nullable reference type correctness.
- Match existing naming: PascalCase for types and public members, camelCase with `_` prefixes for private fields.
- Keep classes and methods focused; prefer explicit types where they improve clarity.
- Use `async`/`await` for UI-bound work and `Task.Run` only for blocking operations that must leave the UI thread.
- Accept `CancellationToken` for long-running scans and pass it through nested operations.
- Treat file paths case-insensitively on Windows and use `Path`, `Directory`, and `File` APIs rather than string manipulation.
- Use `ConfigureAwait(true)` only when context matters; avoid changing existing behavior.
- Preserve verification before deletion: re-check file identity/content and original availability immediately before destructive actions.
- Surface recoverable I/O failures through existing result/error mechanisms instead of failing an entire scan unexpectedly.
- Avoid over-catching exceptions; catch only expected I/O, access, or cancellation failures.
