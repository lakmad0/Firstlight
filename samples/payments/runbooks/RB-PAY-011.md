---
code: RB-PAY-011
team: payments
service: webhook-sender
title: Payment messages to shops are late
date: 2025-10-07
---

## Symptoms

- Alert `WEBHOOK-LAG-HIGH`: shops receive the result of a payment more than 5 minutes late.

## Checks

1. Group the waiting messages by shop. Often one shop causes most of them.
2. Check how that shop answers: slowly, with errors, or not at all.

## Steps

- One shop does not answer: pause that shop with the job `pause-shop-messages`, and tell its contact person.
- Many shops are late: scale `webhook-sender` up to 10 instances.

## Note

Paused messages are kept for seven days and are sent in the right order later.
