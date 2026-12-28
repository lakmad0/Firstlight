---
code: RB-STO-008
team: storefront
service: image-service
title: Product images are missing or slow
date: 2026-06-09
---

## Symptoms

- Alert `IMAGE-404-HIGH`, or grey boxes instead of images.

## Checks

1. Open one missing image directly. The answer `404` means that the file is not there. The answer `503` means that the service is too busy.
2. Check whether the job `import-images` ran last night.

## Steps

- `404` for new products: start `import-images` again.
- `404` for old products: files were moved or deleted. Restore them from yesterday's copy with `restore-images`.
- `503`: switch on `shop.small-images-only`, and scale `image-service` to 8 instances.

## Note

Images stay in the browser's memory for one day. Test in a private window.
