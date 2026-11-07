---
name: xml-documentation
description: "XML Documentation Skill: full guideline for XML doc comments (where to document, tag order, tag reference, obsolete members, work item links). Read for code reviews or when writing public API documentation."
license: MIT
metadata:
  version: 1.0.0
---

# XML Documentation Comments Guideline

Apply these rules whenever you add or review XML doc comments.

## Purpose

XML doc comments exist to provide information that is **not** immediately obvious from the code
itself — intent, business rules, side effects — improving maintainability for other developers.
This is not "comment every line"; it defines where documentation adds real value and where it does not.

## Where to Add XML Comments

reusable components (e.g. Application service interfaces, Domain aggregates and value objects).
- **Recommended:** any other public member where intent isn't obvious from the name.
- Properties whose name alone doesn't communicate business meaning, valid values, or side effects (non-obvious flags, external identifiers, anonymization markers). Self-explanatory properties (`FirstName`, `CreatedAt`) do **not** need documentation.

## When to Add vs. Avoid

Add when: the purpose isn't obvious from the name; business rules/domain concepts/assumptions need
external systems, or integrations; parameters

Avoid when the code is already self-explanatory — don't just restate what the signature already says:

```csharp
// ❌ Avoid — adds no value
/// <summary>
/// Gets the customer.
/// </summary>
public Customer GetCustomer() { }

// ✅ Good — explains intent beyond the name
/// <summary>
/// Retrieves the primary customer for the current session,
/// including inactive accounts if <paramref name="includeInactive"/> is <c>true</c>.
/// </summary>
public Customer GetCustomer(bool includeInactive) { }
```

## General Principles

- Prefer self-documenting code over excessive comments.
- Keep comments concise; update them whenever behavior changes; remove ones that no longer add value.
- Only include tags that add value — an empty `<param>`/`<returns>` is worse than omitting it. `<summary>` is the only tag required when documenting a member at all.

## Tag Order

```csharp
/// <summary>Brief description of the method</summary>
/// <typeparam name="T">Description of the type parameter</typeparam>
/// <param name="customerId">The unique customer identifier</param>
/// <param name="includeInactive">Indicates whether inactive customers should be included</param>
/// <returns>The matching customer if found; otherwise <c>null</c></returns>
/// <exception cref="ArgumentNullException">Thrown when <paramref name="customerId"/> is null</exception>
/// <remarks>Additional business rules, implementation details, or external-system interactions.</remarks>
/// <example><code>var customer = await customerService.GetAsync(id);</code></example>
public async Task<Customer?> GetAsync(string customerId, bool includeInactive) { }
```

## Tag Reference

- **`<summary>`** — one or two sentences: _what_ the member does and _why_ it exists, not _how_.
  (override points + registration mechanism in `<remarks>`)
- **`<param>` / `<typeparam>`** — purpose, valid range, nullability where not obvious; for generics, document constraints (e.g. `Must implement <see cref="IAuditableEntity"/>`).
- **`<returns>`** — always document nullable returns and what conditions produce them (`The matching customer; <c>null</c> if not found`).
- **`<exception>`** — document exceptions the **caller** should expect and handle:
  - Document: `NotFoundException`, `ArgumentNullException`/`ArgumentException`, `NotAllowedException`, `ValidationException`.
  - Do not document: exceptions caught internally and never propagated, or generic runtime exceptions (`NullReferenceException`, `OutOfMemoryException`).
  - When a method calls something that may throw: if the exception propagates through, both callee and caller document it; if the caller wraps it in a new exception, only the caller documents (the new type); if the caller catches and swallows, nobody documents it; for a private helper used only internally, it's optional.
- **`<remarks>`** — business rules/domain constraints, integration behavior, thread-safety, performance implications, dependencies on other services/jobs, UI relationship behavior. Use `<para>` to separate distinct thoughts, `<list>` for enumerations/mappings/ordered steps.
- **`<see>` / `<seealso>`** — `<see>` inline within text for related types/members; `<seealso>` at the end for related-but-non-inline references.
- **`<example>` / `<code>`** — optional, only when usage is non-obvious.
- **`[Obsolete]`** — always pair with `<remarks>` naming the replacement and removal timeline:
  ```csharp
  /// <remarks>
  /// Use <see cref="GetAsync(string, bool)"/> instead. Planned removal: v2.10.00.
  /// </remarks>
  [Obsolete("Use GetAsync instead. Will be removed in v2.10.00.", error: false)]
  public Customer GetCustomer() { }
  ```

## Work Item / Issue Links

Use ticket references in `<remarks>` to explain _why_ a decision was made, with a one-line summary
of the ticket's intent — never a bare number, and only for non-obvious decisions/workarounds/external
constraints (not routine changes):

```csharp
/// <remarks>
/// Implemented as part of issue #42: archived products must not appear in the catalogue.
/// See: https://github.com/githubfawu/MAS_BlazorWebApp/issues/42
/// </remarks>
```

---

See `csharp-conventions.instructions.md` for general C# conventions and `logging.instructions.md` for logging
rules. If guidance conflicts, this file governs XML documentation-comment specifics.
