---
code: INC-PAY-025
team: payments
service: payments-db
title: All payments stopped while an index was created
date: 2026-09-29
---

## What happened

At 11:00 every payment hung, and the alert `DB-LOCK-WAIT` fired. The CPU of the database was only 12%.

## Cause

An index was created on the payments table with the normal command. That command blocks all writes until it is finished.

## Fix

The command was stopped at 11:07, and payments worked again within seconds. The index was created that night with the option that does not block writes.

## Follow-up

The pipeline now refuses a database change that creates an index in the blocking way. RB-PAY-014 was written.
