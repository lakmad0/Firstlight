---
code: INC-STO-005
team: storefront
service: web-shop
title: Shop slow on Black Friday 2025
date: 2025-11-28
---

## What happened

At 19:45 pages needed 11 seconds. Four times more visitors than usual were in the shop. Nothing was broken.

## Cause

New instances of `web-shop` need three minutes to start. The visitors came within one minute, when a discount was announced on television.

## Fix

At 20:20 `web-shop` was scaled to 20 instances. At 20:25 the payments team asked us to let customers in more slowly, and the waiting room was switched on. Pages were fast again at 20:40.

## Follow-up

The number of instances is raised one day before a sale. RB-STO-009 was written.
