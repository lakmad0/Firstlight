---
code: INC-PAY-009
team: payments
service: payments-api
title: Out of connections because of a forgotten session
date: 2026-07-24
---

## What happened

At 14:37 the log showed `PG-53300: too many connections`. Connections were at 40 of 40. No report was running.

## Cause

A developer had opened a transaction by hand on `payments-db`, changed one row, and gone to a meeting. Other requests waited for that row and kept their connections.

## Fix

The open session was stopped at 14:58. Connections fell to 17 within two minutes.

## What did not help

Restarting `payments-api` at 14:45. The new requests waited for the same row again.

## Follow-up

Sessions opened by people are now closed after ten idle minutes.
