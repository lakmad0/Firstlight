---
code: INC-PAY-021
team: payments
service: ledger-worker
title: Totals were different, but no money was missing
date: 2026-06-10
---

## What happened

At 04:00 the alert `LEDGER-MISMATCH` fired. The ledger showed 41 payments fewer than the card provider.

## Cause

The provider ends its day at midnight UTC. Our comparison used local time, which is two hours ahead in summer. The 41 payments belonged to the next day on our side.

## Fix

The comparison was started again for both days together, and the totals were equal.

## Follow-up

The comparison now uses UTC on both sides.
