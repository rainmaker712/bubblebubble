#!/bin/bash
# Build a separate macOS player without importing unrelated arcade or RPG assets.
set -euo pipefail
cd "$(dirname "$0")/.."
root=$PWD
stage=$(mktemp -d "${TMPDIR:-/tmp}/RainbowBuild.XXXXXX")
echo "$stage"
target="$stage/Assets/BubbleBubble"
mkdir -p "$target"/{Runtime,Scenes,Editor,Resources/Art}
cp -R Packages ProjectSettings "$stage/"
sed -i '' -e 's/defaultScreenWidth: .*/defaultScreenWidth: 1280/' -e 's/defaultScreenHeight: .*/defaultScreenHeight: 720/' "$stage/ProjectSettings/ProjectSettings.asset"
cd Assets/BubbleBubble
cp Runtime/{Snow*,BirthdayQuest*,Rainbow*,BubbleBubble.Runtime.asmdef*} "$target/Runtime/"
cp Editor/{BirthdaySetup*,BubbleBubble.Editor.asmdef*} "$target/Editor/"
cp Scenes/Birthday.unity* "$target/Scenes/"
cp -R Resources/{Snow,Fonts} "$target/Resources/"
cp Resources/Art/{nakkong,muning,strawberry,ghost_enemy-v0}.png* "$target/Resources/Art/"
cd "$root"
if [[ -n "${RAINBOW_CHECK:-}" ]]; then cp "$RAINBOW_CHECK" "$target/Runtime/PreviewCheck.cs"; fi
editor="/Applications/Unity/Hub/Editor/$(awk '/m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)/Unity.app/Contents/MacOS/Unity"
mkdir -p TestResults Builds/macOS
"$editor" -batchmode -nographics -projectPath "$stage" -logFile "$root/TestResults/rainbow-build.log" -executeMethod BubbleBubble.Editor.BirthdaySetup.Build -quit
app="$stage/Builds/macOS/BirthdayRPG.app"
cp "$target/Resources/Fonts/OFL.txt" "$app/Contents/Resources/OFL.txt"
mkdir "$stage/Rainbow.iconset"
swift -module-cache-path "$root/Library/RainbowSwift" scripts/rainbow_icon.swift "$stage/Rainbow.iconset"
iconutil -c icns "$stage/Rainbow.iconset" -o "$app/Contents/Resources/PlayerIcon.icns"
/usr/libexec/PlistBuddy -c 'Set :CFBundleName RainbowRPG' "$app/Contents/Info.plist"
codesign --force --deep --sign - "$app"
codesign --verify --deep --strict "$app"
out="$root/Builds/macOS/${RAINBOW_NAME:-RainbowRPG}.app"
if [[ -e "$out" ]]; then mv "$out" "$stage/Previous.app"; fi
mv "$app" "$out"
echo "$out"
