---
code: INC-STO-001
team: storefront
service: catalog-api
title: Product pages slow after the cache was emptied
date: 2026-05-05
---

## What happened

At 11:20 the alert `CATALOG-LATENCY-HIGH` fired. Product pages took 12 seconds.

## Cause

Someone emptied the cache to remove one wrong price. The hit rate fell from 94% to 0%, and the database received ten times more queries than usual.

## Fix

The job `warm-catalog-cache` ran from 11:35 to 11:46, and the pages were fast again.

## Follow-up

A single product can now be removed from the cache with the job `refresh-product`.
