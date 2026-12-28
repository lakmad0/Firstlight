---
code: RB-PAY-008
team: payments
service: fraud-check
title: Fraud check is slow or down
date: 2026-08-20
---

## Symptoms

- Alert `FRAUD-TIMEOUT`: the fraud check needs more than 1 second.
- Payments are slow, but database connections and the card provider are normal.

## Steps

1. Check the CPU use of `fraud-check`. If it is above 85%, scale from 3 to 6 instances.
2. If it does not recover within five minutes, turn on the setting `payments.fraud-rules-only`. Payments are then checked with simple rules and no model.
3. Tell the fraud team when the setting is on. They check large payments by hand.
4. Turn the setting off after 30 normal minutes.

## Do not

Never turn the fraud check off completely. The contract with the card provider does not allow it.
