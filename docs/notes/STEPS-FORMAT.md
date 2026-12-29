# Format of the `<feature>-steps.md` files

One file per feature, from E7 on (`E7-steps.md`, `E8-steps.md`, …). It is the only place where burst progress is recorded: the Progress pane reads it, so no separate overview is needed. `E6-steps.md` is older and stays a table.

```markdown
# E7 steps: Security headers

Free text: links, rules for every burst.

## Burst II: Response Headers, Content Security Policy
Covers: H2, H3, H5
- [x] **concept** (29.12): III. Response Headers, IV. Content Security Policy
- [ ] ◐ **note**: `docs/notes/E7.md` III–IV
- [ ] **practice**: security-headers middleware + CSP
  - details and proof, as many lines as needed

## Wrap-up
- [ ] **handoff**: E7-done handoff

## Findings
None yet.
```

| Part | Rule |
|---|---|
| `## Burst II: title` | One section per burst, in order. Steps outside the bursts get a plain section (`## Start`, `## Wrap-up`). |
| `Covers:` | Optional, directly under the heading: the decisions the burst closes. |
| `- [ ] **label**: text` | One step, on one line. The label is unique within its section. A burst has `concept`, `note` and `practice`. |
| Status | `- [ ]` open, `- [ ] ◐` in progress, `- [x]` done. |
| `(29.12)` | Optional, after the label: the day the step was done. |
| Indented `- …` | Details and proof of the step above. |
| Sections without checkboxes | Free text (Findings, Decisions). The pane ignores them. |

- **Current burst:** the first section with an unfinished step. **Next step:** its first unfinished step. Neither is written down, so neither can go stale.
- A line that starts with `- [` but doesn't follow the format is reported in the pane with its line number.
