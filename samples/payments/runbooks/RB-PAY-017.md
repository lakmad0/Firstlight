---
code: RB-PAY-017
team: payments
service: payments-api
title: Change the key for the card provider
date: 2026-10-16
---

## When

Every six months, or at once if the key may have been seen by a stranger. A wrong key gives the error `PROV-401`.

## Steps

1. Create the new key on the provider's page. The old key keeps working for 24 hours.
2. Save the new key in the secret store of **both** regions, north and west.
3. Restart `payments-api` one instance at a time in each region.
4. Make one test payment in each region.
5. Delete the old key only after both test payments succeed.

## If payments fail

Save the old key again and restart. If the old key is already deleted, create another new one.
