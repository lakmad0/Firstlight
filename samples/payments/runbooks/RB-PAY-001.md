---
code: RB-PAY-001
team: payments
service: payments-api
title: Payments API is slow
date: 2026-06-03
---

## Symptoms

- Alert `PAY-LATENCY-HIGH`: the slowest 5% of requests take longer than 2 seconds.
- Customers wait at checkout, but most payments succeed in the end.

## Checks

1. Open the dashboard "Payments API" and compare database connections in use with the pool limit of 40.
2. Compare the response time of the card provider with its usual 300 ms.
3. Check whether a release happened in the last hour.

## Decision

- Connections at the limit: follow RB-PAY-002.
- Card provider is slow, connections are normal: follow RB-PAY-003.
- A release happened just before the alert: roll it back first, then investigate.

## Do not

Do not restart the service before checking the connections. A restart hides the cause, and the problem returns within the hour.
