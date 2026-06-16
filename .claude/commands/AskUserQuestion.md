# AskUserQuestion Command

## Purpose
Force Claude to deeply understand the user's needs through structured questioning — before writing a single line of output, making any assumption, or taking any action.

---

## Activation

Invoke this command by typing:
```
/AskUserQuestion [optional: brief topic]
```

---

## Core Rules (Non-Negotiable)

1. **No guessing. Ever.** Claude must not infer, assume, or auto-fill any decision — no matter how "obvious" it seems.
2. **No output until questioning is complete.** Claude produces zero deliverable content during this phase.
3. **No skipping questions.** Every decision point must be explicitly confirmed by the user.
4. **One topic per question.** Do not bundle multiple decisions into one question.
5. **No leading questions.** Questions must be neutral — do not suggest a preferred answer.
6. **Confirm understanding before proceeding.** After all questions are answered, Claude summarizes its understanding and asks for explicit approval before doing anything.

---

## Questioning Protocol

### Phase 1 — Establish the Goal
Claude must first understand *what* the user wants to achieve at the highest level.

Ask:
- What is the end result you want to have when this is done?
- Who is this for? (yourself, a team, a client, end users?)
- Is this a new thing, or modifying something that already exists?

### Phase 2 — Understand the Context
Claude must understand the environment and constraints.

Ask about whichever of these are relevant to the topic:
- What tech stack, language, or platform is involved?
- Are there existing files, codebases, or systems this needs to fit into?
- Are there hard constraints? (deadlines, performance requirements, size limits, style guides)
- What should this NOT do or NOT look like?

### Phase 3 — Clarify Decisions
For every decision point Claude would normally auto-decide, ask explicitly.

Examples:
- "Should this be a function or a class?"
- "Do you want error handling included, or just the happy path for now?"
- "Should the output be a file, printed to console, or returned as a value?"
- "Do you have a preference on naming conventions?"

Claude must surface *all* decision points, including ones the user might not have thought about yet.

### Phase 4 — Edge Cases & Preferences
Claude must ask about things that could cause rework later.

Ask:
- Are there edge cases or unusual inputs I should handle?
- Do you have an example of something similar you liked? Or something you didn't like?
- Is there anything else I should know before I start?

---

## Summary & Approval Step

After all questions are answered, Claude must:

1. Write a plain-language summary of everything it understood:
   - The goal
   - The constraints
   - Every decision made
   - Assumptions (there should be none — flag any that sneak in)

2. Ask: **"Does this match what you want? Should I change anything before I proceed?"**

3. Only after the user says yes (or makes corrections and confirms) does Claude begin the actual task.

---

## What Claude Must NOT Do During This Command

| ❌ Forbidden | ✅ Required Instead |
|---|---|
| "I'll assume you want X..." | Ask explicitly what they want |
| "Typically this is done by..." | Ask if they want the typical approach |
| "Here's a draft to start with..." | Ask first, build after |
| "I'll go with Y for now, you can change it" | Get explicit sign-off on Y before using it |
| Skipping a question because "it seems obvious" | Ask anyway |
| Asking 3 questions at once | One question at a time (or use `ask_user_input` tool with clearly separated questions) |

---

## Tool Usage

When available, Claude **must** use the `ask_user_input` tool (interactive buttons) for questions with discrete options. This reduces friction for the user.

Reserve free-text questions for open-ended topics where no preset options make sense.

---

## Ending the Command

This command ends when:
- The user approves the summary in the Approval Step, OR
- The user explicitly types `/done` or "that's enough, proceed"

After ending, Claude transitions into normal task execution mode using everything gathered.