// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

#include <fhsetup.h>

// Win32
#include <msi.h>
#include <pathcch.h>
#include <shobjidl.h>
#include <shlguid.h>
#include <shlwapi.h>
#include <strsafe.h>

// (U)CRT
#include <stdio.h>

// .NET hosting API
#include <nethost.h>
#include <coreclr_delegates.h>
#include <hostfxr.h>

hostfxr_resolve_frameworks_for_runtime_config_fn g_fnptr_hostfxr_resolve;

FH_CHECK_RESULT g_nethost_pending_check_result;

/* [fkelava 13/11/26 13:40]
 * This is adapted from Stage 1. It should be kept in sync with `s1_load_hostfxr`.
 */

// Uses the `nethost` library to discover the location of the .NET hosting library,
// `hostfxr`, and obtains the necessary function pointers from it.
static bool setup_check_hostfxr() {
    if (g_fnptr_hostfxr_resolve)
        return true;

    wchar_t path_hostfxr_buf[MAX_PATH];
    size_t  path_hostfxr_size = sizeof(path_hostfxr_buf) / sizeof(wchar_t);

    int rc = get_hostfxr_path(
        path_hostfxr_buf,
        &path_hostfxr_size,
        nullptr
    );

    if (rc != 0) {
        fwprintf_s(stderr, L"[!] get_hostfxr_path() failed with code 0x%X.\n", rc);
        return false;
    }

    HMODULE lib_hostfxr = LoadLibraryW(path_hostfxr_buf);

    if (lib_hostfxr == nullptr) {
        fwprintf_s(stderr, L"[!] LoadLibraryW() failed with code 0x%X.\n", GetLastError());
        return false;
    }

    g_fnptr_hostfxr_resolve = (hostfxr_resolve_frameworks_for_runtime_config_fn) GetProcAddress(lib_hostfxr, "hostfxr_resolve_frameworks_for_runtime_config");

    return g_fnptr_hostfxr_resolve;
}

// Receives the result of a Host FXR probe for .NET runtimes.
static void HOSTFXR_CALLTYPE setup_hostfxr_resolve_cb(
    const hostfxr_resolve_frameworks_result* result,
          void*                              result_context
) {
    g_nethost_pending_check_result = result->resolved_count != 0
        ? SUCCESS
        : FAILURE;
}

// Create a shortcut to a given object.
static HRESULT setup_create_link(
    LPCWSTR path_target,  // [in] The absolute path to the target.
    LPCWSTR path_link,    // [in] The absolute path where the shortcut is to be saved.
    LPCWSTR path_workdir, // [in] The absolute path to the working directory of the shortcut's target.
    LPCWSTR args          // [in] The command-line arguments for the shortcut.
) {
    IShellLinkW*  ptr_IShellLinkW  = nullptr;
    IPersistFile* ptr_IPersistFile = nullptr;

    HRESULT hr = CoCreateInstance(
        CLSID_ShellLink,
        NULL,
        CLSCTX_INPROC_SERVER,
        IID_IShellLinkW,
        (LPVOID*) &ptr_IShellLinkW
    );

    if (FAILED(hr))
        return hr;

    hr = ptr_IShellLinkW->SetWorkingDirectory(path_workdir);

    if (FAILED(hr)) {
        fwprintf_s(stderr, L"IShellLinkW::SetWorkingDirectory() failed with code 0x%X.\n", hr);

        ptr_IShellLinkW->Release();
        return hr;
    }

    hr = ptr_IShellLinkW->SetPath(path_target);

    if (FAILED(hr)) {
        fwprintf_s(stderr, L"IShellLinkW::SetPath() failed with code 0x%X.\n", hr);

        ptr_IShellLinkW->Release();
        return hr;
    }

    hr = ptr_IShellLinkW->SetArguments(args);

    if (FAILED(hr)) {
        fwprintf_s(stderr, L"IShellLinkW::SetArguments() failed with code 0x%X.\n", hr);

        ptr_IShellLinkW->Release();
        return hr;
    }

    hr = ptr_IShellLinkW->QueryInterface(
        IID_IPersistFile,
        (LPVOID*) &ptr_IPersistFile
    );

    if (FAILED(hr)) {
        fwprintf_s(stderr, L"IShellLinkW::QI(IPersistFile) failed with code 0x%X.\n", hr);

        ptr_IShellLinkW->Release();
        return hr;
    }

    hr = ptr_IPersistFile->Save(path_link, TRUE);
    ptr_IPersistFile->Release();

    return hr;
}

