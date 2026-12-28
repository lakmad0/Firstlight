---
code: INC-PAY-024
team: payments
service: payments-db
title: Disk filled up by an audit table
date: 2026-11-19
---

## What happened

At 03:30 the alert `DB-DISK-LOW` fired with 8% free. The write-ahead log folder had only 6 GB, so this was not the fault of INC-PAY-004.

## Cause

The table with audit events had grown to 900 GB. A cleaning job should delete events older than 13 months, but it had failed every night since August.

## Fix

The disk was increased by 20% at 03:55, without a restart. The cleaning job was repaired the next day.

## Follow-up

A job that fails three nights in a row now creates a ticket.
