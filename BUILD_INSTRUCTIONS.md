# RGB C# Bindings — Build Instructions

This repository builds native libraries from the public [RGB-Tools/rgb-lib](https://github.com/RGB-Tools/rgb-lib) submodule, pinned at release `0.3.0-beta.8` (`5006b03`).

## Prerequisites

- Rust 1.94+ (required by rgb-lib's `uniffi 0.33`), Cargo, C compiler
- .NET 8 SDK
- Python 3.11+, Git, GNU Make

## Local build and smoke test

```bash
git clone --recurse-submodules https://github.com/UTEXO-Protocol/rgb-lib-c-sharp.git
cd rgb-lib-c-sharp

make build-lib       # cargo build --release --locked in rgb-lib/bindings/uniffi, copies lib to lib/
make generate        # installs matching uniffi-bindgen-cs, generates src/RgbLib/generated/rgb_lib.cs
make build           # compiles RgbLib and the smoke app
make smoke-offline   # keys, wallet, address, restore, typed errors; no services
```

Generated bindings are not committed: `make build` runs `make generate` first and writes `src/RgbLib/generated/rgb_lib.cs`, which is git-ignored.

### Generator version pin

`scripts/install-csharp-bindgen.sh` reads the resolved `uniffi` version from `rgb-lib/bindings/uniffi/Cargo.lock` and fails on unknown versions. For `0.33.0` it installs `uniffi-bindgen-cs` `0.13.0+v0.33.0` from the upstream uniffi-rs 0.33 upgrade PR ([NordSecurity/uniffi-bindgen-cs#198](https://github.com/NordSecurity/uniffi-bindgen-cs/pull/198)), pinned to commit `87f91dd4`. Replace the pin with a release tag once that PR is merged.

### Regtest smoke test

```bash
make regtest-start    # starts bitcoind, electrs, rgb-proxy via rgb-lib/tests/regtest.sh
make smoke-regtest    # issue asset, blind receive, send, refresh, verify balances
make regtest-stop
```

The smoke app creates its own `miner` wallet and mines the initial blocks over bitcoind JSON-RPC. Configure services with:

- `BITCOIND_RPC_URL` (default `http://127.0.0.1:18443`)
- `BITCOIND_RPC_COOKIE` (`__cookie__:<password>`) or `BITCOIND_RPC_USER` / `BITCOIND_RPC_PASSWORD`
- `ELECTRUM_URL` (default `tcp://127.0.0.1:50001`)
- `PROXY_URL` (default `rpc://127.0.0.1:3000/json-rpc`)

The cookie can be read with:

```bash
docker compose -f rgb-lib/tests/compose.yaml exec -T bitcoind cat /srv/app/.bitcoin/regtest/.cookie
```

## Update the submodule

```bash
make update-submodule
git -C rgb-lib checkout 0.3.0-beta.8   # or the desired release tag
make build-lib generate build
```

`make generate` regenerates the bindings locally; commit only the submodule pointer.
