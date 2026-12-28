---
code: INC-PAY-032
team: payments
service: webhook-sender
title: More senders made the delay worse
date: 2026-09-10
---

## What happened

At 16:30 the alert `WEBHOOK-LAG-HIGH` fired during a sale. The engineer scaled `webhook-sender` from 3 to 10, as RB-PAY-011 says. The delay grew from 6 to 19 minutes.

## Cause

Many shops use the same hosting company, and it accepts only a limited number of calls per second. It refused the additional calls with `HTTP-429`, and each refused message was tried again.

## Fix

The number of senders was set to 4 at 17:05. The delay was gone at 17:30.

## Follow-up

The highest number of senders is now 4. RB-PAY-011 has not been updated yet.
