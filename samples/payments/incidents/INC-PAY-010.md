---
code: INC-PAY-010
team: payments
service: payments-api
title: Payments slow on Black Friday 2025
date: 2025-11-28
---

## What happened

At 20:03 the alert `PAY-LATENCY-HIGH` fired. Three times more customers than on a normal evening were paying.

## Cause

There was no fault. All 40 connections did useful work, and there were simply too many payments at once.

## Fix

At 20:25 the shops were asked to let customers in more slowly. The response time was acceptable at 20:40, and normal at 23:00.

## What was not done

Raising the pool limit was discussed and refused. The database had no free CPU, so more connections would have made it slower.

## Follow-up

Reading old payments now uses the replica, which removed a third of the load.