// Creates shortcuts to launch the supported games using Fahrenheit.
static bool setup_create_links(
    wchar_t* path_ffx, // [in] The absolute path to `FFX.exe`.
    wchar_t* path_ffx2 // [in] The absolute path to `FFX-2.exe`.
) {
    const wchar_t* name_link_ffx    = L"\\Final Fantasy X (Fahrenheit).lnk";
    const wchar_t* name_link_ffx2   = L"\\Final Fantasy X-2 (Fahrenheit).lnk";
    const wchar_t* name_link_ffx2lm = L"\\Final Fantasy X-2 LM (Fahrenheit).lnk";

    wchar_t path_link_ffx   [MAX_PATH] = { 0 }; // The absolute path of the shortcut for launching FF X.
    wchar_t path_link_ffx2  [MAX_PATH] = { 0 }; // The absolute path of the shortcut for launching FF X-2.
    wchar_t path_link_ffx2lm[MAX_PATH] = { 0 }; // The absolute path of the shortcut for launching FF X-2 LM.
    wchar_t args_ffx2lm     [MAX_PATH] = { 0 }; // The arguments to launch FF X-2 LM with.

    wchar_t path_stage0     [MAX_PATH] = { 0 }; // The absolute path to `fhstage0.exe`.
    wchar_t path_dir_fh_bin [MAX_PATH] = { 0 }; // The absolute path to the 'fahrenheit\bin'.
    wchar_t path_dir_fh     [MAX_PATH] = { 0 }; // The absolute path to the 'fahrenheit' directory.

    PathQuoteSpacesW(path_ffx);
    PathQuoteSpacesW(path_ffx2);

    DWORD path_dir_fh_bin_size = GetModuleFileNameW(
        NULL,
        path_dir_fh_bin,
        sizeof(path_dir_fh_bin) / sizeof(wchar_t)
    );

    if (path_dir_fh_bin_size == 0) {
        fwprintf_s(stderr, L"[!] GetModuleFileNameW() failed with code 0x%X.\n", GetLastError());
        return false;
    }

    HRESULT hr;
    if ((hr = PathCchRemoveFileSpec(path_dir_fh_bin, MAX_PATH)) != S_OK) {
        fwprintf_s(stderr, L"PathCchRemoveFileSpec() failed for path %s, error code: %X\n", path_dir_fh_bin, hr);
        return false;
    }

    if (FAILED(StringCchCatW(path_stage0, MAX_PATH, path_dir_fh_bin)) ||
        FAILED(StringCchCatW(path_stage0, MAX_PATH, L"\\fhstage0.exe"))
    ) {
        fwprintf_s(stderr, L"[!] Failed to prepare path to Stage 0.\n");
        return false;
    }

    PathQuoteSpacesW(path_stage0);

    if (FAILED(StringCchCatW(path_dir_fh, MAX_PATH, path_dir_fh_bin))) {
        fwprintf_s(stderr, L"[!] Failed to prepare path of game working directory.\n");
        return false;
    }

    if ((hr = PathCchRemoveFileSpec(path_dir_fh, MAX_PATH)) != S_OK) {
        fwprintf_s(stderr, L"PathCchRemoveFileSpec() failed for path %s, error code: %X\n", path_dir_fh, hr);
        return false;
    }

    if (FAILED(StringCchCatW(path_link_ffx,    MAX_PATH, path_dir_fh     )) ||
        FAILED(StringCchCatW(path_link_ffx2,   MAX_PATH, path_dir_fh     )) ||
        FAILED(StringCchCatW(path_link_ffx2lm, MAX_PATH, path_dir_fh     )) ||
        FAILED(StringCchCatW(path_link_ffx,    MAX_PATH, name_link_ffx   )) ||
        FAILED(StringCchCatW(path_link_ffx2,   MAX_PATH, name_link_ffx2  )) ||
        FAILED(StringCchCatW(path_link_ffx2lm, MAX_PATH, name_link_ffx2lm))
    ) {
        fwprintf_s(stderr, L"[!] Failed to prepare link paths.\n");
        return false;
    }

    // X-2 LM args prep
    if (FAILED(StringCchCatW(args_ffx2lm, MAX_PATH, path_ffx2              )) ||
        FAILED(StringCchCatW(args_ffx2lm, MAX_PATH, L" -- FFX2_LASTMISSION"))
    ) {
        fwprintf_s(stderr, L"[!] Failed to prepare target paths.\n");
        return false;
    }

    // Link creation
    hr = setup_create_link(
        path_stage0,
        path_link_ffx,
        path_dir_fh_bin,
        path_ffx
    );

    if (FAILED(hr))
        return false;

    hr = setup_create_link(
        path_stage0,
        path_link_ffx2,
        path_dir_fh_bin,
        path_ffx2
    );

    if (FAILED(hr))
        return false;

    hr = setup_create_link(
        path_stage0,
        path_link_ffx2lm,
        path_dir_fh_bin,
        args_ffx2lm
    );

    return SUCCEEDED(hr);
}

