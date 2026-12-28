---
code: INC-PAY-001
team: payments
service: payments-api
title: Checkout slow for 48 minutes
date: 2026-03-14
---

## What happened

At 02:05 the alert `PAY-LATENCY-HIGH` fired. The slowest 5% of requests took 9 seconds. About 1 in 20 payments failed.

## Cause

A monthly report ran on the main database and held connections open. `payments-api` reached 40 of 40 connections and requests waited in line.

## Fix

The engineer on call stopped the report query at 02:49. Response time was normal at 02:53.

## What did not help

A restart at 02:20 helped for six minutes only, because the report was still running.

## Follow-up

The report now runs on the replica.
