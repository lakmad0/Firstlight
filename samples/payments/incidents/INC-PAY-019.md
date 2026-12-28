---
code: INC-PAY-019
team: payments
service: ledger-worker
title: Too many workers slowed down payments
date: 2026-08-27
---

## What happened

At 16:10 the ledger queue was growing, and an engineer scaled `ledger-worker` from 3 to 12. At 16:14 the alert `PAY-LATENCY-HIGH` fired, and the log showed `PG-53300: too many connections`.

## Cause

Each worker uses 4 database connections, so 12 workers needed 48. Together with the 40 of `payments-api`, this was more than the 80 that `payments-db` accepts.

## Fix

The workers were scaled down to 5 at 16:22. Payments were normal at 16:25, and the queue was empty at 17:40.

## Lesson

The limit of 8 workers in RB-PAY-005 protects the payments, not the queue.
