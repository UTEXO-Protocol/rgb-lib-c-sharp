#!/usr/bin/env bash
set -euo pipefail

source_dir="${1:?usage: install-csharp-bindgen.sh SOURCE_UNIFFI_DIR [INSTALL_ROOT]}"
install_root="${2:-${RUNNER_TEMP:-${TMPDIR:-/tmp}}/rgb-csharp-bindgen}"
generator_repo=https://github.com/NordSecurity/uniffi-bindgen-cs.git
# uniffi-bindgen-cs 0.13.0+v0.33.0: uniffi-rs 0.33 upgrade PR, not released yet.
upgrade_pr_rev=87f91dd4dd1a62768233e34a099bd40a35c39aca

# Select from the resolved library dependency, not from the workflow input or
# a moving upstream branch. An unknown version must fail before generation.
uniffi_version=$(python3 - "$source_dir/Cargo.lock" <<'PY'
import sys, tomllib
with open(sys.argv[1], 'rb') as f:
    lock = tomllib.load(f)
versions = {p['version'] for p in lock['package'] if p['name'] == 'uniffi'}
if len(versions) != 1:
    raise SystemExit(f'Expected one resolved UniFFI version, found {sorted(versions)}')
print(versions.pop())
PY
)

echo "Library UniFFI: $uniffi_version; C# generator: $generator_repo"
case "$uniffi_version" in
  0.33.0)
    generator_dir=$(mktemp -d)
    trap 'rm -rf "$generator_dir"' EXIT
    git -C "$generator_dir" init --quiet
    git -C "$generator_dir" remote add origin "$generator_repo"
    git -C "$generator_dir" fetch --depth 1 origin "$upgrade_pr_rev"
    git -C "$generator_dir" checkout --quiet --detach FETCH_HEAD
    resolved="$(git -C "$generator_dir" rev-parse HEAD)"
    if [ "$resolved" != "$upgrade_pr_rev" ]; then
      echo "Expected generator commit $upgrade_pr_rev, got $resolved" >&2
      exit 1
    fi
    cargo install --path "$generator_dir/bindgen" --locked --root "$install_root" --force
    ;;
  *)
    echo "Unsupported UniFFI version: $uniffi_version. Add and test a matching generator first." >&2
    exit 1
    ;;
esac

"$install_root/bin/uniffi-bindgen-cs" --version
if [ -n "${GITHUB_PATH:-}" ]; then
  echo "$install_root/bin" >> "$GITHUB_PATH"
fi
