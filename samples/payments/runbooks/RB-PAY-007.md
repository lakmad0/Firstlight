---
code: RB-PAY-007
team: payments
service: payments-api
title: Payments API is slow (old version)
date: 2024-09-02
---

## Status

Replaced by RB-PAY-001. Kept for history.

## Steps

1. Restart all instances of `payments-api` at the same time.
2. Raise the database pool limit from 20 to 40.

## Why it was replaced

Restarting everything at once stopped all payments for three minutes, and the pool limit has been 40 since October 2024.
