---
code: RB-PAY-015
team: payments
service: payments-api
title: Many card payments are declined
date: 2026-08-07
---

## Symptoms

- Alert `PAY-DECLINES-HIGH`: more than 15% of payments are declined. Normal is about 8%.
- The response time is normal.

## Checks

1. Group the declined payments by reason.
2. Group them by the bank that issued the card.
3. Check whether the fraud rules were changed today.

## Decision

- Mostly one bank: the problem is at that bank. Tell customer support and wait.
- Mostly the reason `FRAUD-BLOCKED`: ask the fraud team to undo the last rule change.
- All banks and all reasons: follow RB-PAY-003.

## Note

Do not switch to the backup provider because of one bank. The same bank declines the card there too.
