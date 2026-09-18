#!/usr/bin/env bash
# Ashvale — Godot launcher.
#
# Two environment traps this exists to avoid:
#
# 1. .NET is installed per-user at ~/.dotnet with -NoPath, so it is NOT on the
#    system PATH. Godot Mono shells out to `dotnet --list-sdks` during startup;
#    when that fails it aborts BEFORE running any scene, and the only symptom is
#    that nothing happens. DOTNET_ROOT + PATH below is the fix.
#
# 2. The WinGet shim `godot.exe` is the GUI binary: it detaches from the console
#    and prints nothing, which hides the error above completely. Always use the
#    *_console.exe binary for scripted runs.
#
# Usage:
#   tools/godot.sh                 # run the game
#   tools/godot.sh --headless      # headless smoke test
#   tools/godot.sh --editor        # open the editor
#   tools/godot.sh --import        # reimport assets only
#   tools/godot.sh --preview-touch # render the touch-control layout to a PNG
#   tools/godot.sh --export [name] # release-export into dist/ (default: all presets)
#   tools/godot.sh --shot-menu X   # render a menu screen to a PNG for review
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

# Godot is a native Windows binary: it cannot parse Git Bash paths like
# /c/Users/... and silently produces no output when handed one. Everything
# passed to --path must be converted to a Windows path first.
GAME="$(cygpath -w "$ROOT/game" 2>/dev/null || echo "$ROOT/game")"

DOTNET_DIR="$HOME/.dotnet"
if [ ! -x "$DOTNET_DIR/dotnet.exe" ] && [ ! -x "$DOTNET_DIR/dotnet" ]; then
  echo "error: .NET SDK not found at $DOTNET_DIR" >&2
  echo "  install with: winget install Microsoft.DotNet.SDK.8" >&2
  echo "  or:           https://dot.net/v1/dotnet-install.ps1 -Channel 8.0" >&2
  exit 1
fi

export DOTNET_ROOT
DOTNET_ROOT="$(cygpath -w "$DOTNET_DIR" 2>/dev/null || echo "$DOTNET_DIR")"
export PATH="$DOTNET_DIR:$PATH"

GODOT="${GODOT_BIN:-}"
if [ -z "$GODOT" ]; then
  # Prefer the console binary; the plain .exe swallows stdout (trap 2 above).
  # Search from $HOME, not $LOCALAPPDATA: the latter is a Windows-style path
  # ("C:\Users\...") that Git Bash's find cannot traverse, and passing it makes
  # find hang rather than fail. -maxdepth keeps this bounded.
  WINGET_PKGS="$HOME/AppData/Local/Microsoft/WinGet/Packages"
  if [ -d "$WINGET_PKGS" ]; then
    GODOT="$(find "$WINGET_PKGS" -maxdepth 3 -iname 'Godot_v*_console.exe' 2>/dev/null | head -1 || true)"
  fi
fi
if [ -z "$GODOT" ] || [ ! -x "$GODOT" ]; then
  echo "error: Godot console binary not found." >&2
  echo "  install with: winget install GodotEngine.GodotEngine.Mono" >&2
  echo "  or set GODOT_BIN to the *_console.exe path" >&2
  exit 1
fi

MODE="${1:-run}"
shift || true

