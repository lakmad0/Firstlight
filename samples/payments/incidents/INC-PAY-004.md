---
code: INC-PAY-004
team: payments
service: ledger-worker
title: Balances were four hours late
date: 2026-05-17
---

## What happened

At 06:40 the alert `LEDGER-QUEUE-HIGH` fired with 21,000 waiting messages. Payments worked normally.

## Cause

The disk of `payments-db` was 96% full. A replica had been switched off a week earlier, but its replication slot was still there, so the write-ahead log grew to 180 GB.

## Fix

The replication slot was removed at 08:05. The queue was empty at 10:30.

## Lesson

The first 40 minutes were lost by adding more workers. That could not help, because the database refused all writes.
