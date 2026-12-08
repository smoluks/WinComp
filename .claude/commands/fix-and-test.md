---
name: fix-and-test
description: Diagnose a defect, implement the smallest fix, and validate it with tests
argument-hint: [defect or failing test]
allowed-tools: Read, Grep, Glob, Edit, Write, Bash
---

Fix this WinComp defect: $ARGUMENTS

1. Locate the relevant implementation and existing tests.
2. Diagnose the root cause rather than masking symptoms.
3. Make the smallest coherent implementation and test changes.
4. Preserve cancellation, UI responsiveness, and file-safety guarantees.
5. Run `dotnet test WinComp.slnx` and summarize the result.

Do not change unrelated files or weaken existing deletion verification.
