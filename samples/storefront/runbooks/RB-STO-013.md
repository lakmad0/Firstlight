---
code: RB-STO-013
team: storefront
service: search-service
title: Search results are old or missing (old version)
date: 2024-11-19
---

## Status

Replaced by RB-STO-003. Kept for history.

## Steps

1. Delete the complete search index.
2. Start the job `build-search-index` and wait about three hours.

## Why it was replaced

Search found nothing at all during those three hours. The job `update-search-index` now continues from where it stopped, so the index never has to be deleted.
