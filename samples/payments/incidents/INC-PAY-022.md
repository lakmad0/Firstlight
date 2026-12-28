---
code: INC-PAY-022
team: payments
service: ledger-worker
title: Parked messages were forgotten for nine days
date: 2026-10-02
---

## What happened

At 04:00 the alert `LEDGER-MISMATCH` fired with a difference of 4,310 euros. The engineer first suspected the time zone, as in INC-PAY-021, but the comparison already used UTC.

## Cause

On 23 September, 37 messages had been moved to `ledger-parked` during a small fault. No ticket was created, and nobody corrected them.

## Fix

The messages were corrected and sent back with the job `return-parked` at 11:20. The totals were equal at the next comparison.

## Follow-up

An alert now fires when a message has been parked for more than one day.
