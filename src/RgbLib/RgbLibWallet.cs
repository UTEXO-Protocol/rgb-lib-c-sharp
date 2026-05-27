using System;
using System.Text.Json;

namespace RgbLib
{
    /// <summary>
    /// High-level wrapper for rgb-lib wallet operations.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Tracks the native ABI of <c>rgb-lib v0.3.0-beta.21</c>. The C# public surface is
    /// kept binary-compatible with previous beta.18 releases: callers that pass an
    /// Electrum URL into <see cref="GoOnline"/>, or a <c>skipSync</c> flag into
    /// <see cref="SendEnd"/>, continue to compile and run.
    /// </para>
    /// <para>
    /// Two facts about the v0.3.0-beta.21 ABI that affect this wrapper:
    /// </para>
    /// <list type="bullet">
    ///   <item>
    ///     <description>
    ///       <c>Online</c> is no longer an opaque native struct. <c>rgblib_go_online</c>
    ///       now takes a JSON-serialized <c>OnlineOptions</c> and returns a JSON-serialized
    ///       <c>Online { id }</c>. Every operation that previously took an
    ///       <c>*const COpaqueStruct online</c> now takes that JSON as <c>*const c_char</c>.
    ///       This wrapper stores the JSON in <see cref="_onlineJson"/> and threads it
    ///       through the rest of the calls.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///       <c>generate_keys</c> / <c>restore_keys</c> grew a required <c>witness_version</c>
    ///       parameter. The wrapper defaults it to <c>"Taproot"</c>, matching rgb-lib's own
    ///       default, and exposes an overload for callers that need <c>"SegWitV0"</c>.
    ///     </description>
    ///   </item>
    /// </list>
    /// </remarks>
    public class RgbLibWallet : IDisposable
    {
        private COpaqueStruct _wallet;
        // The serialized Online { id } returned by go_online. Empty/null when offline.
        private string? _onlineJson;
        private bool _disposed;

        /// <summary>
        /// Creates a new RGB wallet.
        /// </summary>
        /// <param name="walletData">JSON wallet configuration (matches the rust <c>WalletData</c>).</param>
        /// <param name="keys">JSON keys data (matches the rust <c>SinglesigKeys</c>).</param>
        public RgbLibWallet(string walletData, string keys)
        {
            var r = NativeMethods.rgblib_new_wallet(walletData, keys);
            if (!r.IsSuccess)
            {
                throw new RgbLibException("Failed to create wallet");
            }

            _wallet = r.inner;
        }

        /// <summary>
        /// Generate new keys for the specified Bitcoin network, using the default witness
        /// version (<c>Taproot</c>).
        /// </summary>
        public static string GenerateKeys(string bitcoinNetwork)
            => GenerateKeys(bitcoinNetwork, "Taproot");

        /// <summary>
        /// Generate new keys for the specified Bitcoin network and explicit witness version.
        /// </summary>
        /// <param name="bitcoinNetwork">One of <c>Mainnet</c>, <c>Testnet</c>, <c>Testnet4</c>, <c>Signet</c>, <c>Regtest</c>, <c>SignetCustom</c>.</param>
        /// <param name="witnessVersion">Either <c>Taproot</c> (BIP86) or <c>SegWitV0</c> (BIP84).</param>
        public static string GenerateKeys(string bitcoinNetwork, string witnessVersion)
        {
            var r = NativeMethods.rgblib_generate_keys(bitcoinNetwork, witnessVersion);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to generate keys");
            }
            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Restore keys from mnemonic, using the default witness version (<c>Taproot</c>).
        /// </summary>
        public static string RestoreKeys(string bitcoinNetwork, string mnemonic)
            => RestoreKeys(bitcoinNetwork, mnemonic, "Taproot");

        /// <summary>
        /// Restore keys from mnemonic with explicit witness version.
        /// </summary>
        public static string RestoreKeys(string bitcoinNetwork, string mnemonic, string witnessVersion)
        {
            var r = NativeMethods.rgblib_restore_keys(bitcoinNetwork, mnemonic, witnessVersion);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to restore keys");
            }
            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Go online with the given Electrum/Esplora indexer URL.
        /// </summary>
        /// <remarks>
        /// Internally this builds an <c>OnlineOptions</c> JSON with
        /// <c>{ indexer_url, skip_consistency_check, vanilla_sync_lookback: 100 }</c>
        /// and calls <c>rgblib_go_online</c>. The returned <c>Online</c> JSON is
        /// stored on this instance and reused by every subsequent operation.
        /// </remarks>
        /// <param name="electrumUrl">URL of the indexer (Electrum/Esplora endpoint).</param>
        /// <param name="skipConsistencyCheck">Skip the BDK / rgb-lib consistency check.</param>
        public void GoOnline(string electrumUrl, bool skipConsistencyCheck = false)
        {
            EnsureNotDisposed();

            // OnlineOptions JSON shape comes from
            //   rgb-lib v0.3.0-beta.21: src/wallet/objects.rs (struct OnlineOptions)
            // All three fields are mandatory (no #[serde(default)]).
            var optionsJson = JsonSerializer.Serialize(new
            {
                indexer_url = electrumUrl,
                skip_consistency_check = skipConsistencyCheck,
                vanilla_sync_lookback = 100u,
            });

            var r = NativeMethods.rgblib_go_online(ref _wallet, optionsJson);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to go online");
            }

