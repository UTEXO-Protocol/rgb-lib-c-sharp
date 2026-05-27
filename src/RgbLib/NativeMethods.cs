// Auto-generated C# bindings for rgb-lib
// P/Invoke declarations for the native rgb-lib C-FFI library (ABI-matched)
//
// Native ABI tracked: rgb-lib v0.3.0-beta.21
//   (https://github.com/UTEXO-Protocol/rgb-lib/blob/v0.3.0-beta.21/bindings/c-ffi/src/lib.rs)
//
// Conventions in this file:
//   * Every string parameter (incl. JSON payloads such as `online`) is passed
//     through the `*const c_char` ABI as UTF-8 (`UnmanagedType.LPUTF8Str`).
//   * `online` is no longer a `*const COpaqueStruct`; in v0.3.0-beta.21 it is
//     a JSON-encoded `Online { id }` returned by `rgblib_go_online`.
//   * `rgblib_go_online` itself now returns `CResultString` (the serialized
//     `Online` JSON) instead of `CResult`.
//   * `free_online` no longer exists — the JSON has no native lifetime.

using System;
using System.Runtime.InteropServices;

namespace RgbLib
{
    /// <summary>
    /// Native methods for rgb-lib C-FFI.
    /// </summary>
    public static unsafe partial class NativeMethods
    {
        private const string LibraryName = "rgblibcffi";

        // ============================================
        // Memory Management
        // ============================================

        // Rust: pub extern "C" fn free_wallet(obj: COpaqueStruct)
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void free_wallet(COpaqueStruct obj);

        // Rust: pub extern "C" fn free_invoice(obj: COpaqueStruct)
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void free_invoice(COpaqueStruct obj);

        // NOTE: `free_online` was removed in v0.3.0-beta.21. `Online` is now a
        // JSON-encoded value with no native allocation, so nothing to free.

        // ============================================
        // Wallet Operations
        // ============================================

        // Rust: rgblib_new_wallet(wallet_data: *const c_char, keys: *const c_char) -> CResult
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResult rgblib_new_wallet(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string wallet_data,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string keys);

        // Rust: rgblib_generate_keys(bitcoin_network: *const c_char,
        //                           witness_version: *const c_char) -> CResultString
        // witness_version: "Taproot" (default) | "SegWitV0"
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_generate_keys(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string bitcoin_network,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string witness_version);

        // Rust: rgblib_restore_keys(bitcoin_network: *const c_char,
        //                          mnemonic: *const c_char,
        //                          witness_version: *const c_char) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_restore_keys(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string bitcoin_network,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string mnemonic,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string witness_version);

        // Rust: rgblib_go_online(wallet: &COpaqueStruct,
        //                       online_options: *const c_char) -> CResultString
        // online_options is the serialized OnlineOptions JSON:
        //   { "indexer_url": "...", "skip_consistency_check": bool,
        //     "vanilla_sync_lookback": <u32> }
        // The CResultString payload is the serialized Online JSON: { "id": <u64> }
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_go_online(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online_options);

        // Rust: rgblib_get_address(wallet: &COpaqueStruct) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_get_address(
            ref COpaqueStruct wallet);

        // ============================================
        // Balance Operations
        // ============================================

