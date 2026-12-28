---
code: INC-PAY-008
team: payments
service: payments-api
title: Two instances carried all the traffic
date: 2026-09-03
---

## What happened

At 08:50 the alert `PAY-LATENCY-HIGH` fired. Connections, provider and fraud check were normal. No release had happened for three days.

## Cause

A change to save costs had lowered the smallest number of instances from 6 to 2. During the quiet night the service shrank to 2. The morning traffic came faster than new instances could start.

## Fix

The engineer set the number to 6 by hand at 09:14. Response time was normal at 09:20.

## Follow-up

The smallest number is 4 during the day. There is still no runbook for this case.
