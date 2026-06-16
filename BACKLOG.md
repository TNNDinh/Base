# Backlog

Tasks live as **individual files** in `backlog/{todo,in-progress,done}/`. This file is just the **index** - the agent reads only this file + the one task it picks, so tokens stay flat regardless of how many tasks accumulate.

## How to Use

- The agent reads this file, retrieves the **first** task in the `## TODO` section (link to a separate file)
- The agent reads exactly that 1 task file from `backlog/todo/`
- When starting work: move the file `backlog/todo/<name>.md` -> `backlog/in-progress/<name>.md` and update the `## IN PROGRESS` section here
- When finished: move the file `backlog/in-progress/<name>.md` -> `backlog/done/<name>.md` and update both sections
- Detailed format: see `backlog/_TEMPLATE.md`

## Ordering Rules in TODO

- **HIGH** at the top, **MEDIUM** in the middle, **LOW** at the bottom
- Within the same priority: maintain the insertion order (older tasks at the top)
- The filename `NNN-slug.md` is only for sorting display in the file explorer; the **actual order is determined by the order in this file**

---

## TODO

- (none)

## IN PROGRESS

- (none)

## DONE

- (none)

See `backlog/done/` - each completed task is a separate file containing a summary and commit link.
