---
code: INC-PAY-031
team: payments
service: webhook-sender
title: One slow shop delayed all others
date: 2026-08-04
---

## What happened

At 14:20 the alert `WEBHOOK-LAG-HIGH` fired. 210 shops received payment results up to 25 minutes late, so their customers saw "payment pending".

## Cause

One shop answered each message after 30 seconds. All senders were busy waiting for that shop.

## Fix

The shop was paused with `pause-shop-messages` at 14:41. The others were up to date at 14:49.

## Follow-up

The sender now gives up after 5 seconds and tries that shop again later.
