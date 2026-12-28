---
code: INC-PAY-030
team: payments
service: payout-job
title: Payouts late because the ledger was late
date: 2026-08-31
---

## What happened

At 07:00 the alert `PAYOUT-MISSED` fired. The log of `payout-job` ended with "waiting for ledger". It was a normal working day.

## Cause

The job starts only when every balance is up to date. The ledger queue still held 9,700 messages, because month-end corrections had been imported at 05:30.

## Fix

The workers were scaled to 8 at 07:20. The queue was empty at 08:35, and the payouts were sent at 08:36, long before the bank's limit of 14:00.

## Lesson

Do not start the payout by hand. It would pay old balances.
