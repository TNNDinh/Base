#!/usr/bin/env bash
set -e

git fetch --prune --prune-tags
git gc --prune=now