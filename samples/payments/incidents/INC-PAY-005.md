---
code: INC-PAY-005
team: payments
service: ledger-worker
title: One message blocked the ledger queue
date: 2026-06-21
---

## What happened

At 13:15 the alert `LEDGER-QUEUE-HIGH` fired with 6,200 waiting messages. Disk space was normal.

## Cause

A refund in a currency without decimals was written with two decimals. The worker refused it with `LEDGER-422` and tried again, more than 900 times.

## Fix

The message was moved to `ledger-parked` at 13:41. The queue was empty at 13:58. The refund was corrected the next day.
