// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

using unsafe hostfxr_resolve_frameworks_result_fn = delegate* unmanaged[Cdecl]<PInvoke.hostfxr_resolve_frameworks_result*, void*, void>;

internal static partial class PInvoke {
    /* [fkelava 13/12/26 14:57]
     * In `hostfxr`, strings are UTF-16 on Windows and UTF-8 on non-Windows.
     * https://github.com/dotnet/runtime/blob/ae989d4dc9599943d80ff5ba833ec07eead71a11/src/native/corehost/hostfxr.h#L15
     *
     * `sbyte*` is chosen because the `sbyte*` string ctor is taken as "UTF-8 on non-Windows".
     * BUT CAREFUL! On Windows `sbyte*` is interpreted as CP_ACP - ANSI, so we have to cast to `char*`.
     */

    [ExtendedLayout(ExtendedLayoutKind.CStruct)]
    public unsafe struct hostfxr_initialize_parameters {
        public nuint  size;
        public sbyte* host_path;
        public sbyte* dotnet_root;
    }

    [ExtendedLayout(ExtendedLayoutKind.CStruct)]
    public readonly unsafe struct hostfxr_framework_result {
        public readonly nuint  size;
        public readonly sbyte* name;
        public readonly sbyte* requested_version;
        public readonly sbyte* resolved_version;
        public readonly sbyte* resolved_path;
    }

    [ExtendedLayout(ExtendedLayoutKind.CStruct)]
    public readonly unsafe struct hostfxr_resolve_frameworks_result {
        public readonly nuint                     size;
        public readonly nuint                     resolved_count;
        public readonly hostfxr_framework_result* resolved_frameworks;
        public readonly nuint                     unresolved_count;
        public readonly hostfxr_framework_result* unresolved_frameworks;
    }

    /// <summary>
    ///     Resolves available .NET frameworks for a runtime config.
    /// </summary>
    /// <param name="runtime_config_path">Path to the .runtimeconfig.json file.</param>
    /// <param name="parameters">Optional. Additional parameters for initialization.</param>
    /// <param name="callback">Optional. Result callback invoked with result of the resolution.</param>
    /// <param name="result_context"> Optional. Additional context passed to the result callback.</param>
    /// <returns>0 on success, otherwise failure.</returns>
    /// <remarks>
    ///     On Windows, strings are UTF-16; on non-Windows, UTF-8.
    /// </remarks>
    [LibraryImport("hostfxr")]
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvCdecl) ] )] // HOSTFXR_CALLTYPE
    internal static unsafe partial int hostfxr_resolve_frameworks_for_runtime_config(
        byte*                                runtime_config_path,
        hostfxr_initialize_parameters*       parameters,
        hostfxr_resolve_frameworks_result_fn callback,
        void*                                result_context
    );
}

internal enum FhCheckArch {
    X86 = 1,
    X64 = 2,
}

internal enum FhCheckResult {
    SUCCESS        =  1, // The check was successful.
    FAILURE        =  2, // The check failed. The requisite object is not present.
    MISSING_BIN    =  3, // Either game binary is missing.
    INVALID_BIN    =  4, // Either game binary is invalid.
    MISSING_VBF    =  5, // Either VBF archive is missing.
    INTERNAL_ERROR = -1, // An internal error occurred.
}

internal static partial class ModManager {
    private static readonly Hash HASH_STEAM_X = Hash.FromBytes([
        0x72, 0xEE, 0xDC, 0xB2, 0x09, 0xFD, 0xFA, 0x0A,
        0x78, 0xED, 0xAF, 0x2B, 0xE3, 0x67, 0xA5, 0xBC,
        0x28, 0x29, 0xA4, 0xB9, 0x47, 0xF1, 0xBB, 0x5C,
        0x29, 0x17, 0x7C, 0xCB, 0x8E, 0xA3, 0x4D, 0x77,
    ]);