            _onlineJson = r.GetResult();
            if (string.IsNullOrEmpty(_onlineJson))
            {
                throw new RgbLibException("Empty Online JSON returned from go_online");
            }
        }

        /// <summary>
        /// Get a new address.
        /// </summary>
        public string GetAddress()
        {
            EnsureNotDisposed();

            var r = NativeMethods.rgblib_get_address(ref _wallet);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to get address");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Get BTC balance.
        /// </summary>
        public string GetBtcBalance(bool skipSync = false)
        {
            EnsureNotDisposed();
            EnsureOnline();

            var r = NativeMethods.rgblib_get_btc_balance(ref _wallet, _onlineJson!, skipSync);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to get BTC balance");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Get asset balance.
        /// </summary>
        public string GetAssetBalance(string assetId)
        {
            EnsureNotDisposed();

            var r = NativeMethods.rgblib_get_asset_balance(ref _wallet, assetId);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to get asset balance");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Create UTXOs (blocking variant — internally signs and broadcasts).
        /// </summary>
        /// <remarks>
        /// Rust ABI takes <c>num_opt</c>, <c>size_opt</c>, <c>fee_rate</c> as strings
        /// (<c>*const c_char</c>); pass <c>""</c> to use defaults.
        /// </remarks>
        public string CreateUtxos(
            bool upTo = false,
            string numOpt = "",
            string sizeOpt = "",
            string feeRate = "",
            bool skipSync = false)
        {
            EnsureNotDisposed();
            EnsureOnline();

            var r = NativeMethods.rgblib_create_utxos(
                ref _wallet, _onlineJson!, upTo, numOpt, sizeOpt, feeRate, skipSync);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to create UTXOs");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// List assets.
        /// </summary>
        public string ListAssets(string filterAssetSchemas = "[]")
        {
            EnsureNotDisposed();

            var r = NativeMethods.rgblib_list_assets(ref _wallet, filterAssetSchemas);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to list assets");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Issue NIA (Non-Inflatable Asset).
        /// </summary>
        public string IssueAssetNia(string ticker, string name, string precision, string amounts)
        {
            EnsureNotDisposed();

            var r = NativeMethods.rgblib_issue_asset_nia(ref _wallet, ticker, name, precision, amounts);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to issue NIA asset");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Begin send operation.
        /// </summary>
        public string SendBegin(
            string recipientMap,
            bool donation = false,
            string feeRate = "",
            string minConfirmations = "",
            string expirationTimestampOpt = "",
            bool dryRun = false)
        {
            EnsureNotDisposed();
            EnsureOnline();

            var r = NativeMethods.rgblib_send_begin(
                ref _wallet, _onlineJson!, recipientMap, donation,
                feeRate, minConfirmations, expirationTimestampOpt, dryRun);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to begin send");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// End send operation.
        /// </summary>
        /// <remarks>
        /// The <paramref name="skipSync"/> parameter is kept for source compatibility
        /// with earlier wrappers (v0.3.0-beta.18 and prior), but the v0.3.0-beta.21
        /// native ABI no longer accepts it. The value is silently ignored.
        /// </remarks>
        public string SendEnd(string signedPsbt, bool skipSync = false)
        {
            _ = skipSync; // intentionally unused — removed from native ABI in v0.3.0-beta.21
            EnsureNotDisposed();
            EnsureOnline();

            var r = NativeMethods.rgblib_send_end(ref _wallet, _onlineJson!, signedPsbt);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to end send");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// List transfers for an asset.
        /// </summary>
        public string ListTransfers(string assetIdOpt = "")
        {
            EnsureNotDisposed();

            var r = NativeMethods.rgblib_list_transfers(ref _wallet, assetIdOpt);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to list transfers");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Refresh wallet state.
        /// </summary>
        public string Refresh(string assetIdOpt = "", string filter = "", bool skipSync = false)
        {
            EnsureNotDisposed();
            EnsureOnline();

            var r = NativeMethods.rgblib_refresh(ref _wallet, _onlineJson!, assetIdOpt, filter, skipSync);
            if (!r.IsSuccess)
            {
                throw new RgbLibException(r.GetError() ?? "Failed to refresh");
            }

            return r.GetResult() ?? throw new RgbLibException("Empty result");
        }

        /// <summary>
        /// Backup wallet.
        /// </summary>
        /// <remarks>
        /// Rust ABI returns <c>CResult</c> (no string payload). Returns <c>"OK"</c> on success.
        /// </remarks>
        public string Backup(string backupPath, string password)
        {
            EnsureNotDisposed();

            var r = NativeMethods.rgblib_backup(ref _wallet, backupPath, password);
            if (!r.IsSuccess)
            {
                throw new RgbLibException("Failed to backup");
            }

            return "OK";
        }

        private void EnsureNotDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(RgbLibWallet));
        }

        private void EnsureOnline()
        {
            if (string.IsNullOrEmpty(_onlineJson))
                throw new InvalidOperationException("Wallet is not online. Call GoOnline() first.");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            // No native free for `_onlineJson` — it is a managed string in v0.3.0-beta.21.
            _onlineJson = null;

            if (_wallet.ptr != IntPtr.Zero)
            {
                NativeMethods.free_wallet(_wallet);
                _wallet = default;
            }

            _disposed = true;
        }

        ~RgbLibWallet()
        {
            Dispose(false);
        }
    }

    /// <summary>
    /// Exception thrown by rgb-lib operations.
    /// </summary>
    public class RgbLibException : Exception
    {
        public RgbLibException(string message) : base(message) { }
    }
}
