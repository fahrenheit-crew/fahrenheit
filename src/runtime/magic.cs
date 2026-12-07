// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime;

/* [fkelava 11/02/26 04:19]
 * The Stage 0 launcher/debugger informs Fahrenheit of DLL loads to and unloads from the process.
 * This is used to automatically evict hooks in unloaded DLLs. However, for use in development
 * and for compatibility reasons, this can be disabled through the `--extdbg` switch.
 *
 * If it is in effect, magic hooking becomes impossible. This module is a fallback for that case.
 * Hooking non-magic DLLs that get evicted is still unsafe in `--extdbg` mode.
 */

/// <summary>
///     Intercepts magic (un)loads when external debugging is engaged.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public sealed class FhMagicCallbackModule : FhModule {

    /* [fkelava 06/12/26 23:47]
     * X-2 uses two globals instead of four, where one (depending on context) conveys the purpose a pair does in X.
     *
     * These are not published in Core because they are easy to misuse, and aren't always valid.
     */

    private static int currentMagicId    => FhUtil.get_at<int>(FhUtil.select(0x864CA0, 0x96E400, 0x96E400));
    private static int toBeDeleteMagicId => FhUtil.get_at<int>(FhUtil.select(0x864CA8, 0x96E400, 0x96E400));
    private static int currentHandle     => FhUtil.get_at<int>(FhUtil.select(0x864CAC, 0x96E404, 0x96E404));
    private static int toBeDeleteHandle  => FhUtil.get_at<int>(FhUtil.select(0x864CB0, 0x96E404, 0x96E404));

    public FhMagicCallbackModule() { }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        return FhCall.onMagicDLLLoaded.hook(this, h_magic_load)
            && FhCall.MagicFile_Unload.hook(this, h_magic_unload);
    }

    [UnmanagedCallConv(CallConvs = [ typeof(CallConvCdecl) ] )]
    private int h_magic_load(HMODULE handle_magic) {
        int rv = FhCall.onMagicDLLLoaded.chain_from(h_magic_load).fnptr!(handle_magic);

        // Stage 0 will handle it, or the operation failed.
        if (!FhEnvironment.ExtDebug || rv == 0)
            return rv;

        /* [fkelava 06/12/26 21:46]
         * Using a size of zero makes FhCallLocation do the size computation.
         */

        FhCallLocation.module_load(currentHandle, 0, $"magic_{currentMagicId:D4}.dll");
        return rv;
    }

    [UnmanagedCallConv(CallConvs = [ typeof(CallConvCdecl) ] )]
    private int h_magic_unload() {
        nint ptr_magic_base = toBeDeleteHandle;

        int rv = FhCall.MagicFile_Unload.chain_from(h_magic_unload).fnptr!();

        // Stage 0 will handle it, or the operation failed.
        if (!FhEnvironment.ExtDebug || rv == 0)
            return rv;

        FhCallLocation.module_unload(ptr_magic_base);
        return rv;
    }

}