    private static readonly Hash HASH_STEAM_X2 = Hash.FromBytes([
        0x77, 0x43, 0x3A, 0xAA, 0x25, 0x61, 0x18, 0xB0,
        0xAD, 0xED, 0x51, 0x6F, 0xEF, 0x45, 0xCA, 0xB9,
        0x32, 0x3A, 0x1F, 0x2C, 0x3D, 0x19, 0x93, 0x29,
        0x6F, 0x55, 0xB1, 0x26, 0x73, 0x58, 0x1D, 0xC5,
    ]);

    private static readonly Hash HASH_GOG_X = Hash.FromBytes([
        0x2C, 0xAB, 0x17, 0xDA, 0x3A, 0x89, 0x5D, 0x93,
        0x6E, 0x71, 0x9C, 0x83, 0x40, 0x31, 0x3D, 0x7D,
        0x35, 0x45, 0x1A, 0x07, 0xE9, 0x5A, 0x5C, 0xF5,
        0x07, 0xE3, 0x78, 0xA1, 0xF7, 0xF1, 0xC2, 0x17,
    ]);

    private static readonly Hash HASH_GOG_X2 = Hash.FromBytes([
        0x08, 0x58, 0xC6, 0x67, 0xFE, 0x1E, 0xD0, 0xC9,
        0x9C, 0x6E, 0x3C, 0x82, 0x0C, 0xEF, 0xB1, 0x73,
        0x90, 0x86, 0x2D, 0x96, 0xAE, 0x59, 0x93, 0x99,
        0x55, 0x63, 0x10, 0xF8, 0x59, 0x05, 0xB1, 0x1B,
    ]);

    private static bool _checks_popup_queued;

    private static FhCheckResult _checks_game         = FhCheckResult.FAILURE;
    private static FhCheckResult _checks_dotnet_x86   = FhCheckResult.FAILURE;
    private static FhCheckResult _checks_dotnet_x64   = FhCheckResult.FAILURE;
    private static FhCheckResult _checks_vcredist_x86 = FhCheckResult.FAILURE;
    private static FhCheckResult _checks_vcredist_x64 = FhCheckResult.FAILURE;

    private static FhCheckResult _nethost_pending_check_result;

    [UnmanagedCallersOnly(CallConvs = [ typeof(CallConvCdecl) ] )]
    internal static unsafe void setup_hostfxr_resolve_cb(
        PInvoke.hostfxr_resolve_frameworks_result* result,
        void* result_context
    ) {
        _nethost_pending_check_result = result->resolved_count != 0
            ? FhCheckResult.SUCCESS
            : FhCheckResult.FAILURE;
    }

