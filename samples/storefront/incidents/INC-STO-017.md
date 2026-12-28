---
code: INC-STO-017
team: storefront
service: search-service
title: Search ignored words with accents
date: 2026-08-25
---

## What happened

At 11:00 a colleague noticed that "café" found nothing, while "cafe" found 40 products. Before the weekend both had worked. No alert had fired.

## Cause

The search server had been upgraded on Saturday. The new version does not treat "é" and "e" as the same letter unless a setting is on.

## Fix

The setting was switched on, and the index was built again beside the old one. Both words worked at 15:20.

## Follow-up

Twenty typical searches are now tested after each upgrade. There is no runbook for bad search results.
