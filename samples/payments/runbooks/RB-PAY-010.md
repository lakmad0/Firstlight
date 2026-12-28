---
code: RB-PAY-010
team: payments
service: payout-job
title: Payouts to shops were not sent
date: 2026-09-04
---

## Symptoms

- Alert `PAYOUT-MISSED`: no payout file was sent to the bank before 07:00.

## Checks

1. Is today a bank holiday? Then no payout is expected.
2. Is the ledger queue empty? The job waits until every balance is up to date.
3. Read the last line in the log of `payout-job`.

## Steps

- The queue is not empty: follow RB-PAY-005. The payout starts by itself afterwards.
- The job stopped with an error: start `payout-job` again. It never pays the same payout twice.
- It is later than 13:30: call the bank. Files that arrive after 14:00 are paid the next working day.