    [SupportedOSPlatform("windows6.1")]
    internal static unsafe FhCheckResult check_vcredist(FhCheckArch arch) {
        /* [fkelava 12/11/26 17:43]
         * There are many ways of checking for VC++ presence, but we use the only semi-official one. Per MSDN:
         *
         * https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files?view=msvc-170#install-the-redistributable-packages
         * > The current {...} version {...} stored in HKLM\SOFTWARE\Wow6432Node\Microsoft\VisualStudio\14.0\VC\Runtimes\{x86|x64|arm64}.
         * > (You need to check {...} Wow6432Node {...} only {...} to view the version of the x86 package on an x64 platform.)
         *
         * We use KEY_WOW64_32KEY to automatically redirect us to Wow6432Node as necessary.
         */

        string key_name = arch switch {
            FhCheckArch.X86 => @"SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\X86",
            FhCheckArch.X64 => @"SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\X64",

            _ => string.Empty,
        };

        if (key_name == string.Empty)
            return FhCheckResult.INTERNAL_ERROR;

        uint sam = arch switch {
            FhCheckArch.X86 => KEY.KEY_READ | KEY.KEY_WOW64_32KEY,
            FhCheckArch.X64 => KEY.KEY_READ | KEY.KEY_WOW64_64KEY,

            _ => throw new UnreachableException(),
        };

        HKEY key;
        int  ret;

        fixed (char* ptr_key_name = key_name) {
            ret = Windows.RegOpenKeyExW(
                HKEY.HKEY_LOCAL_MACHINE,
                ptr_key_name,
                0,
                sam,
                &key
            );
        }

        if (ret != ERROR.ERROR_SUCCESS) {
            Console.WriteLine($"[!] RegOpenKeyExW() failed with code 0x{ret:X}.");
            return FhCheckResult.INTERNAL_ERROR;
        }

        uint val_installed = 0;
        uint val_major     = 0;
        uint val_minor     = 0;
        uint val_bld       = 0;

        uint reg_type_sz = sizeof(uint);
        uint reg_flags   = RRF.RRF_RT_REG_DWORD;

        fixed (char* ptr_installed = "Installed")
        fixed (char* ptr_major     = "Major")
        fixed (char* ptr_minor     = "Minor")
        fixed (char* ptr_bld       = "Bld") {
            if (   Windows.RegGetValueW(key, null, ptr_installed, reg_flags, null, &val_installed, &reg_type_sz) != ERROR.ERROR_SUCCESS
                || Windows.RegGetValueW(key, null, ptr_major,     reg_flags, null, &val_major,     &reg_type_sz) != ERROR.ERROR_SUCCESS
                || Windows.RegGetValueW(key, null, ptr_minor,     reg_flags, null, &val_minor,     &reg_type_sz) != ERROR.ERROR_SUCCESS
                || Windows.RegGetValueW(key, null, ptr_bld,       reg_flags, null, &val_bld,       &reg_type_sz) != ERROR.ERROR_SUCCESS
            ) {
                Console.WriteLine("[!] RegGetValueW() failed.");
                return FhCheckResult.INTERNAL_ERROR;
            }
        }

        /* [fkelava 13/11/26 15:35]
         * https://devblogs.microsoft.com/oldnewthing/20221219-00/?p=107601/
         * > If the compiler’s self-reported version is `aa.bb.ccccc.dd`, then _MSC_VER is `aabb` and _MSC_FULL_VER is `aabbccccc`.
         * > In other words, `_MSC_VER = aa * 100 + bb` and `_MSC_FULL_VER = aa * 10000000 + bb * 100000 + ccccc`.
         *
         * In C# we have no way to obtain the native compiler version in use. It must be maintained by hand for each version.
         */

        const int MSC_MAJOR = 19;
        const int MSC_MINOR = 52;
        const int MSC_BUILD = 37025;

        /* [fkelava 13/11/26 15:35]
         * https://learn.microsoft.com/en-us/cpp/porting/binary-compat-2015-2017?view=msvc-170
         * > The Redistributable your app uses has a similar binary-compatibility restriction. When you mix binaries built by different
         * > supported versions of the build tools, the Redistributable version must be at least as new as the latest build tools used by any app component.
         *
         * https://learn.microsoft.com/en-us/cpp/overview/compiler-versions?view=msvc-170#visual-studio-2026-and-later
         * > The MSVC build tools that ship with Visual Studio 2026 and later start at version 14.50, and _MSC_VER starts at 1950.
         */

        bool ok = val_installed == 1
               && val_major     >= MSC_MAJOR - 5
               && val_minor     >= MSC_MINOR
               && val_bld       >= MSC_BUILD;

        return ok
            ? FhCheckResult.SUCCESS
            : FhCheckResult.FAILURE;
    }

