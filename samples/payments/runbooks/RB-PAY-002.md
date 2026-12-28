---
code: RB-PAY-002
team: payments
service: payments-api
title: Database connections are used up
date: 2026-06-03
---

## Symptoms

- Log message `PG-53300: too many connections` or `timeout while waiting for a connection`.
- Connections in use stay at 40 of 40.

## Cause

Usually a request keeps its connection open while it waits for something else, or a report runs on the main database.

## Steps

1. List the oldest active queries on `payments-db`.
2. If one query is older than 5 minutes and comes from a report, stop that query.
3. If many connections are idle inside a transaction, restart `payments-api` one instance at a time.
4. Watch the connection count for 15 minutes. It should stay under 25.

## Escalate

Call the database engineer on duty if the count climbs again within 15 minutes.
