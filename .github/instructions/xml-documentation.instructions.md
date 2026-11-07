---
description: "XML documentation comment guideline (short form)"
applyTo: "**/*.cs"
---

# XML Documentation (short)

Full guideline: [xml-documentation skill](../skills/xml-documentation/SKILL.md) — read it only for code reviews or public API docs.

- Document public types and public members whose intent is not obvious from the name; skip self-explanatory members (`FirstName`, `CreatedAt`).
- `<summary>`: one or two sentences — what and why, not how. It is the only required tag.
- Add `<param>`, `<returns>`, `<exception>` only when they add information (nullable returns, valid ranges, exceptions the caller must handle). No empty tags.
- Tag order: `summary`, `typeparam`, `param`, `returns`, `exception`, `remarks`, `example`, `seealso`.
- `[Obsolete]` always with `<remarks>` naming the replacement.
