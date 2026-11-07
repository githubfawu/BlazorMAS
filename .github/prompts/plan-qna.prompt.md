---
name: plan-qna
description: "Interactive planning session — gathers requirements through structured questions and produces docs/_work/requirements.md + docs/_work/plan.md. Works in VS Code Chat and Copilot CLI Chat."
agent: clarify-blazor
argument-hint: "Describe your project briefly, or enter 'file:docs/existing.md' to load an existing requirements file"
---

${input:initialDescription:Describe what you want to build (or enter: file:docs/existing-requirements.md to load from file)}

Begin the requirements gathering workflow using the description above as the starting context.

**If the `vscode_askQuestions` tool is available** (VS Code local agent mode):
Use it to ask structured multiple-choice questions — one at a time, with 3–5 options and always an "Other (please describe)" as the last option.

**If `vscode_askQuestions` is NOT available** (Copilot CLI Chat mode):
Ask questions as plain text, one at a time. Format each question as:

```
❓ Question N of ~8: {question text}

Options:
  1. {option}
  2. {option}
  3. {option}
  4. Other — please describe

Your answer:
```

Wait for the user to reply before asking the next question.

After all questions are answered, write `docs/_work/requirements.md`, then hand off to `planner-blazor` to produce `docs/_work/plan.md`.
