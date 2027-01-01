
#!/usr/bin/env bash

set -o pipefail

ROOT="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

echo "Cleaning previous build output..."
if ! pwsh -NoProfile -File "$ROOT/clean.ps1"; then
    echo
    echo "Cleanup failed."
    exit 1
fi

if ! command -v cosmos >/dev/null 2>&1; then
    echo
    echo "Cosmos CLI was not found. Install Cosmos and try again."
    exit 1
fi

if [[ ! -d "$ROOT/../Aura.UI" ]]; then
    echo
    echo "Aura.UI source directory not found. Cloning the Aura.UI repository..."

    if ! git clone https://github.com/Tin-Systems-Platform/Aura.UI "$ROOT/../Aura.UI" --branch tinos3-related-patches --single-branch --depth 1; then
        echo
        echo "Failed to clone Aura.UI repository."
        exit 1
    fi
fi


echo
echo "Compiling Tinos3 main kernel..."

(
    cd "$ROOT/Tinos3" || exit 1
    cosmos build
)
BUILD_EXIT=$?

if [[ $BUILD_EXIT -ne 0 ]]; then
    echo
    echo "Build failed."
    exit "$BUILD_EXIT"
fi

echo
echo "Build completed successfully."
