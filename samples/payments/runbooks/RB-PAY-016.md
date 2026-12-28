---
code: RB-PAY-016
team: payments
service: ledger-worker
title: Ledger and provider totals are different
date: 2026-10-05
---

## Symptoms

- Alert `LEDGER-MISMATCH`, after the daily comparison at 04:00.

## Checks

1. Look in the queue `ledger-parked`. Every parked message is missing in the ledger.
2. Compare the first and last payment of the day on both sides. Since June 2026 both should end the day at midnight UTC.
3. Search for refunds that exist on one side only.

## Steps

- Parked messages: correct them and send them back with the job `return-parked`.
- Payments near midnight are on different days: start the comparison again for two days together.
- Still different: create a ticket for the finance team with the amount and the date.

## Do not

Never write a correction in the ledger by hand to make the totals equal.
