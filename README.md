# rgb-lib-c-sharp

C# bindings for [rgb-lib](https://github.com/RGB-Tools/rgb-lib), generated with [UniFFI](https://mozilla.github.io/uniffi-rs/) from the `rgb-lib` submodule (pinned at release `0.3.0-beta.8`).

The bindings are generated from the same UniFFI definitions used by the Kotlin, Python and Swift bindings. There is no hand-written FFI layer: the Rust `rgb-lib` source comes from the `rgb-lib` git submodule and the C# API is produced by `uniffi-bindgen-cs`.

## Installation

```bash
dotnet add package RgbLib --version 0.3.1-beta.8
```

Package versions use `0.3.1-beta.N` so they sort above the previously published `0.3.0-beta.*` packages; the native `rgb-lib` version is pinned by the `rgb-lib` submodule.

## Supported Platforms

- Linux x64 (`linux-x64`)
- macOS ARM64 (`osx-arm64`)
- Windows x64 (`win-x64`)

## Usage

```csharp
using RgbLib;

var keys = RgbLibMethods.GenerateKeys(BitcoinNetwork.Regtest, WitnessVersion.Taproot);

var walletData = new WalletData(
    DataDir: "/tmp/rgb-wallet",
    BitcoinNetwork: BitcoinNetwork.Regtest,
    DatabaseType: DatabaseType.Sqlite,
    MaxAllocationsPerUtxo: 25,
    SupportedSchemas: new[] { AssetSchema.Nia, AssetSchema.Uda, AssetSchema.Cfa, AssetSchema.Ifa, AssetSchema.Bfa },
    AllowRecklessSchemas: false,
    AddressReuseVanilla: false,
    AddressReuseColoredAuto: false);

var keysData = new SinglesigKeys(
    AccountXpubVanilla: keys.AccountXpubVanilla,
    AccountXpubColored: keys.AccountXpubColored,
    VanillaKeychain: null,
    MasterFingerprint: keys.MasterFingerprint,
    Mnemonic: keys.Mnemonic,
    WitnessVersion: keys.WitnessVersion);

using var wallet = new Wallet(walletData, keysData);
Console.WriteLine(wallet.GetAddress());

var assets = wallet.ListAssets(Array.Empty<AssetSchema>());
```

Errors are typed exceptions derived from `RgbLibException` (for example `RgbLibException.AssetNotFound`, `RgbLibException.InvalidMnemonic`).

## Breaking change from previous versions

Earlier versions of this package exposed a hand-written wrapper (`RgbLibWallet`, `NativeMethods`) that took and returned JSON strings over the `c-ffi` ABI. That wrapper has been replaced by the generated, typed API in the `RgbLib` namespace. See the samples above and the generated `src/RgbLib/generated/rgb_lib.cs` for the full surface.

## Building from Source

```bash
git clone --recurse-submodules https://github.com/UTEXO-Protocol/rgb-lib-c-sharp.git
cd rgb-lib-c-sharp
make build-lib
make generate
make build
make smoke-offline
```

See [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md) for prerequisites, generator pinning and regtest smoke tests.

## Links

- [rgb-lib](https://github.com/RGB-Tools/rgb-lib) - Main Rust library
- [rgb-lib-go](https://github.com/UTEXO-Protocol/rgb-lib-go) - Go bindings
- [rgb-lib-nodejs](https://github.com/UTEXO-Protocol/rgb-lib-nodejs) - Node.js bindings
- [uniffi-bindgen-cs](https://github.com/NordSecurity/uniffi-bindgen-cs) - C# bindings generator
