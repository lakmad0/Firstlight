---
code: INC-STO-014
team: storefront
service: catalog-api
title: A discount started one hour too early
date: 2026-10-29
---

## What happened

At 23:00 the prices of a weekend sale appeared in the shop. The sale should have started at midnight. The alert `PRICE-CHECK-FAILED` did not fire, because no import had run.

## Cause

Clocks had been set back by one hour on 25 October. The sale had been planned before that day, and its start was saved with the summer time.

## Fix

The sales manager decided to keep the lower prices. 85 orders were made in that hour.

## Follow-up

Start times are now saved with the name of the time zone, not with a fixed difference.
