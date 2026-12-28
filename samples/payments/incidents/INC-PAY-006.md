---
code: INC-PAY-006
team: payments
service: payments-api
title: Slow payments after a release
date: 2026-07-02
---

## What happened

At 10:12, eight minutes after release 4.18, the alert `PAY-LATENCY-HIGH` fired.

## Cause

The release removed a database index that looked unused. The search for a customer's saved cards then read the whole table.

## Fix

Release 4.18 was rolled back at 10:25, but the payments stayed slow, because a rollback does not bring back an index. The index was created again at 10:51.

## Lesson

Roll back database changes separately from the code.
