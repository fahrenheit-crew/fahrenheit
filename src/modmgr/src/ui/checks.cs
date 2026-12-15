// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

using unsafe hostfxr_resolve_frameworks_result_fn = delegate* unmanaged[Cdecl]<PInvoke.hostfxr_resolve_frameworks_result*, void*, void>;

internal static partial class PInvoke {
    /* [fkelava 13/12/26 14:57]
     * In `hostfxr` strings are UTF-16 on Windows and UTF-8 on non-Windows.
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
    internal static unsafe FhCheckResult setup_check_vcredist(FhCheckArch arch) {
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
        const int MSC_BUILD = 37029;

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
    internal static unsafe FhCheckResult setup_check_nethost(FhCheckArch arch) {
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

    private static void show_checks() {
        if (OperatingSystem.IsWindowsVersionAtLeast(6, 1)) {
            _checks_popup_queued = true;

            _checks_dotnet_x86   = setup_check_nethost (FhCheckArch.X86);
            _checks_dotnet_x64   = setup_check_nethost (FhCheckArch.X64);
            _checks_vcredist_x86 = setup_check_vcredist(FhCheckArch.X86);
            _checks_vcredist_x64 = setup_check_vcredist(FhCheckArch.X64);
        }
        else {
            Log.error("Performing checks is not supported on Linux!");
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
            FhCheckResult.INVALID_BIN    => "Invalid binaries",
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

        ImGui.SetNextWindowPos(ImGui.GetMainViewport().GetCenter(), new Vector2(0.5f));
        ImGui.SetNextWindowSize(new Vector2(330f, 184f));

        if (!ImGui.BeginPopupModal("Requirement Checks", ImGuiWindowFlags.NoResize)) {
            return;
        }

        render_check(".NET Runtime (x86):", _checks_dotnet_x86);
        render_check(".NET Runtime (x64):", _checks_dotnet_x64);
        render_check( "VC++ Redist (x86):", _checks_vcredist_x86);
        render_check( "VC++ Redist (x64):", _checks_vcredist_x64);

        Vector2 button_size = new() {
            X = ImGui.GetContentRegionAvail().X,
            Y = ImGui.GetTextLineHeightWithSpacing(),
        };

        if (ImGui.Button("Close", button_size)) {
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }
}
