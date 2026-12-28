---
code: RB-STO-003
team: storefront
service: search-service
title: Search results are old or missing
date: 2026-03-30
---

## Symptoms

- New products do not appear in search after 30 minutes.
- Alert `SEARCH-INDEX-OLD`.

## Checks

1. Check when the job `update-search-index` last finished.
2. Check free disk space on the search servers. The index becomes read-only when less than 5% is free.

## Steps

- The job failed: start it again. It continues from where it stopped.
- Disk almost full: delete indexes older than seven days with the job `remove-old-indexes`, then start the update again.
