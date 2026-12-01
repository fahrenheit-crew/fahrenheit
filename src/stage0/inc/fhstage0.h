// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

#pragma once

// Stage 1 Debug Link
#include <fhstage1.h>

// Win32
#define WIN32_LEAN_AND_MEAN // Exclude rarely-used stuff from Windows headers
#define MAX_SYM_NAME 2000   // From <dbghelp.h>, to avoid including the whole header.

#include <windows.h>

#ifdef __cplusplus
extern "C"
{
#endif

// Determines the type of a given stack frame.
typedef enum {
    FRAME_NATIVE  = 0,
    FRAME_MANAGED = 1
} S0_FRAME_TYPE;

// Describes a unique stack frame.
typedef struct {
    S0_FRAME_TYPE frame_type;               // The frame's type; native or managed.
    wchar_t       frame_name[MAX_SYM_NAME]; // The frame's name/symbol.
} S0_FRAME_DATA;

// Prepares the necessary DLL paths for CLR debugging.
bool s0_dbg_cor_init(
    LPVOID ptr_coreclr, // The pointer to the image base of the `coreclr.dll` for this session.
    LPWSTR path_coreclr // The full path to `coreclr.dll` for this session.
);

// Performs a managed stack walk, gathering any available symbols.
HRESULT s0_dbg_cor_stack_walk(
    HANDLE h_process, // A handle to the process the fault occurred in.
    DWORD  id_thread  // The ID of the faulting thread in the process that encountered an exception.
);

// Initializes the debug link with Stage 1.
bool s0_dbg_link_init();

// Sends a message through the debug link.
void s0_dbg_link_send(
    FH_DBG_MSG msg // The message to send.
);

// The main loop of the debugger. Handles incoming debug events.
void s0_dbg_w32_main();

#ifdef __cplusplus
}
#endif // __cplusplus