    [SupportedOSPlatform("windows6.1")]
    internal static unsafe FhCheckResult check_nethost(FhCheckArch arch) {
        /* [fkelava 12/11/26 17:43]
         * `hostfxr` does reliable .NET probing, but regrettably assumes that the caller's architecture is also the
         * -target- architecture. So our 64-bit manager cannot probe for a 32-bit runtime, and vice versa, in the ordinary way.
         *
         * What then? Improvisation. The install location for globally installed runtimes is stored in the registry. We
         * consider only global runtimes valid, so we feed said location to `hostfxr` to put it on the right trail.
         *
         * See https://github.com/dotnet/runtime/blob/main/src/native/corehost/hostmisc/pal.windows.c.
         */

        string key_name = arch switch {
            FhCheckArch.X86 => @"SOFTWARE\dotnet\Setup\InstalledVersions\X86",
            FhCheckArch.X64 => @"SOFTWARE\dotnet\Setup\InstalledVersions\X64",

            _ => string.Empty,
        };

        if (key_name == string.Empty)
            return FhCheckResult.INTERNAL_ERROR;

        /* [fkelava 12/11/26 17:43]
         * For some reason `InstallLocation` is _only_ available in WOW6432Node. This is apparently intentional, v.
         * https://github.com/dotnet/runtime/blob/10a7b5e3ee5b7c8b75c03b23dc4e2a8db6a02b0e/src/native/corehost/hostmisc/pal.windows.c#L405.
         */
        HKEY key;
        int  ret;

        fixed (char* ptr_key_name = key_name) {
            ret = Windows.RegOpenKeyExW(
                HKEY.HKEY_LOCAL_MACHINE,
                ptr_key_name,
                0,
                KEY.KEY_READ | KEY.KEY_WOW64_32KEY,
                &key
            );
        }

        if (ret != ERROR.ERROR_SUCCESS) {
            Console.WriteLine($"[!] RegOpenKeyExW() failed with code 0x{ret:X}.");
            return FhCheckResult.INTERNAL_ERROR;
        }

        byte* path_dotnet_root = stackalloc byte[0x100];

        uint reg_type_sz = 0x100;
        uint reg_flags   = RRF.RRF_RT_REG_SZ;

        fixed (char* ptr_key_instloc = "InstallLocation") {
            ret = Windows.RegGetValueW(
                key,
                null,
                ptr_key_instloc,
                reg_flags,
                null,
                path_dotnet_root,
                &reg_type_sz
            );
        }

        if (ret != ERROR.ERROR_SUCCESS) {
            Console.WriteLine($"[!] RegGetValueW() failed with code 0x{ret:X}.");
            return FhCheckResult.INTERNAL_ERROR;
        }

        string rtcfg_name = arch switch {
            FhCheckArch.X86 => "fhr.runtimeconfig.json",      // Or anything else known to be x86 only.
            FhCheckArch.X64 => "fhmodmgr.runtimeconfig.json", // Or anything else known to be x64 only.

            _ => throw new UnreachableException(),
        };

        if (Environment.ProcessPath == null) {
            Console.WriteLine("[!] Environment.ProcessPath is unavailable.");
            return FhCheckResult.INTERNAL_ERROR;
        }

        string  path_proc   = Environment.ProcessPath;
        string? path_fh_bin;

        if ((path_fh_bin = Path.GetDirectoryName(path_proc)) == null) {
            Console.WriteLine("[!] Cannot obtain path to `bin` directory.");
            return FhCheckResult.INTERNAL_ERROR;
        }

        byte*      path_rtcfg = stackalloc byte[0x100];
        Span<char> span_rtcfg = new(path_rtcfg, (0x100 * sizeof(byte)) / sizeof(char));

        if (!Path.TryJoin(path_fh_bin, rtcfg_name, span_rtcfg, out _)) {
            Console.WriteLine($"[!] Cannot create path to `{rtcfg_name}`.");
            return FhCheckResult.INTERNAL_ERROR;
        }

        PInvoke.hostfxr_initialize_parameters hostfxr_params;
        hostfxr_params.dotnet_root = (sbyte*) path_dotnet_root;

        /* [fkelava 13/12/26 15:27]
         * Normally this would have to be wrapped in a `try`, but since this is
         * to be called _from a .NET application_, `hostfxr` MUST be loaded.
         */
        int rc = PInvoke.hostfxr_resolve_frameworks_for_runtime_config(
            path_rtcfg,
            &hostfxr_params,
            &setup_hostfxr_resolve_cb,
            null
        );

        if (rc != 0) {
            Console.WriteLine($"[!] hostfxr: resolve_frameworks_for_runtime_config() failed with code 0x{rc:X}.");
            return FhCheckResult.FAILURE;
        }

        return _nethost_pending_check_result;
    }

