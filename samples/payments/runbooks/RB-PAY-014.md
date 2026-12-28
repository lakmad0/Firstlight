---
code: RB-PAY-014
team: payments
service: payments-db
title: Queries wait for a lock
date: 2026-10-01
---

## Symptoms

- Alert `DB-LOCK-WAIT`, or log message `PG-55P03: lock not available`.
- Payments fail or hang, but the CPU of the database is low.

## Steps

1. List the blocked queries on `payments-db` and find the one that blocks the others.
2. If it is a change to a table or an index, stop it. The change is undone automatically.
3. If it is a normal query, wait one minute, and then stop it.
4. Confirm that no query waits longer than 1 second.

## Different problem

`PG-40P01: deadlock detected` is not this problem. The database solves a deadlock alone, and the service repeats the query. Create a ticket if it happens more than ten times a day.
