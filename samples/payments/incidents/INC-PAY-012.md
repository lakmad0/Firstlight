---
code: INC-PAY-012
team: payments
service: payments-api
title: One bank declined all its cards
date: 2026-05-29
---

## What happened

At 17:20 the alert `PAY-DECLINES-HIGH` fired, with 24% of payments declined.

## Cause

One large bank had a fault and declined every card that it had issued. Cards of other banks worked normally.

## Fix

There was nothing to repair on our side. The bank solved its fault at 19:05.

## What did not help

The backup provider was switched on at 17:35. The same cards were declined there, and saved cards stopped working for everyone. It was switched off at 17:50.

## Lesson

Group declined payments by bank before changing anything.