        // Rust: rgblib_get_btc_balance(wallet: &COpaqueStruct,
        //                             online: *const c_char, skip_sync: bool) -> CResultString
        // `online` is now the Online JSON returned by rgblib_go_online.
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_get_btc_balance(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.I1)] bool skip_sync);

        // Rust: rgblib_get_asset_balance(wallet: &COpaqueStruct,
        //                               asset_id: *const c_char) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_get_asset_balance(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string asset_id);

        // ============================================
        // UTXO Operations
        // ============================================

        // Rust: rgblib_create_utxos(wallet, online: *const c_char, up_to,
        //                          num_opt, size_opt, fee_rate, skip_sync) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_create_utxos(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.I1)] bool up_to,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string num_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string size_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string fee_rate,
            [MarshalAs(UnmanagedType.I1)] bool skip_sync);

        // Rust: rgblib_create_utxos_begin(wallet, online: *const c_char, up_to,
        //                                num_opt, size_opt, fee_rate,
        //                                skip_sync, dry_run) -> CResultString
        // NEW in v0.3.0-beta.21: added `dry_run` at the end.
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_create_utxos_begin(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.I1)] bool up_to,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string num_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string size_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string fee_rate,
            [MarshalAs(UnmanagedType.I1)] bool skip_sync,
            [MarshalAs(UnmanagedType.I1)] bool dry_run);

        // Rust: rgblib_create_utxos_end(wallet, online: *const c_char,
        //                              signed_psbt) -> CResultString
        // CHANGED in v0.3.0-beta.21: `skip_sync` parameter removed.
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_create_utxos_end(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string signed_psbt);

        // Rust: rgblib_list_unspents(wallet, online: *const c_char,
        //                           settled_only, skip_sync) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_list_unspents(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.I1)] bool settled_only,
            [MarshalAs(UnmanagedType.I1)] bool skip_sync);

        // ============================================
        // Asset Operations
        // ============================================

        // Rust: rgblib_list_assets(wallet, filter_asset_schemas) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_list_assets(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string filter_asset_schemas);

        // Rust: rgblib_issue_asset_nia(wallet, ticker, name, precision, amounts) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_issue_asset_nia(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string ticker,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string precision,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string amounts);

        // Rust: rgblib_issue_asset_cfa(wallet, name, details_opt, precision,
        //                             amounts, file_path_opt) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_issue_asset_cfa(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string details_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string precision,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string amounts,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string file_path_opt);

        // ============================================
        // Transfer Operations
        // ============================================

        // Rust: rgblib_blind_receive(wallet, asset_id_opt, assignment,
        //                           expiration_timestamp_opt, transport_endpoints,
        //                           min_confirmations) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_blind_receive(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string asset_id_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string assignment,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string expiration_timestamp_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string transport_endpoints,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string min_confirmations);

        // Rust: rgblib_send(wallet, online: *const c_char, recipient_map,
        //                  donation, fee_rate, min_confirmations,
        //                  expiration_timestamp_opt) -> CResultString
        // CHANGED in v0.3.0-beta.21: `skip_sync` parameter removed.
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_send(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string recipient_map,
            [MarshalAs(UnmanagedType.I1)] bool donation,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string fee_rate,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string min_confirmations,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string expiration_timestamp_opt);

        // Rust: rgblib_send_begin(wallet, online: *const c_char, recipient_map,
        //                        donation, fee_rate, min_confirmations,
        //                        expiration_timestamp_opt, dry_run) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_send_begin(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string recipient_map,
            [MarshalAs(UnmanagedType.I1)] bool donation,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string fee_rate,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string min_confirmations,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string expiration_timestamp_opt,
            [MarshalAs(UnmanagedType.I1)] bool dry_run);

        // Rust: rgblib_send_end(wallet, online: *const c_char,
        //                      signed_psbt) -> CResultString
        // CHANGED in v0.3.0-beta.21: `skip_sync` parameter removed.
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_send_end(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string signed_psbt);

        // Rust: rgblib_send_btc(wallet, online: *const c_char, address, amount,
        //                      fee_rate, skip_sync) -> CResultString
        // NEW in v0.3.0-beta.21.
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_send_btc(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string address,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string amount,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string fee_rate,
            [MarshalAs(UnmanagedType.I1)] bool skip_sync);

        // Rust: rgblib_sign_psbt(wallet, unsigned_psbt) -> CResultString
        // NEW in v0.3.0-beta.21.
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_sign_psbt(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string unsigned_psbt);

        // Rust: rgblib_list_transfers(wallet, asset_id_opt) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_list_transfers(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string asset_id_opt);

        // Rust: rgblib_list_transactions(wallet, online: *const c_char,
        //                               skip_sync) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_list_transactions(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.I1)] bool skip_sync);

        // Rust: rgblib_refresh(wallet, online: *const c_char, asset_id_opt,
        //                     filter, skip_sync) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_refresh(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string asset_id_opt,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string filter,
            [MarshalAs(UnmanagedType.I1)] bool skip_sync);

        // ============================================
        // Backup Operations
        // ============================================

        // Rust: rgblib_backup(wallet, backup_path, password) -> CResult
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResult rgblib_backup(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string backup_path,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string password);

        // Rust: rgblib_backup_info(wallet) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_backup_info(
            ref COpaqueStruct wallet);

        // Rust: rgblib_restore_backup(backup_path, password, target_dir) -> CResult
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResult rgblib_restore_backup(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string backup_path,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string password,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string target_dir);

        // ============================================
        // Other Operations
        // ============================================

        // Rust: rgblib_get_fee_estimation(wallet, online: *const c_char,
        //                                blocks) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_get_fee_estimation(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string online,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string blocks);

        // Rust: rgblib_finalize_psbt(wallet, signed_psbt) -> CResultString
        [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
        public static extern CResultString rgblib_finalize_psbt(
            ref COpaqueStruct wallet,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string signed_psbt);
    }

    // ============================================
    // Native Structs (ABI matched)
    // ============================================

    // Rust:
    // #[repr(C)] pub struct COpaqueStruct { ptr: *const c_void, ty: u64 }
    [StructLayout(LayoutKind.Sequential)]
    public struct COpaqueStruct
    {
        public IntPtr ptr;
        public ulong ty;
    }

    // Rust:
    // #[repr(C)] pub enum CResultValue { Ok, Err }
    public enum CResultValue : int
    {
        Ok = 0,
        Err = 1,
    }

    // Rust:
    // #[repr(C)] pub struct CResult { result: CResultValue, inner: COpaqueStruct }
    [StructLayout(LayoutKind.Sequential)]
    public struct CResult
    {
        public CResultValue result;
        public COpaqueStruct inner;

        public bool IsSuccess => result == CResultValue.Ok;
    }

    // Rust:
    // #[repr(C)] pub struct CResultString { result: CResultValue, inner: *mut c_char }
    [StructLayout(LayoutKind.Sequential)]
    public struct CResultString
    {
        public CResultValue result;
        public IntPtr inner;

        public bool IsSuccess => result == CResultValue.Ok;

        public string? GetResult()
        {
            if (!IsSuccess || inner == IntPtr.Zero) return null;
            return Marshal.PtrToStringUTF8(inner);
        }

        public string? GetError()
        {
            if (IsSuccess || inner == IntPtr.Zero) return null;
            return Marshal.PtrToStringUTF8(inner);
        }
    }
}
