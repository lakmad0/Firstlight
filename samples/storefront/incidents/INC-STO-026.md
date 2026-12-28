---
code: INC-STO-026
team: storefront
service: image-service
title: Images slow after a new design
date: 2026-11-12
---

## What happened

At 08:30 images needed up to 8 seconds, and some answered with `503`. No image was missing.

## Cause

The new design used a larger image size. That size did not exist yet, so `image-service` created each image at the first visit and reached 100% CPU.

## Fix

`shop.small-images-only` was switched on at 08:52. During the day a job created all images in the new size, and the setting was switched off at 17:00.

## Lesson

Create new image sizes before the design is released.
