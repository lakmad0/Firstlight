---
code: INC-STO-021
team: storefront
service: cart-service
title: Cart store nearly full on Black Friday 2026
date: 2026-11-27
---

## What happened

At 20:10 the memory of the cart store reached 86%. No customer was affected.

## Cause

There were five times more visitors than usual. The preparation in RB-STO-009 had been done, and memory was at 35% in the morning. But the runbook does not say how much memory the store needs for so many visitors.

## Fix

The memory was doubled at 20:18, while the shop kept running. Use fell to 44%.

## Follow-up

An alert now fires at 75%, not at 90%. The other services had no problems during the sale.
