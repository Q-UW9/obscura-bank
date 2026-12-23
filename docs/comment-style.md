# Comment style

How comments are written in this repo: C#, TypeScript/TSX, SQL and bash. It's derived from my own code (E1–E4). Anyone proposing code here, human or agent, follows it.

## Core rules (every language)

- **Above the code, not beside it.** One short thought per line. A longer explanation is several stacked short lines, wrapped by hand at about 80 characters, never one long sentence.
- **Few periods.** The last line usually has none. Use `!` only for must-never rules (`must never be stored!`).
- **Say why, not what.** The code shows what happens. The comment gives the reason, the attack it stops, or the decision behind it.
- **Connectors instead of full sentences:**

  | Sign | Meaning | Example |
  |---|---|---|
  | ` - ` | an aside or qualification | `// Display only - the canonical form is what gets stored` |
  | `:` | "here is why / here is what" | `// No account id in the request: the sender is the session user` |
  | `->` | a flow, a result or a consequence | `// User input -> canonical form`, `// -> catches every single wrong character` |
  | `=` | a meaning or a definition | `// false = malformed or wrong check character`, `// Challenge = 401` |
  | `/` | alternatives | `// 400 malformed input / own account` |

- **Parentheses** for references and side facts: feature IDs `(E4)`, error codes `(40P01)`, follow-ups `(real protection with B4)`, `(-> 400, never a DB lookup)`.
- **CAPITALS for one stressed word**, sparingly: `// dashes and ANY whitespace`, `// Alice CAN afford max + 1`.
- **First person is fine:** `// My own authentication scheme as the default`.
- **No doc-comment blocks:** no XML doc (`///`) and no JSDoc (`/** */`).

## Structure

- **Header comment** per file, type or endpoint: what it is, plus the feature ID.
  `// POST /api/transfers over HTTP (E4)`, `// All SQL for sessions (E2)`, `// Account numbers in the client (E4)`.
- **Response or status lists** as one line per case:
  ```csharp
  // 201 { balance } on success
  // 400 malformed input / own account
  // 404 unknown or frozen recipient (identical)
  ```
- **Numbered steps** for a multi-step procedure, one per block: `// 1. Resolve both accounts - plain reads, no lock yet`, `// Step 2: send - ...`.
- **Aligned examples** are fine when they show a transformation:
  ```csharp
  // Stored canonical: 13 characters, no dashes  -> 7K3M9QX2BWT4H
  // Shown grouped:                              -> 7K3M-9QX2-BWT4-H
  ```
- **Trailing same-line comments** only for tiny facts (a unit, a value, a status): `// in bytes, so 256 bits`, `// 404 - also a frozen recipient`.
- **Edit markers** in code proposed for paste mode: `// CHANGED: <what>` above the changed line. They're removed once pasted, unless they still explain something.

## Test labels (the nuance)

The **`=` names the attack**. A **`:`** after it adds the concrete case:

```csharp
// Attack = double spend
// 10 simultaneous transfers of 30 from a balance of 100: exactly 3 can be covered

// Attack = overdraft: one piconero more than you have

// Attack-ish = deadlock: A->B and B->A at the same moment, 20 rounds
```

- `Attack = <name>`: the test performs this attack and checks that it fails.
- `Attack-ish = <name>`: not malicious, but the same kind of failure (a race, a deadlock).
- `Guard = <what>`: a test that protects a setup assumption (e.g. tests must use `obscura_test`).
- Other tests get a plain one-line intent: `// The boundary: the whole balance is allowed, and leaves exactly 0`.

The early E1 tests still have a few `Attack:` / `Guard:` labels. From E4 on, the label is always `=`. Old tests don't need rewriting.

## Per language

| Language | Line comment | Notes |
|---|---|---|
| C# | `//` | no `///` XML doc |
| TS | `//` | no JSDoc |
| TSX (inside JSX) | `{/* ... */}` | same wording; `//` everywhere outside JSX |
| SQL (migrations) | `--` | file header: `-- 0006: public account numbers - E4`, then the why lines; comments may sit inside statements, above a constraint |
| bash | `#` | function header says what it does and how it's called: `# obscura test [--server\|--client] [--filter <expr>]` |
