---
code: INC-PAY-007
team: payments
service: fraud-check
title: Slow payments while the database was healthy
date: 2026-08-19
---

## What happened

At 12:04 the alert `PAY-LATENCY-HIGH` fired. Database connections were at 18 of 40, and the card provider answered in 310 ms. The usual two causes were ruled out in five minutes.

## Cause

A new fraud model needed four times more CPU. All three instances of `fraud-check` ran at 100%, and each payment waited 3 seconds for them.

## Fix

At 12:31 the service was scaled from 3 to 6 instances. Response time was normal at 12:36.

## Follow-up

The dashboard "Payments API" now shows the time of the fraud check, and RB-PAY-008 was written.