void setup_check_rescan() {
    g_check_vc_x86  = setup_check_vcredist(X86);
    g_check_vc_x64  = setup_check_vcredist(X64);
    g_check_net_x86 = setup_check_nethost (X86);
    g_check_net_x64 = setup_check_nethost (X64);
}

FH_CHECK_RESULT setup_check_vcredist(
    FH_CHECK_TYPE type
) {
    /* [fkelava 12/11/26 17:43]
     * There are many ways of checking for VC++ presence, but we use the only semi-official one. Per MSDN:
     *
     * https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files?view=msvc-170#install-the-redistributable-packages
     * > The current {...} version {...} stored in HKLM\SOFTWARE\Wow6432Node\Microsoft\VisualStudio\14.0\VC\Runtimes\{x86|x64|arm64}.
     * > (You need to check {...} Wow6432Node {...} only {...} to view the version of the x86 package on an x64 platform.)
     *
     * We use KEY_WOW64_32KEY to automatically redirect us to Wow6432Node as necessary.
     */

    LPCWSTR key_name;
    if      (type == X86) key_name = L"SOFTWARE\\Microsoft\\VisualStudio\\14.0\\VC\\Runtimes\\X86";
    else if (type == X64) key_name = L"SOFTWARE\\Microsoft\\VisualStudio\\14.0\\VC\\Runtimes\\X64";
    else return INTERNAL_ERROR;

    REGSAM sam = KEY_READ;
    if      (type == X86) sam |= KEY_WOW64_32KEY;
    else if (type == X64) sam |= KEY_WOW64_64KEY;

    HKEY    key;
    LSTATUS ret = RegOpenKeyExW(
        HKEY_LOCAL_MACHINE,
        key_name,
        0,
        sam,
        &key
    );

    if (ret != ERROR_SUCCESS) {
        fwprintf_s(stderr, L"[!] RegOpenKeyExW() failed with code 0x%X.\n", ret);
        return INTERNAL_ERROR;
    }

    DWORD val_installed = 0;
    DWORD val_major     = 0;
    DWORD val_minor     = 0;
    DWORD val_bld       = 0;

    DWORD reg_type_sz = sizeof(DWORD);
    DWORD reg_flags   = RRF_RT_REG_DWORD;

    if (RegGetValueW(key, nullptr, L"Installed", reg_flags, nullptr, &val_installed, &reg_type_sz) != ERROR_SUCCESS ||
        RegGetValueW(key, nullptr, L"Major",     reg_flags, nullptr, &val_major,     &reg_type_sz) != ERROR_SUCCESS ||
        RegGetValueW(key, nullptr, L"Minor",     reg_flags, nullptr, &val_minor,     &reg_type_sz) != ERROR_SUCCESS ||
        RegGetValueW(key, nullptr, L"Bld",       reg_flags, nullptr, &val_bld,       &reg_type_sz) != ERROR_SUCCESS
    ) {
        fwprintf_s(stderr, L"[!] RegGetValueW() failed with code 0x%X.\n", ret);
        return INTERNAL_ERROR;
    }

    /* [fkelava 13/11/26 15:35]
     * https://devblogs.microsoft.com/oldnewthing/20221219-00/?p=107601/
     * > If the compiler’s self-reported version is `aa.bb.ccccc.dd`, then _MSC_VER is `aabb` and _MSC_FULL_VER is `aabbccccc`.
     * > In other words, `_MSC_VER = aa * 100 + bb` and `_MSC_FULL_VER = aa * 10000000 + bb * 100000 + ccccc`.
     */

    const int MSC_MAJOR = _MSC_FULL_VER / 10000000;
    const int MSC_MINOR = _MSC_VER - MSC_MAJOR * 100;
    const int MSC_BUILD = _MSC_FULL_VER % 100000;

    /* [fkelava 13/11/26 15:35]
     * https://learn.microsoft.com/en-us/cpp/porting/binary-compat-2015-2017?view=msvc-170
     * > The Redistributable your app uses has a similar binary-compatibility restriction. When you mix binaries built by different
     * > supported versions of the build tools, the Redistributable version must be at least as new as the latest build tools used by any app component.
     *
     * https://learn.microsoft.com/en-us/cpp/overview/compiler-versions?view=msvc-170#visual-studio-2026-and-later
     * > The MSVC build tools that ship with Visual Studio 2026 and later start at version 14.50, and _MSC_VER starts at 1950.
     */

    bool ok = val_installed == 1
           && val_major     >= (MSC_MAJOR - 5)
           && val_minor     >=  MSC_MINOR
           && val_bld       >=  MSC_BUILD;

    return ok
        ? SUCCESS
        : FAILURE;
}

