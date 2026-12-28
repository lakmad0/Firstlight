---
code: INC-STO-004
team: storefront
service: web-shop
title: Errors on every page for nine minutes
date: 2026-06-30
---

## What happened

At 16:44 the alert `SHOP-ERRORS-HIGH` fired. Every page failed. The engineer checked the certificate first, and it was valid.

## Cause

A settings change at 16:43 contained a typing mistake in the address of `catalog-api`. The shop could not start without it.

## Fix

The settings change was rolled back at 16:53.

## Follow-up

The pipeline now checks that every address in the settings answers.