case "$MODE" in
  --editor|editor) exec "$GODOT" --path "$GAME" --editor "$@" ;;
  --import|import) exec "$GODOT" --headless --path "$GAME" --import "$@" ;;
  --preview-touch|preview-touch)
    # Needs a real window: --headless cannot render a viewport to capture.
    "$GODOT" --path "$GAME" --resolution 1152x648 res://scenes/TouchPreview.tscn "$@" 2>&1 \
      | grep -v "RID allocations\|PagedAllocator\|Thread object\|wait_to_finish\|at: ~"
    exit "${PIPESTATUS[0]}"
    ;;
  --export|export)
    # Godot 4.7 Mono does not always return after an export completes: the
    # pack is written and "[ DONE ] savepack" printed, then the process sits
    # there. So each export is bounded and judged by whether the artifact
    # appeared, not by the exit code.
    PRESETS=("$@")
    [ ${#PRESETS[@]} -eq 0 ] && PRESETS=("Windows Desktop" "Linux")
    FAILED=0
    for PRESET in "${PRESETS[@]}"; do
      case "$PRESET" in
        "Windows Desktop") OUT="$ROOT/dist/windows/Ashvale.exe" ;;
        Linux)             OUT="$ROOT/dist/linux/Ashvale.x86_64" ;;
        Android)           OUT="$ROOT/dist/android/Ashvale.apk" ;;
        *) echo "error: unknown preset '$PRESET'" >&2; exit 1 ;;
      esac
      # Godot will not create the output directory, and dist/ is gitignored:
      # on a fresh clone every export dies on "the given export path doesn't
      # exist" long before it reaches the template.
      mkdir -p "$(dirname "$OUT")"
      rm -f "$OUT"
      echo "=== exporting $PRESET ==="
      timeout 600 "$GODOT" --headless --path "$GAME" \
        --export-release "$PRESET" 2>&1 | grep -iv 'storing file' | tail -6 || true
      if [ -s "$OUT" ]; then
        echo "ok: $(basename "$OUT") $(du -h "$OUT" | cut -f1)"
      else
        echo "FAILED: $PRESET produced no artifact" >&2
        FAILED=1
      fi
    done
    exit "$FAILED"
    ;;
  --shot-menu|shot-menu)
    # Renders one menu screen over a representative save, so the panels can be
    # reviewed as images. Needs a real window: --headless cannot render a
    # viewport to capture.
    WHICH="${1:-menu}"
    shift || true
    "$DOTNET_DIR/dotnet" build "$(cygpath -w "$ROOT/game/Ashvale.csproj")" \
      -v quiet --nologo > /tmp/ashvale-build.log 2>&1 || {
        echo "error: C# build failed" >&2; tail -20 /tmp/ashvale-build.log >&2; exit 1; }
    # Trailing args go straight through, which is how the battle backdrop is
    # reviewed at an hour other than the one the sample save happens to sit at:
    #   tools/godot.sh --shot-menu battle --time=21 --weather=rain
    "$GODOT" --path "$GAME" --resolution 1152x648 res://scenes/Shot.tscn \
      -- "--menu=$WHICH" "--out=menu_$WHICH.png" "$@" 2>&1 \
      | grep -v "RID allocations\|PagedAllocator\|Thread object\|wait_to_finish\|at: ~"
    echo "wrote: $(cygpath -u "$APPDATA")/Godot/app_userdata/Ashvale/menu_$WHICH.png"
    exit 0
    ;;
  --headless|headless)
    # Godot runs the existing assembly and does NOT rebuild it, so without this
    # a source change is silently tested against the previous build — checks
    # "pass" that were never actually run. CI builds explicitly for this reason.
    if ! "$DOTNET_DIR/dotnet" build "$(cygpath -w "$ROOT/game/Ashvale.csproj")" \
         -v quiet --nologo > /tmp/ashvale-build.log 2>&1; then
      echo "error: C# build failed — not running the harness against a stale assembly" >&2
      tail -20 /tmp/ashvale-build.log >&2
      exit 1
    fi
    # Runs Boot.tscn explicitly: the project's main scene is now the game
    # itself, and Boot is the validation harness (data, formulas, map
    # reachability, battle sim).
    # Filter Godot's benign shutdown noise so real errors stand out.
    "$GODOT" --headless --path "$GAME" res://scenes/Boot.tscn "$@" 2>&1 \
      | grep -v "RID allocations\|PagedAllocator\|Thread object\|wait_to_finish\|at: ~"
    exit "${PIPESTATUS[0]}"
    ;;
  run|*) exec "$GODOT" --path "$GAME" "$MODE" "$@" ;;
esac
