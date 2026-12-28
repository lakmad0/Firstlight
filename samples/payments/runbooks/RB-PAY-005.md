---
code: RB-PAY-005
team: payments
service: ledger-worker
title: Ledger worker queue is growing
date: 2026-05-20
---

## Symptoms

- Alert `LEDGER-QUEUE-HIGH`: more than 5,000 messages wait.
- Payments work, but account balances are late.

## Checks

1. Look for the same message failing again and again. It has a high attempt number.
2. Check free disk space on `payments-db`. The worker stops writing when less than 5% is free.
3. Check whether the number of workers is at least 3.

## Steps

- One failing message: move it to the queue `ledger-parked` and create a ticket.
- Low disk space: follow RB-PAY-006.
- Too few workers: scale to 5. Do not go above 8, because each worker uses 4 database connections.
