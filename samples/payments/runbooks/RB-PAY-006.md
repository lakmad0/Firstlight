---
code: RB-PAY-006
team: payments
service: payments-db
title: Database disk is almost full
date: 2026-05-20
---

## Symptoms

- Alert `DB-DISK-LOW`: less than 10% of the disk is free.
- Below 5%, writes stop with `PG-53100: disk full`.

## Steps

1. Check the size of the write-ahead log folder. If it is larger than 50 GB, a replica has stopped reading.
2. Remove the replication slot of the stopped replica. The log shrinks within minutes.
3. If the log is small, increase the disk by 20%. This needs no restart.

## Do not

Never delete files from the write-ahead log folder by hand. The database may not start again.
