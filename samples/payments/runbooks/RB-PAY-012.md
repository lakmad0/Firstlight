---
code: RB-PAY-012
team: payments
service: payments-db
title: Database replica is behind
date: 2026-08-14
---

## Symptoms

- Alert `DB-REPLICA-LAG`: the replica is more than 60 seconds behind.
- Customer support sees old payment states, while new payments work.

## Checks

1. Look for a long query on the replica. Reports run there.
2. Check the network use between the two servers.
3. Check whether a large data change is running on the main database.

## Steps

- A report is the cause: stop it, and start it again after 22:00.
- A data change is the cause: wait. The replica catches up by itself.
- The replica has stopped completely: watch the disk of the main database, and follow RB-PAY-006 if it fills up.

## Do not

Do not switch over to a replica that is behind. The newest payments would be lost.
