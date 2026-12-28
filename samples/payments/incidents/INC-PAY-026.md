---
code: INC-PAY-026
team: payments
service: payments-db
title: Payments failed after a successful switch
date: 2026-10-21
---

## What happened

At 02:12 the main database stopped because of a broken disk. The replica became the main database at 02:26, without losing payments. But payments kept failing until 02:51.

## Cause

`payments-api` had saved the network address of the old database and kept calling it. The address is read only when the service starts.

## Fix

A rolling restart of `payments-api` at 02:44 solved it.

## Follow-up

The restart is now a step in RB-PAY-013. A practice switch takes place every three months.
