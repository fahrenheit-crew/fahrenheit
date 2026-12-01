// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

#ifndef HAVE_FHSETUP_H
#define HAVE_FHSETUP_H

#define WIN32_LEAN_AND_MEAN // Exclude rarely-used stuff from Windows headers

#ifdef __cplusplus
extern "C"
{
#endif

// The possible types of redistributable checks.
typedef enum _FH_CHECK_TYPE {
    X86 = 1,
    X64 = 2,
} FH_CHECK_TYPE;

// The possible results of a system check function.
typedef enum _FH_CHECK_RESULT {
    SUCCESS        =  1, // The check was successful.
    FAILURE        =  2, // The check failed. The requisite object is not present.
    MISSING_BIN    =  3, // Either game binary is missing.
    INVALID_BIN    =  4, // Either game binary is invalid.
    MISSING_VBF    =  5, // Either VBF archive is missing.
    INTERNAL_ERROR = -1, // An internal error occurred.
} FH_CHECK_RESULT;

// Displays the setup user interface.
void setup_ui_main();

// Rescans all dependencies.
void setup_check_all();

// Determines whether the specified VC Redistributable is installed on this system.
FH_CHECK_RESULT setup_check_vcredist(
    FH_CHECK_TYPE type // [in] The type of VC++ redistributable to query.
);

// Determines whether the specified .NET Runtime is installed on this system.
FH_CHECK_RESULT setup_check_nethost (
    FH_CHECK_TYPE type // [in] The type of .NET runtime to query.
);

// Determines whether a given directory is a valid game directory.
FH_CHECK_RESULT setup_check_gamedir (
    const wchar_t* ptr_path // [in] An absolute path to a user-supplied directory to check.
);

#ifdef __cplusplus
}
#endif // __cplusplus

#endif // HAVE_FHSETUP_H