FH_CHECK_RESULT setup_check_nethost(
    FH_CHECK_TYPE type
) {
    /* [fkelava 12/11/26 17:43]
     * `hostfxr` does reliable .NET probing, but regrettably assumes that the caller's architecture is also the
     * -target- architecture. So our 32-bit setup cannot probe for a 64-bit runtime, and vice versa, in the ordinary way.
     *
     * What then? Improvisation. The install location for globally installed runtimes is stored in the registry. We only
     * consider such runtimes valid, so we feed said location to `hostfxr` to put it on the right trail.
     *
     * See https://github.com/dotnet/runtime/blob/main/src/native/corehost/hostmisc/pal.windows.c.
     */
    if (!setup_check_hostfxr())
        return FAILURE;

    LPCWSTR key_name;
    if      (type == X86) key_name = L"SOFTWARE\\dotnet\\Setup\\InstalledVersions\\x86";
    else if (type == X64) key_name = L"SOFTWARE\\dotnet\\Setup\\InstalledVersions\\x64";
    else return INTERNAL_ERROR;

    /* [fkelava 12/11/26 17:43]
     * For some reason `InstallLocation` is _only_ available in WOW6432Node. This is apparently intentional, v.
     * https://github.com/dotnet/runtime/blob/10a7b5e3ee5b7c8b75c03b23dc4e2a8db6a02b0e/src/native/corehost/hostmisc/pal.windows.c#L405.
     */
    HKEY    key;
    LSTATUS ret = RegOpenKeyExW(
        HKEY_LOCAL_MACHINE,
        key_name,
        0,
        KEY_READ | KEY_WOW64_32KEY,
        &key
    );

    if (ret != ERROR_SUCCESS) {
        fwprintf_s(stderr, L"[!] RegOpenKeyExW() failed with code 0x%X.\n", ret);
        return INTERNAL_ERROR;
    }

    wchar_t path_dotnet_root  [MAX_PATH] = { 0 };
    wchar_t path_fh_dir       [MAX_PATH] = { 0 };
    wchar_t path_runtimeconfig[MAX_PATH] = { 0 };

    DWORD reg_type_sz = MAX_PATH;
    DWORD reg_flags   = RRF_RT_REG_SZ;

    if (RegGetValueW(key, nullptr, L"InstallLocation", reg_flags, nullptr, &path_dotnet_root, &reg_type_sz) != ERROR_SUCCESS) {
        fwprintf_s(stderr, L"[!] RegGetValueW() failed with code 0x%X.\n", ret);
        return INTERNAL_ERROR;
    }

    LPCWSTR rtcfg_name;
    if      (type == X86) rtcfg_name = L"\\fhr.runtimeconfig.json";      // Or anything else known to be x86 only.
    else if (type == X64) rtcfg_name = L"\\fhmodmgr.runtimeconfig.json"; // Or anything else known to be x64 only.
    else return INTERNAL_ERROR;

    DWORD path_fh_dir_size = GetModuleFileNameW(
        NULL,
        path_fh_dir,
        sizeof(path_fh_dir) / sizeof(wchar_t)
    );

    if (path_fh_dir_size == 0) {
        fwprintf_s(stderr, L"[!] GetModuleFileNameW() failed with code 0x%X.\n", GetLastError());
        return INTERNAL_ERROR;
    }

    HRESULT hr = PathCchRemoveFileSpec(path_fh_dir, MAX_PATH);
    if (hr != S_OK) {
        fwprintf_s(stderr, L"PathCchRemoveFileSpec() failed for path %s, error code: %X\n", path_fh_dir, hr);
        return INTERNAL_ERROR;
    }

    if (FAILED(StringCchCatW(path_runtimeconfig, MAX_PATH, path_fh_dir)) ||
        FAILED(StringCchCatW(path_runtimeconfig, MAX_PATH, rtcfg_name))
    ) {
        fwprintf_s(stderr, L"[!] StringCchCatW() failed.\n");
        return INTERNAL_ERROR;
    }

    hostfxr_initialize_parameters hostfxr_params = { };
    hostfxr_params.dotnet_root = path_dotnet_root;

    int rc = g_fnptr_hostfxr_resolve(
        path_runtimeconfig,
        &hostfxr_params,
        &setup_hostfxr_resolve_cb,
        nullptr
    );

    if (rc != 0) {
        fwprintf_s(stderr, L"hostfxr: resolve_frameworks_for_runtime_config() failed\n");
        return FAILURE;
    }

    return g_nethost_pending_check_result;
}

