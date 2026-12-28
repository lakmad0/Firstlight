---
code: INC-STO-008
team: storefront
service: web-shop
title: Pages without colors and layout
date: 2026-09-17
---

## What happened

At 10:30 customers sent pictures of pages that showed only text. No alert fired, because every page answered without an error.

## Cause

The file with colors and layout got a new name in release 7.6. The delivery network still kept old pages, which asked for the old file name. That file no longer existed.

## Fix

The old pages were removed from the delivery network at 11:05, and the shop looked normal at 11:08.

## Follow-up

Old files are now kept for seven days after a release. No runbook describes how to remove pages from the delivery network.
