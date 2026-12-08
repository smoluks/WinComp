---
description: "Use when creating or changing xUnit tests, test fixtures, temporary folders, cancellation tests, or deletion verification tests."
applyTo: "TestProject/**/*.cs"
---

# Test Guidelines

- Use xUnit facts and theories consistent with `TestProject/UnitTest1.cs`.
- Isolate file-system tests in a unique temporary directory and always clean up safely.
- Create small files that exercise the intended branch; use deterministic random data only when useful.
- Test destructive behavior before and after file mutation.
- Required deletion coverage: read-only files, missing originals, changed originals, changed candidates, empty files, and repeated deletion calls.
- Test cancellation and folder overlap rejection.
- Avoid sleep-based timing tests; prefer direct cancellation tokens and synchronization primitives.
- Assertions must verify both success and preservation of non-target files.
