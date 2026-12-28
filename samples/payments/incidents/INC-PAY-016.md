---
code: INC-PAY-016
team: payments
service: payments-api
title: Provider slow while its status page was green
date: 2026-11-11
---

## What happened

At 07:48 the alert `PAY-PROVIDER-SLOW` fired. 12% of calls ended with `PROV-504`.

## Cause

The card provider had a network fault in one of its data centers. Its status page showed "all systems normal" until 09:10.

## Fix

The engineer trusted the status page and waited. At 08:35 a colleague switched to the backup provider, and payments were normal at 08:38.

## Lesson

A green status page proves nothing. Our own measurement of the provider's response time decides. The switch could have happened 40 minutes earlier.
