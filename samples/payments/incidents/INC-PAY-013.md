---
code: INC-PAY-013
team: payments
service: fraud-check
title: A new fraud rule blocked good customers
date: 2026-08-06
---

## What happened

At 11:10 the alert `PAY-DECLINES-HIGH` fired. 31% of payments were declined, across all banks.

## Cause

A new fraud rule should have blocked more than ten payments from one address in a minute. It was saved as more than one. Families, offices and everyone on the same mobile network were blocked with `FRAUD-BLOCKED`.

## Fix

The fraud team undid the rule at 11:42. The share of declined payments was 8% at 11:50.

## Follow-up

New rules now run for one day in a mode that only counts and does not block.
