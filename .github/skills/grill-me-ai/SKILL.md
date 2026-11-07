---
name: grill-me-ai
description: "Interactive Questioning Skill: Systematically ask clarifying questions (one at a time, multiple choice + Other) to understand project requirements. Produces docs/_work/requirements.md with DDD Glossary, UC/EC IDs, and test derivation."
license: MIT
metadata:
  version: 2.0.0
  author: Orchestrator Team
  purpose: "Requirements clarification and DDD glossary generation for Clean Architecture Blazor projects"
---

# Grill-me AI Skill

## Purpose

Systematically gather project requirements through structured, iterative multiple-choice questioning. Produces `docs/_work/requirements.md` with:
- DDD Glossary (Ubiquitous Language table)
- Numbered use cases (UC-01, UC-02, ...)
- Edge cases per use case (EC-01a, EC-01b, ...)
- Test derivation mapping (UC-ID → test name pattern)
- Security-sensitive use case flags
- Technical constraints
- Out-of-scope items

## Questioning Rules

1. **One question at a time** — never batch multiple unrelated questions in one message
2. **Multiple choice** — always provide 3–5 concrete options, preferably via the `vscode/askQuestions` tool
3. **Checkboxes for multi-answer questions** — set `multiSelect: true` on `vscode/askQuestions` when more than one option can apply (e.g. "Which edge cases apply?"), which renders as checkboxes instead of a single choice
4. **Wait for answer** before asking the next question
5. **Follow up if vague** — if the answer is unclear, ask one clarifying question before moving on
6. **Show progress with the `todo` tool** — one item per category (A–D), so the user sees where they are
(e.g. `clarify-blazor.agent.md`)
8. **Persist per category, not only at the end** — write/update `docs/_work/requirements.md` as soon as each category (A–D) is answered, so answers survive an interrupted session. Before the first write, check for a stale/unrelated requirements file already there — see the calling agent's Step 0. Never silently overwrite or merge into a file that belongs to a different feature.

## Question Categories (work through all)

### Category A — Domain & Ubiquitous Language

**A1: What is the core domain of this system?**
Options: Order Management / HR / Inventory / Healthcare / Finance / Other

**A2: Who are the main actors?**
Options: Customer / Employee / Admin / Partner / Anonymous User / Other

**A3: What are the 3–5 key domain terms?**
(List candidates from conversation context, ask user to confirm or correct each)

→ These terms form the DDD Glossary. For each confirmed term, ask:
- What DDD type is it? (Aggregate Root / Entity / Value Object / Domain Event / Domain Exception)
- One-sentence definition in the context of THIS system

### Category B — Use Cases

**B1: What are the 3–5 must-have actions a user can perform?**
(Generate candidate list, user confirms/edits)

For each confirmed use case:
- **B2: Who triggers it?** (which actor)
- **B3: What precondition must be true?**
- **B4: What are the steps?** (numbered)
- **B5: What does success look like?**

For each use case, ask edge cases:
- **B6: What can go wrong?** (invalid input, not found, permission denied, external failure...)
→ Assign EC IDs: EC-01a, EC-01b, ...

### Category C — Technical Constraints

**C1: Where will this be hosted?**
Options: Azure / AWS / On-premises / Local only / Not decided / Other

**C2: How will users authenticate?**
Options: Azure AD / OAuth2 (external provider) / Username+Password (local) / No auth / Other

**C3: Which database?**
Options: SQLite (project default) / In-memory (dev/tests only) / Other

**C4: Any compliance or regulatory requirements?**
Options: GDPR / PCI-DSS / HIPAA / None / Other

### Category D — Boundaries

**D1: What is explicitly OUT of scope for version 1?**
(Free text — user lists items. Prompt if nothing comes up: "What won't you build yet?")

**D2: Are there existing systems to integrate with?**
Options: Yes (describe) / No / Not decided / Other

## DDD Glossary Output Format

After all questions, the `docs/_work/requirements.md` file must contain this exact table:

```markdown
## DDD Glossary (Ubiquitous Language)

| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Order | A customer's purchase intent with line items | Aggregate Root |
| OrderLine | One product and quantity within an Order | Entity |
| Money | Amount with currency (EUR, USD) | Value Object |
| OrderPlaced | Raised when an Order is confirmed by the customer | Domain Event |
| OutOfStockException | Raised when a product has insufficient inventory | Domain Exception |
```

**Critical:** All downstream agents use THIS table as the single source of naming truth. Any term not in this table must NOT appear in code.

## UC/EC ID Format

Use cases:
```markdown
### UC-01: PlaceOrder
- **Actor:** Customer
- **Precondition:** Customer has items in cart and valid payment method
- **Steps:**
  1. Customer confirms cart
  2. System validates inventory
  3. System charges payment method
  4. System creates Order
- **Success:** Order is created with status Pending, OrderPlaced event raised
- **Test derivation:**
  - HAPPY PATH → `Order_UC01_PlaceOrder_WithValidItems_ReturnsOrderId`
  - EC-01a → `Order_EC01a_WhenOutOfStock_ThrowsOutOfStockException`
  - EC-01b → `Order_EC01b_WhenPaymentFails_OrderStaysPending`
```

Edge cases:
```markdown
## Edge Cases

| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Product out of stock | Throw OutOfStockException |
| EC-01b | UC-01 | Payment processing fails | Order stays Pending, no charge |
```

## Security-Sensitive Flags

After identifying use cases, ask:
"Which use cases involve authentication, authorization, or user-supplied input that affects data?"

These are flagged in requirements.md:
```markdown
## Security-Sensitive Use Cases

| Use Case | Reason |
|----------|--------|
| UC-02: Login | Authentication logic — requires OWASP review after implementation |
| UC-03: PlaceOrder | User input (quantities, amounts) used in domain logic |
```

These UC IDs get extra attention in the orchestrator's final security review (Phase 5).

- Legacy system migration?
- API contracts to honor?
- Data migration requirements?

### Category 4: Success Criteria

**Q4.1:** What does "done" look like?
- Define acceptance criteria
- Measurable outcomes
- Deployment checklist

**Q4.2:** Key success metrics?
- User adoption goals?
- Performance benchmarks?
- Business ROI targets?

## Usage Pattern

1. **Ask one question at a time**
2. **Wait for answer** before proceeding
3. **Clarify if vague** ("Can you give an example?")
4. **Confirm understanding** ("So you need X, Y, Z... is that right?")
5. **Show progress** ("Question 3 of 8...")
6. **Synthesize at end** (summarize all answers in structured format)

## Output Format

After all questions answered, synthesize into:

```json
{
  "clarification_id": "{date}-{slug}",
  "project_name": "...",
  "core_features": [
    {
      "name": "...",
      "priority": "must|nice",
      "description": "...",
      "estimated_effort": "..."
    }
  ],
  "technical_constraints": {
    "hosting": "...",
    "performance": "...",
    "security": "...",
    "database": "...",
    "integrations": []
  },
  "timeline": {
    "target_mvp_weeks": 0,
    "team_size": "...",
    "estimated_total_effort_days": 0
  },
  "success_criteria": [],
  "out_of_scope": [],
  "ready_for_planning": true
}
```

## Tips

- Be persistent but friendly ("I know that was a lot of questions, but this clarity will save us weeks later")
- Look for hidden constraints ("Have you thought about X?")
- Challenge assumptions ("Are you sure Auth is really needed for MVP?")
- Build trust ("All these answers help us design the right solution")
