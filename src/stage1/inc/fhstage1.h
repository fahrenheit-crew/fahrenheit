// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

#ifndef HAVE_FHSTAGE1_H
#define HAVE_FHSTAGE1_H

#ifdef __cplusplus
extern "C"
{
#endif

// The possible types of a Debug Link message.
typedef enum _FH_DBG_MSG_TYPE {
    MSG_LOAD   = 1,
    MSG_UNLOAD = 2
} FH_DBG_MSG_TYPE;

// A structure describing a loaded module.
typedef struct _FH_DBG_MOD_LOAD {
    void*         module_base;      // The module's base address.
    unsigned long module_size;      // The module's size.
    wchar_t       module_name[260]; // The module's name.
} FH_DBG_MOD_LOAD;

// A structure describing an unloaded module.
typedef struct _FH_DBG_MOD_UNLOAD {
    void* module_base; // The module's base address.
} FH_DBG_MOD_UNLOAD;

// A Debug Link message. Describes an event transpiring in the process.
typedef struct _FH_DBG_MSG {
    FH_DBG_MSG_TYPE type; // The type of message being sent. Controls which 'data' fields are safe to use.
    union {
        FH_DBG_MOD_LOAD   mod_load;   // Data about a newly loaded module, if 'type' is MSG_LOAD.
        FH_DBG_MOD_UNLOAD mod_unload; // Data about a newly unloaded module, if 'type' is MSG_UNLOAD.
    } data;
} FH_DBG_MSG;

typedef void (__stdcall* fn_s1_load)   (FH_DBG_MOD_LOAD*   ptr_data_load);
typedef void (__stdcall* fn_s1_unload) (FH_DBG_MOD_UNLOAD* ptr_data_unload);

void s1_dbg_link_set_load_cb  (fn_s1_load   fnptr_cb);
void s1_dbg_link_set_unload_cb(fn_s1_unload fnptr_cb);

#define FH_DBG_LINK_NAME L"\\\\.\\pipe\\fahrenheit-crew.fahrenheit.DBG_LINK"

#ifdef __cplusplus
}
#endif // __cplusplus

#endif // HAVE_FHSTAGE1_H
