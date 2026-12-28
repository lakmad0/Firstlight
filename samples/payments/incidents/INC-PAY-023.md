---
code: INC-PAY-023
team: payments
service: payments-db
title: Support saw old payment states
date: 2026-08-13
---

## What happened

At 09:15 customer support reported that paid orders still looked unpaid. New payments worked. The alert `DB-REPLICA-LAG` had fired at 09:02.

## Cause

The monthly report ran on the replica. It had been moved there after INC-PAY-001. The replica paused incoming changes so that the report could finish, and was 38 minutes behind.

## Fix

The report was stopped at 09:32. The replica was up to date at 09:41.

## Lesson

Moving the report protected the payments but moved the problem to support. The report now starts at 22:00.
