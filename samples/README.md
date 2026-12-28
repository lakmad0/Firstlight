# Sample documents

30 runbooks and 60 past incidents for two made-up teams. An AI model drafted them for this project. All companies, systems and events are invented.

## Format

`samples/<team>/<runbooks or incidents>/<code>.md`

| Header field | Meaning |
|---|---|
| `code` | `RB-PAY-001` for a runbook, `INC-PAY-001` for an incident. It never changes. |
| `team` | Who may see the document. Must match the folder. |
| `service` | The service it is about |
| `title` | Short title |
| `date` | Last update of a runbook, or the day of an incident |

## Difficult on purpose

Search that looks good on easy data can still fail in real use, so the documents contain traps:

| Trap | Example |
|---|---|
| Same alert, different cause | `PAY-LATENCY-HIGH` has seven causes, for example in INC-PAY-001, INC-PAY-002 and INC-PAY-007 |
| Same symptom in another team | "Out of connections" in INC-PAY-001 and INC-STO-002 |
| Same event seen by both teams | INC-PAY-011 and INC-STO-009 |
| Old runbook that is now wrong | RB-PAY-007 and RB-STO-013 |
| Runbook that a later incident proved wrong, with no warning in it | RB-PAY-011 and INC-PAY-032 |
| Almost the same task, different steps | Certificate renewal in RB-PAY-004 and RB-STO-004 |
| Usual cause ruled out | INC-PAY-022 looks like INC-PAY-021 |
| Alert without a fault | INC-PAY-029 |
| Missing runbook | Wrong setting in INC-STO-004, double payments in INC-PAY-015 |
| Exact codes that only keyword search finds well | `PG-53300`, `LEDGER-422` |

Files directly in this folder, such as this one, are not imported.
