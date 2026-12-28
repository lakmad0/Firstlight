---
code: RB-PAY-013
team: payments
service: payments-db
title: Switch over to the database replica
date: 2026-10-23
---

## When

Only when the main database does not answer for five minutes and cannot be started. Two people decide together.

## Steps

1. Confirm that the replica is less than 5 seconds behind. If it is not, call the database engineer on duty.
2. Stop `ledger-worker`, so that nothing is written in the middle of the change.
3. Start the job `promote-replica`.
4. Restart `payments-api` one instance at a time. It remembers the address of the old database until it restarts.
5. Start `ledger-worker` again and make one test payment.

## Afterwards

Never start the old main database again as it is. Two main databases would accept different payments.