FH_CHECK_RESULT setup_check_gamedir(
    const wchar_t* ptr_path
) {
    wchar_t path_ffx [MAX_PATH] = { 0 };
    wchar_t path_ffx2[MAX_PATH] = { 0 };
    wchar_t path_vbf [MAX_PATH] = { 0 };
    wchar_t path_vbf2[MAX_PATH] = { 0 };

    if (FAILED(StringCchCatW(path_ffx,  MAX_PATH, ptr_path                )) ||
        FAILED(StringCchCatW(path_ffx2, MAX_PATH, ptr_path                )) ||
        FAILED(StringCchCatW(path_vbf,  MAX_PATH, ptr_path                )) ||
        FAILED(StringCchCatW(path_vbf2, MAX_PATH, ptr_path                )) ||
        FAILED(StringCchCatW(path_ffx,  MAX_PATH, L"\\FFX.exe"            )) ||
        FAILED(StringCchCatW(path_ffx2, MAX_PATH, L"\\FFX-2.exe"          )) ||
        FAILED(StringCchCatW(path_vbf,  MAX_PATH, L"\\data\\FFX_Data.vbf" )) ||
        FAILED(StringCchCatW(path_vbf2, MAX_PATH, L"\\data\\FFX2_Data.vbf"))
    ) {
        fwprintf_s(stderr, L"[!] Failed to prepare target names.\n");
        return INTERNAL_ERROR;
    }

    DWORD attr_ffx  = GetFileAttributesW(path_ffx );
    DWORD attr_ffx2 = GetFileAttributesW(path_ffx2);
    DWORD attr_vbf  = GetFileAttributesW(path_vbf );
    DWORD attr_vbf2 = GetFileAttributesW(path_vbf2);

    if ((attr_ffx  == INVALID_FILE_ATTRIBUTES || attr_ffx  & FILE_ATTRIBUTE_DIRECTORY) ||
        (attr_ffx2 == INVALID_FILE_ATTRIBUTES || attr_ffx2 & FILE_ATTRIBUTE_DIRECTORY)
    ) {
        return MISSING_BIN;
    }

    if ((attr_vbf  == INVALID_FILE_ATTRIBUTES || attr_vbf  & FILE_ATTRIBUTE_DIRECTORY) ||
        (attr_vbf2 == INVALID_FILE_ATTRIBUTES || attr_vbf2 & FILE_ATTRIBUTE_DIRECTORY)
    ) {
        return MISSING_VBF;
    }

    MSIFILEHASHINFO hash_info = { };
    hash_info.dwFileHashInfoSize = sizeof(MSIFILEHASHINFO);

    UINT hash_rc = MsiGetFileHashW(path_ffx, 0, &hash_info);

    if (hash_rc != ERROR_SUCCESS) {
        fwprintf_s(stderr, L"[!] MsiGetFileHashW(FFX.exe) failed with code 0x%X.\n", hash_rc);
        return INTERNAL_ERROR;
    }

    if (hash_info.dwData[0] != 0x67239580 ||
        hash_info.dwData[1] != 0xA48DCCE2 ||
        hash_info.dwData[2] != 0xD9DFAFCB ||
        hash_info.dwData[3] != 0xB2ED8427
    ) {
        return INVALID_BIN;
    }

    hash_rc = MsiGetFileHashW(path_ffx2, 0, &hash_info);

    if (hash_rc != ERROR_SUCCESS) {
        fwprintf_s(stderr, L"[!] MsiGetFileHashW(FFX-2.exe) failed with code 0x%X.\n", hash_rc);
        return INTERNAL_ERROR;
    }

    if (hash_info.dwData[0] != 0xF2059BB3 ||
        hash_info.dwData[1] != 0xC780DCA9 ||
        hash_info.dwData[2] != 0x49F12153 ||
        hash_info.dwData[3] != 0xFB9E85E1
    ) {
        return INVALID_BIN;
    }

    if (!setup_create_links(path_ffx, path_ffx2))
        return INTERNAL_ERROR;

    return SUCCESS;
}
