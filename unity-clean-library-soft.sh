#!/usr/bin/env bash
set -e

if [ ! -d "Assets" ] || [ ! -d "ProjectSettings" ]; then
  echo "Không giống root của Unity project."
  exit 1
fi

rm -rf Library/ShaderCache
rm -rf Library/BurstCache
rm -rf Library/il2cpp_cache
rm -rf Library/BuildPlayerData
rm -rf Library/PlayerDataCache
rm -rf Library/Bee

echo "Đã dọn cache trong Library."