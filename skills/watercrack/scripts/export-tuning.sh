#!/usr/bin/env bash
# Exports the tuning data in a Unity project's ScriptableObjects to JSON in Unity batch mode, for the WaterCrack skill.
# Usage: ./export-tuning.sh PROJECT "TypeA,TypeB" [OUT_FOLDER]
#        ./export-tuning.sh PROJECT --all [OUT_FOLDER]
# Set UNITY to the editor binary to override the Unity Hub default location.
# Close the project in the Unity Editor first: batch mode cannot open a project that is already open.
set -euo pipefail

project="$1"
types="$2"
out="${3:-}"

if [ -z "${UNITY:-}" ]; then
  version="$(sed -n 's/^m_EditorVersion:[[:space:]]*//p' "$project/ProjectSettings/ProjectVersion.txt" | tr -d '\r')"
  if [ "$(uname)" = "Darwin" ]; then
    UNITY="/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"
  else
    UNITY="$HOME/Unity/Hub/Editor/$version/Editor/Unity"
  fi
fi

[ -x "$UNITY" ] || { echo "Unity not found at $UNITY. Set UNITY to the editor binary." >&2; exit 1; }

args=(-batchmode -nographics -projectPath "$project"
  -executeMethod LudoGrade.WaterCrack.Editor.TuningExporter.RunFromCommandLine -logFile -)
if [ "$types" = "--all" ]; then args+=(-watercrackAll); else args+=(-watercrackTypes "$types"); fi
[ -n "$out" ] && args+=(-watercrackOut "$out")

"$UNITY" "${args[@]}" | grep "\[WaterCrack\]"