    [SupportedOSPlatform("linux")]
    private static unsafe FhCheckResult check_nethost_linux(FhCheckArch arch) {
        if (!Enum.IsDefined(arch)) {
            return FhCheckResult.INTERNAL_ERROR;
        }

        string rtcfg_name = arch switch {
            FhCheckArch.X86 => "fhr.runtimeconfig.json",      // Or anything else known to be x86 only.
            FhCheckArch.X64 => "fhmodmgr.runtimeconfig.json", // Or anything else known to be x64 only.

            _ => throw new UnreachableException(),
        };

        string path_dotnet_root = Path.Join(
            Config.path_proton_prefix,
            "pfx",
            "drive_c",
            arch == FhCheckArch.X86
                ? "Program Files (x86)"
                : "Program Files",
            "dotnet"
        );

        string path_rtcfg_file = Path.Join(
            Path.GetDirectoryName(Environment.ProcessPath),
            rtcfg_name
        );

        if (path_dotnet_root.Length > 0x1000 || path_rtcfg_file.Length > 0x1000) {
            return FhCheckResult.FAILURE;
        }

        byte* path_dotnet = (byte*)NativeMemory.AllocZeroed(0x1000);
        byte* path_rtcfg  = (byte*)NativeMemory.AllocZeroed(0x1000);

        fixed (char* ptr_dotnet = path_dotnet_root) {
            Encoding.UTF8.GetBytes(ptr_dotnet, path_dotnet_root.Length, path_dotnet, path_dotnet_root.Length);
        }

        fixed (char* ptr_rtcfg = path_rtcfg_file) {
            Encoding.UTF8.GetBytes(ptr_rtcfg, path_rtcfg_file.Length, path_rtcfg, path_rtcfg_file.Length);
        }

        PInvoke.hostfxr_initialize_parameters hostfxr_params;
        hostfxr_params.dotnet_root = (sbyte*)path_dotnet;

        int rc = PInvoke.hostfxr_resolve_frameworks_for_runtime_config(
            path_rtcfg,
            &hostfxr_params,
            &setup_hostfxr_resolve_cb,
            null
        );

        NativeMemory.Free(path_dotnet);
        NativeMemory.Free(path_rtcfg);

        if (rc != 0) {
            Console.WriteLine($"[!] hostfxr: resolve_frameworks_for_runtime_config() failed with code 0x{rc:X}.");
            return FhCheckResult.FAILURE;
        }

        return _nethost_pending_check_result;
    }

    private static FhCheckResult check_game() {
        string path_exe_x  = Path.Join(Config.path_game, "FFX.exe");
        string path_exe_x2 = Path.Join(Config.path_game, "FFX-2.exe");

        string path_vbf_x  = Path.Join(Config.path_game, "data", "FFX_Data.vbf");
        string path_vbf_x2 = Path.Join(Config.path_game, "data", "FFX2_Data.vbf");

        byte[] buf = ArrayPool<byte>.Shared.Rent(4096 * 16);
        new Span<byte>(buf).Clear();

        try {
            using FileStream file_exe_x  = File.OpenRead(path_exe_x);
            using FileStream file_exe_x2 = File.OpenRead(path_exe_x2);

            using Hasher hasher_x  = Hasher.New();
            using Hasher hasher_x2 = Hasher.New();

            int read_x;
            while ((read_x = file_exe_x.Read(buf.AsSpan())) != 0) {
                hasher_x.Update(buf.AsSpan(0, read_x));
            }

            int read_x2;
            while ((read_x2 = file_exe_x2.Read(buf.AsSpan())) != 0) {
                hasher_x2.Update(buf.AsSpan(0, read_x2));
            }

            Hash hash_x  = hasher_x .Finalize();
            Hash hash_x2 = hasher_x2.Finalize();

            bool valid_x  = hash_x  == HASH_STEAM_X  || hash_x  == HASH_GOG_X;
            bool valid_x2 = hash_x2 == HASH_STEAM_X2 || hash_x2 == HASH_GOG_X2;

            if (!valid_x || !valid_x2) {
                return FhCheckResult.INVALID_BIN;
            }
        }
        catch (FileNotFoundException) {
            return FhCheckResult.MISSING_BIN;
        }
        catch {
            return FhCheckResult.INTERNAL_ERROR;
        }
        finally {
            ArrayPool<byte>.Shared.Return(buf);
        }

        if (   !File.Exists(path_vbf_x)
            || !File.Exists(path_vbf_x2)
        ) {
            return FhCheckResult.MISSING_VBF;
        }

        return FhCheckResult.SUCCESS;
    }

