---
code: INC-STO-025
team: storefront
service: image-service
title: Images of old products disappeared
date: 2026-06-05
---

## What happened

At 09:20 the alert `IMAGE-404-HIGH` fired. About 30,000 products had no image. New products were not affected.

## Cause

A cleaning job deleted images that had not been changed for two years. It should have deleted images that had not been used for two years.

## Fix

The images were restored from the copy of the day before with `restore-images`, from 09:50 to 11:35.

## Follow-up

The cleaning job now moves files to a waiting folder for 30 days before it deletes them. RB-STO-008 was written.
