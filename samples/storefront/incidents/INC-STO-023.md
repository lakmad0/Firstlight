---
code: INC-STO-023
team: storefront
service: login-service
title: Bots tried stolen passwords
date: 2026-08-16
---

## What happened

At 03:40 the alert `LOGIN-ATTEMPTS-HIGH` fired with 14,000 attempts per minute. `LOGIN-FAILS-HIGH` fired one minute later.

## Cause

Someone tried names and passwords that had been stolen from another website. 212 accounts used the same password there and were opened.

## Fix

The puzzle was switched on at 03:58, and the attempts fell by 95%. The 212 customers had to choose a new password. No order was made from their accounts.

## Follow-up

The puzzle now appears automatically above 2,000 attempts per minute. RB-STO-007 was written.