    private static void show_checks() {
        _checks_popup_queued = true;

        _checks_game = check_game();

        if (OperatingSystem.IsWindowsVersionAtLeast(6, 1)) {
            _checks_dotnet_x86   = check_nethost (FhCheckArch.X86);
            _checks_dotnet_x64   = check_nethost (FhCheckArch.X64);
            _checks_vcredist_x86 = check_vcredist(FhCheckArch.X86);
            _checks_vcredist_x64 = check_vcredist(FhCheckArch.X64);
        }
        else if (OperatingSystem.IsLinux()) {
            _checks_dotnet_x86   = check_nethost_linux(FhCheckArch.X86);
            _checks_dotnet_x64   = check_nethost_linux(FhCheckArch.X64);
        }
        else {
            Log.error($"Performing requirement checks is not supported on {Environment.OSVersion}!");
            show_save_transfer();
            return;
        }

        if (Config.first_launch
            && _checks_game          == FhCheckResult.SUCCESS
            && _checks_dotnet_x86    == FhCheckResult.SUCCESS
            && _checks_dotnet_x64    == FhCheckResult.SUCCESS
            && (_checks_vcredist_x86 == FhCheckResult.SUCCESS || OperatingSystem.IsLinux())
            && (_checks_vcredist_x64 == FhCheckResult.SUCCESS || OperatingSystem.IsLinux())
        ) {
            _checks_popup_queued = false;
            show_save_transfer();
        }
    }

    private static void render_check(string label, FhCheckResult status) {
        Vector4 color = status == FhCheckResult.SUCCESS
            ? new(0.1f, 1.0f, 0.1f, 1.0f)
            : new(1.0f, 0.1f, 0.1f, 1.0f);

        string status_text = status switch {
            FhCheckResult.SUCCESS        => "Valid",
            FhCheckResult.FAILURE        => "Missing",
            FhCheckResult.MISSING_BIN    => "Missing binaries",
            FhCheckResult.INVALID_BIN    => "Unsupported game version",
            FhCheckResult.MISSING_VBF    => "Missing archives",
            FhCheckResult.INTERNAL_ERROR => "Internal error",

            _ => throw new UnreachableException(),
        };

        ImGui.Text(label);
        ImGui.SameLine(155f);
        ImGui.TextColored(color, status_text);
    }

    private static void render_checks() {
        if (_checks_popup_queued) {
            _checks_popup_queued = false;
            ImGui.OpenPopup("Requirement Checks");
        }

        Vector2 window_size = new(355f, 212f);

        // We don't perform the VC++ Redist checks on Linux, so we adjust the
        // window size and forgo rendering them.
        if (OperatingSystem.IsLinux()) {
            window_size.Y -= 56f;
        }

        ImGui.SetNextWindowPos(ImGui.GetMainViewport().GetCenter(), new Vector2(0.5f));
        ImGui.SetNextWindowSize(window_size);

        if (!ImGui.BeginPopupModal("Requirement Checks", ImGuiWindowFlags.NoResize)) {
            return;
        }

        render_check("Game:",               _checks_game);
        render_check(".NET Runtime (x86):", _checks_dotnet_x86);
        render_check(".NET Runtime (x64):", _checks_dotnet_x64);

        if (!OperatingSystem.IsLinux()) {
            render_check( "VC++ Redist (x86):", _checks_vcredist_x86);
            render_check( "VC++ Redist (x64):", _checks_vcredist_x64);
        }

        Vector2 button_size = new() {
            X = ImGui.GetContentRegionAvail().X,
            Y = ImGui.GetTextLineHeightWithSpacing(),
        };

        if (ImGui.Button("Close", button_size)) {
            if (Config.first_launch) {
                show_save_transfer();
            }

            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }
}
