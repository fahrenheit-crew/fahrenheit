// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime;

/* [fkelava 11/02/26 04:19]
 * Some assets from the original PS2 release are loaded using special PS2 'CD' semantics, in which
 * files are addressed by a numeric ID which indexes into tables that describe the CD's layout and
 * file attributes such as their name, size, and sector location.
 *
 * See:
 * - ffx_ps2\ffx\proj\prog\cdidx\${REGION}\cdrom.mdg
 * - ffx_ps2\ffx\proj\battle\jp\cddata\cdrom.fnd
 * - ffx_ps2\ffx\proj\prog\cdidx\jp\sizetbl.vita.bin
 *
 * When the game loads such asset, it will allocate a buffer according to the file's size in these tables.
 * The EFL will intercept and replace the file; if the size differs from the original, the game will crash.
 *
 * Manually fixed-up size tables are not acceptable if mods want to coexist.
 * This module forces the game to query the size from disk, enabling proper co-existence.
 */

[StructLayout(LayoutKind.Explicit, Size = 0x94)]
internal struct Cd {
    [FieldOffset(0x20)] public int mdg_index;
    [FieldOffset(0x24)] public int module;
}

/// <summary>
///     Performs certain overrides on the game's 'CD' reading emulation
///     to allow for modified files to be properly loaded.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public unsafe sealed class FhCdInterfaceModule : FhModule {

    private readonly Cd* _ptr_cd;

    public FhCdInterfaceModule() {
        _ptr_cd = (Cd*)(FhEnvironment.BaseAddr + FhUtil.select(0x1F10C40, 0x16C9080, 0x16C9080));
    }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        return FhCall.CDfileSize_PC     .hook(this, h_fsize_pc)
            && FhCall.check_ex_file_size.hook(this, h_fsize_chk);
    }

    /* [fkelava 27/01/26 17:14]
     * We shorten this function compared to the base game.
     *
     * In `check_ex_file_size`:
     * > if (DAT_01128ab8 == 0) {
     * >     return 0;
     * > }
     *
     * In `CdEnvInit`:
     * > DAT_01128ab8 = hdd_install_check(DAT_01128ae4);
     *
     * In `hdd_install_check`:
     * > dbgPrintf("ffx_hddmode=%d  hdd_tbl_cnt=%d\n",(int)ffx_hddmode,hdd_tbl_cnt);
     * > return hdd_tbl_cnt;
     *
     * `hdd_tbl_cnt` is always zero, hence `check_ex_file_size` always returns zero.
     */

    [UnmanagedCallConv(CallConvs = [ typeof(CallConvCdecl) ] )]
    private nint h_fsize_chk(int arg1, int arg2) {
        return 0;
    }

    /* [fkelava 27/01/26 19:04]
     * See `CDfileSize_PC`. If `GetCD()->module` is not 0xE, 0x10, 0x1A, 0x1C-0x1F, 0x20-0x22, or 0x28-0x29,
     * execution goes to `CDfileSize_CD_EX`. It looks up the fixed values in `sizetbl.vita.bin`.
     *
     * Our goal is to force execution to fall through to `sceOpen`/`sceFileSize`. These are hooked by EFL to
     * return users' modded files on disk. The resulting FS I/O returns the correct size of the modded file.
     *
     * So we force `GetCD()->module` to zero and restore it after the function call.
     */

    [UnmanagedCallConv(CallConvs = [ typeof(CallConvCdecl) ] )]
    private nint h_fsize_pc(int arg1) {
        int original_module = _ptr_cd->module;

        _ptr_cd->module = 0;
        nint rv = FhCall.CDfileSize_PC.chain_from(h_fsize_pc).fnptr!(arg1);

        _ptr_cd->module = original_module;
        return rv;
    }
}
