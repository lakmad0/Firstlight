---
code: INC-PAY-020
team: payments
service: ledger-worker
title: Messages refused after a new currency was added
date: 2026-09-16
---

## What happened

At 09:35 the alert `LEDGER-QUEUE-HIGH` fired. Many different messages failed with `LEDGER-422`, not only one.

## Cause

Payments in a new currency had been switched on that morning. The currency was missing from the list that the ledger uses, so the worker refused every payment in it.

## Fix

The currency was added to the list at 10:15. The messages were then accepted without any other change.

## What did not help

Moving messages to `ledger-parked` one by one. 300 more arrived in the same time.

## Follow-up

The payment service and the ledger now read the same list of currencies.
