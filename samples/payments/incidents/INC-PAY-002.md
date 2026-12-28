---
code: INC-PAY-002
team: payments
service: payments-api
title: Payments slow because of the card provider
date: 2026-04-09
---

## What happened

At 19:32 the alert `PAY-LATENCY-HIGH` fired. It looked like the incident of March, INC-PAY-001, so the engineer first looked for long database queries and found none.

## Cause

The card provider answered in 6 seconds instead of 300 ms. Requests held their database connection while they waited, so the connection count rose to 34 of 40 as a side effect.

## Fix

The backup provider was switched on at 20:10. Response time was normal at 20:12.

## Lesson

A high connection count is not always the cause. Check the provider's response time before searching the database.
