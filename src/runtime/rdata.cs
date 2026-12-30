// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime;

/* [fkelava 11/02/26 04:19]
 * In the more modern versions of the remaster, Square wisely normalized the stream prefix to `/`
 * instead of `../../..` - we apply the same fix to the Steam version.
 *
 * While we can intercept anything that even vaguely passes through a path normalizer (see `fileloader.cs`
 * for several examples where we add missing normalization), the game also has hardcoded constant strings
 * with `../../..` prefixes all over `.{r}data` that it also never normalizes.
 *
 * We must rewrite them at boot. We temporarily change the memory protection mode for this.
 */

/// <summary>
///     Rewrites buggy constants at boot time to avoid various issues.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
[SupportedOSPlatform("windows5.1.2600")]
public sealed class FhDataFixModule : FhModule {

    private enum FhDataStringType {
        ASCII = 1,
        UTF8  = 2,
    }

    public FhDataFixModule() { }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        if (FhGlobal.game_id is FhGameId.FFX) _fix_ffx();
        else                                  _fix_ffx2();

        return true;
    }

    /// <summary>
    ///     Rewrites a string in `.rdata`, changing memory protection temporarily.
    /// </summary>
    /// <param name="offset">The offset from image base at which to rewrite.</param>
    /// <param name="size">The size of the area to rewrite.</param>
    /// <param name="type">The type of string at the target address.</param>
    /// <param name="replacement">The string to replace the existing entry with.</param>
    private static unsafe void _rewrite_rdata_str(
        nint               offset,
        uint               size,
        FhDataStringType   type,
        ReadOnlySpan<char> replacement
    ) {
        byte*      ptr  = FhUtil.ptr_at<byte>(offset);
        Span<byte> dest = new(ptr, int.CreateChecked(size));

        using FhVirtualProtectScope<byte> scope = new(
            ptr,
            size,
            PAGE.PAGE_READWRITE
        );

        dest.Clear();

        int _ = type switch {
            FhDataStringType.ASCII => Encoding.ASCII.GetBytes(replacement, dest),
            FhDataStringType.UTF8  => Encoding.UTF8 .GetBytes(replacement, dest),
            _                      => throw new ArgumentException("Invalid `.rdata` fix type.", nameof(type))
        };
    }

    /// <summary>
    ///     Rewrites a string in `.data`.
    /// </summary>
    /// <param name="offset">The offset from image base at which to rewrite.</param>
    /// <param name="size">The size of the area to rewrite.</param>
    /// <param name="type">The type of string at the target address.</param>
    /// <param name="replacement">The string to replace the existing entry with.</param>
    private static unsafe void _rewrite_data_str(
        nint               offset,
        uint               size,
        FhDataStringType   type,
        ReadOnlySpan<char> replacement
    ) {
        byte*      ptr  = FhUtil.ptr_at<byte>(offset);
        Span<byte> dest = new(ptr, int.CreateChecked(size));

        dest.Clear();

        int _ = type switch {
            FhDataStringType.ASCII => Encoding.ASCII.GetBytes(replacement, dest),
            FhDataStringType.UTF8  => Encoding.UTF8 .GetBytes(replacement, dest),
            _                      => throw new ArgumentException("Invalid `.data` fix type.", nameof(type))
        };
    }

    /// <summary>
    ///     Rewrites a portion of `.data`.
    /// </summary>
    /// <param name="offset">The offset from image base at which to rewrite.</param>
    /// <param name="size">The size of the area to rewrite.</param>
    /// <param name="replacement">The data to replace the former contents of that address with.</param>
    private static unsafe void _rewrite_text(
        nint               offset,
        uint               size,
        ReadOnlySpan<byte> replacement
    ) {
        byte*      ptr  = FhUtil.ptr_at<byte>(offset);
        Span<byte> dest = new(ptr, int.CreateChecked(size));

        using FhVirtualProtectScope<byte> scope = new(
            ptr,
            size,
            PAGE.PAGE_READWRITE
        );

        replacement.CopyTo(dest);
    }

    /// <summary>
    ///     Fixes broken data constants in FF X.
    /// </summary>
    private static void _fix_ffx() {
        _rewrite_text(0x22415B, 0x03, [ 0x83, 0xFB, 0x00 ]); // 0062415b | CMP EBX, 0x12 -> CMP EBX, 0x00

        _rewrite_rdata_str(0x744D60, 0x0C, FhDataStringType.ASCII, "/");
        _rewrite_rdata_str(0x744D6C, 0x0C, FhDataStringType.ASCII, "/");
        _rewrite_rdata_str(0x8446A0, 0x80, FhDataStringType.ASCII, "/ffx_ps2/ffx/proj/map/masaki/camtest");
        _rewrite_rdata_str(0x8447A0, 0x28, FhDataStringType.ASCII, "/ffx_ps2/ffx/proj/map/masaki/");
        _rewrite_rdata_str(0x8447C8, 0x28, FhDataStringType.ASCII, "/ffx_ps2/ffx/proj/map/masaki/");
    }

    /// <summary>
    ///     Fixes broken data constants in FF X-2.
    /// </summary>
    private static void _fix_ffx2() {
        _rewrite_text(0x6B3A8B, 0x03, [ 0x83, 0xFB, 0x00 ]); // 00ab3a8b | CMP EBX, 0x12 -> CMP EBX, 0x00

        _rewrite_rdata_str(0x828918, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/magic/magic_0426/tex/GL/13760_19_0_0_512_128.dds.phyre");
        _rewrite_rdata_str(0x828978, 0x5C, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/magic/magic_0427/tex/GL/13760_19_0_0_512_512.dds.phyre");
        _rewrite_rdata_str(0x82DE08, 0x0C, FhDataStringType.ASCII, "/");
        _rewrite_rdata_str(0x82DE14, 0x0C, FhDataStringType.ASCII, "/");
        _rewrite_rdata_str(0x82E938, 0x30, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/LocKit/");
        _rewrite_rdata_str(0x82FF98, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/13504_19_0_0_128_128.dds.phyre");
        _rewrite_rdata_str(0x82FFF8, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/menu_black_maincommand.dds.phyre");
        _rewrite_rdata_str(0x830050, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/model/tex/D3D11/13696_19_0_0_128_128.dds.phyre");
        _rewrite_rdata_str(0x8300B0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/map/dream/fp/tex/D3D11/dirt01.dds.phyre");
        _rewrite_rdata_str(0x830100, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/map/dream/fp/tex/D3D11/dirt02.dds.phyre");
        _rewrite_rdata_str(0x830150, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/map/dream/fp/tex/D3D11/dirt03.dds.phyre");
        _rewrite_rdata_str(0x8301A0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/map/dream/fp/tex/D3D11/Noise.dds.phyre");
        _rewrite_rdata_str(0x8301F0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/map/dream/fp/tex/D3D11/Vignette.dds.phyre");
        _rewrite_rdata_str(0x8303B0, 0x3C, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_dressup/GL/");

        _rewrite_rdata_str(0x832EF0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld01.dds.phyre");
        _rewrite_rdata_str(0x832F40, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld02.dds.phyre");
        _rewrite_rdata_str(0x832F90, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld03.dds.phyre");
        _rewrite_rdata_str(0x832FE0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld04.dds.phyre");
        _rewrite_rdata_str(0x833030, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld05.dds.phyre");
        _rewrite_rdata_str(0x833080, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld06.dds.phyre");
        _rewrite_rdata_str(0x8330D0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld07.dds.phyre");
        _rewrite_rdata_str(0x833120, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld08.dds.phyre");
        _rewrite_rdata_str(0x833170, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld09.dds.phyre");
        _rewrite_rdata_str(0x8331C0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld10.dds.phyre");
        _rewrite_rdata_str(0x833210, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld11.dds.phyre");
        _rewrite_rdata_str(0x833260, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld12.dds.phyre");
        _rewrite_rdata_str(0x8332B0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld13.dds.phyre");
        _rewrite_rdata_str(0x833300, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld14.dds.phyre");
        _rewrite_rdata_str(0x833350, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld15.dds.phyre");
        _rewrite_rdata_str(0x8333A0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld16.dds.phyre");
        _rewrite_rdata_str(0x8333F0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld17.dds.phyre");
        _rewrite_rdata_str(0x833440, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld18.dds.phyre");
        _rewrite_rdata_str(0x833490, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld19.dds.phyre");
        _rewrite_rdata_str(0x8334E0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld20.dds.phyre");
        _rewrite_rdata_str(0x833530, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld21.dds.phyre");
        _rewrite_rdata_str(0x833580, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld22.dds.phyre");
        _rewrite_rdata_str(0x8335D0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld23.dds.phyre");
        _rewrite_rdata_str(0x833620, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld24.dds.phyre");
        _rewrite_rdata_str(0x833670, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld25.dds.phyre");
        _rewrite_rdata_str(0x8336C0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld26.dds.phyre");
        _rewrite_rdata_str(0x833710, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld27.dds.phyre");
        _rewrite_rdata_str(0x833760, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld28.dds.phyre");
        _rewrite_rdata_str(0x8337B0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld29.dds.phyre");
        _rewrite_rdata_str(0x833800, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld30.dds.phyre");
        _rewrite_rdata_str(0x833850, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld31.dds.phyre");
        _rewrite_rdata_str(0x8338A0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld32.dds.phyre");
        _rewrite_rdata_str(0x8338F0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld33.dds.phyre");
        _rewrite_rdata_str(0x833940, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld34.dds.phyre");
        _rewrite_rdata_str(0x833990, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld35.dds.phyre");
        _rewrite_rdata_str(0x8339E0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld36.dds.phyre");
        _rewrite_rdata_str(0x833A30, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld37.dds.phyre");
        _rewrite_rdata_str(0x833A80, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld38.dds.phyre");
        _rewrite_rdata_str(0x833AD0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld39.dds.phyre");
        _rewrite_rdata_str(0x833B20, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/ld40.dds.phyre");
        _rewrite_rdata_str(0x833B70, 0x53, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/loadingbg.dds.phyre");
        _rewrite_rdata_str(0x833BC8, 0x5C, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/loadingScreenAssets/D3D11/LoadingScreenShader.fx.phyre");

        _rewrite_rdata_str(0x83DE6C, 0x18, FhDataStringType.ASCII, "/FFX-2_Data/");

        _rewrite_rdata_str(0x842E28, 0x40, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/");
        _rewrite_rdata_str(0x842E68, 0x40, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_earth/tex/D3D11/");
        _rewrite_rdata_str(0x842EA8, 0x44, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_mahojin/tex/D3D11/");
        _rewrite_rdata_str(0x842F68, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_dressup/D3D11/normal.dds.phyre");
        _rewrite_rdata_str(0x848648, 0x44, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/event/obj/%s/tex/TexList.txt");
        _rewrite_rdata_str(0x84B218, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B268, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B2B8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B308, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B358, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_us/base_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B3A8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_us/base_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B3F8, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_us/base_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B450, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_us/base_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B4A8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/base_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B4F8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/base_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B548, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_cn/base_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B598, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_cn/base_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B5E8, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/base_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B640, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/base_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B698, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_cn/base_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B6F0, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_cn/base_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B748, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/base_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B798, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/base_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B7E8, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/base_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B840, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/base_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B898, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B8E8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B938, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84B988, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84B9D8, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/newkit_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84BA30, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/newkit_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84BA88, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_cn/newkit_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84BAE0, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_cn/newkit_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84BB38, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/newkit_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84BB90, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_ch/newkit_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84BBE8, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/newkit_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84BC40, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/newkit_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84BC98, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/newkit_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84BCF0, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu_kr/newkit_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_rdata_str(0x84BD48, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/subfont/D3D11/font_0_0.dds.phyre");
        _rewrite_rdata_str(0x84BD98, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/subfont/D3D11/font_0_1.dds.phyre");
        _rewrite_rdata_str(0x84BDE8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/subfont/D3D11/shadow_0_0.dds.phyre");
        _rewrite_rdata_str(0x84BE38, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/subfont/D3D11/shadow_0_1.dds.phyre");

        _rewrite_rdata_str(0x84BFB8, 0x28, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/");
        _rewrite_rdata_str(0x84C6A0, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/b_menu1.dds.phyre");
        _rewrite_rdata_str(0x84C6E8, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/b_menu2.dds.phyre");
        _rewrite_rdata_str(0x84C730, 0x44, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/freetex.dds.phyre");
        _rewrite_rdata_str(0x84C774, 0x44, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/bg.dds.phyre");
        _rewrite_rdata_str(0x84C7B8, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/menuback.dds.phyre");
        _rewrite_rdata_str(0x84C800, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/12032_19_0_0_256_256.dds.phyre");
        _rewrite_rdata_str(0x84C860, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/bk_blue.dds.phyre");
        _rewrite_rdata_str(0x84C8A8, 0x40, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/x2_bg.dds.phyre");
        _rewrite_rdata_str(0x84C8E8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_dressup/D3D11/r00_new.dds.phyre");
        _rewrite_rdata_str(0x84C938, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/menu_title.dds.phyre");
        _rewrite_rdata_str(0x84C980, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/texture.dds.phyre");
        _rewrite_rdata_str(0x84C9C8, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/black0.dds.phyre");
        _rewrite_rdata_str(0x84CA18, 0x40, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/UV.dds.phyre");
        _rewrite_rdata_str(0x84CA58, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_mahojin/tex/D3D11/14336_19_0_0_512_512.dds.phyre");
        _rewrite_rdata_str(0x84CAB8, 0x40, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/btn.dds.phyre");
        _rewrite_rdata_str(0x84CAF8, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/window.dds.phyre");
        _rewrite_rdata_str(0x84CB40, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/15680_19_0_0_256_128.dds.phyre");
        _rewrite_rdata_str(0x84CBA0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/lm_load.dds.phyre");
        _rewrite_rdata_str(0x84CBF0, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/nowloading.dds.phyre");
        _rewrite_rdata_str(0x84CC40, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/16128_19_0_0_256_128.dds.phyre");
        _rewrite_rdata_str(0x84CCA0, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/15872_19_0_0_256_256.dds.phyre");
        _rewrite_rdata_str(0x84CD00, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/15808_19_0_0_128_128.dds.phyre");
        _rewrite_rdata_str(0x84CD60, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/Resultpage.dds.phyre");
        _rewrite_rdata_str(0x84CDA8, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/CloudSaveTEX/D3D11/CloudSave_bg_NEA.dds.phyre");
        _rewrite_rdata_str(0x84CE00, 0x60, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/CloudSaveTEX/D3D11/CloudSave_bg_LM_NEA.dds.phyre");
        _rewrite_rdata_str(0x84CE60, 0x50, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/CloudSaveTEX/D3D11/loading.dds.phyre");
        _rewrite_rdata_str(0x84CEB0, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/CloudSaveTEX/D3D11/PopWindow.dds.phyre");
        _rewrite_rdata_str(0x84CF08, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/CloudSaveTEX/D3D11/Texture_NEA.dds.phyre");
        _rewrite_rdata_str(0x84CF60, 0x58, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/CloudSaveTEX/D3D11/loading_chocobo.dds.phyre");

        /* [fkelava 11/12/26 13:23]
         * The following addresses are in `.data` segment and thus writable without call to VirtualProtect.
         */
        _rewrite_data_str(0x92A8D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/15872_19_0_0_256_256.dds.phyre");
        _rewrite_data_str(0x92A9D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/13184_19_0_0_128_128.dds.phyre");
        _rewrite_data_str(0x92AAD8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/13216_19_0_0_128_64.dds.phyre");
        _rewrite_data_str(0x92ABD8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/13248_19_0_0_128_64.dds.phyre");
        _rewrite_data_str(0x92ACD8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/16192_19_0_0_256_128.dds.phyre");
        _rewrite_data_str(0x92ADD8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/16128_19_0_0_256_128.dds.phyre");
        _rewrite_data_str(0x92AED8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/15808_19_0_0_128_128.dds.phyre");
        _rewrite_data_str(0x92AFD8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/shape/tex/D3D11/15680_19_0_0_256_128.dds.phyre");
        _rewrite_data_str(0x92B0D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/freetex.dds.phyre");
        _rewrite_data_str(0x92B1D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_data_str(0x92B2D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_data_str(0x92B3D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_data_str(0x92B4D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_data_str(0x92B5D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/b_menu1.dds.phyre");
        _rewrite_data_str(0x92B6D8, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/texture.dds.phyre");
        _rewrite_data_str(0x92BC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_data_str(0x92BD50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_data_str(0x92BE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_data_str(0x92BF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/base_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_data_str(0x92C050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/font_0_0.dds.phyre");
        _rewrite_data_str(0x92C150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/font_0_1.dds.phyre");
        _rewrite_data_str(0x92C250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/shadow_0_0.dds.phyre");
        _rewrite_data_str(0x92C350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/newkit_ftc/D3D11/shadow_0_1.dds.phyre");
        _rewrite_data_str(0x92C450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/13984_19_0_0_128_64.dds.phyre");
        _rewrite_data_str(0x92C550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/13952_19_0_0_128_64.dds.phyre");
        _rewrite_data_str(0x92C650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/12032_19_0_0_256_256.dds.phyre");
        _rewrite_data_str(0x92C750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/12288_19_0_0_256_256.dds.phyre");
        _rewrite_data_str(0x92C850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/12800_19_0_0_128_256.dds.phyre");
        _rewrite_data_str(0x92C950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/12928_19_0_0_256_64.dds.phyre");
        _rewrite_data_str(0x92CA50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/12544_19_0_0_256_256.dds.phyre");
        _rewrite_data_str(0x92CB50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_plate/tex/D3D11/black0.dds.phyre");
        _rewrite_data_str(0x92CC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_earth/tex/D3D11/13248_19_0_0_256_256.dds.phyre");
        _rewrite_data_str(0x92CD50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_earth/tex/D3D11/12992_19_0_0_256_256.dds.phyre");
        _rewrite_data_str(0x92CE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/b_menu1.dds.phyre");
        _rewrite_data_str(0x92CF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/b_menu2.dds.phyre");
        _rewrite_data_str(0x92D050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/freetex.dds.phyre");
        _rewrite_data_str(0x92D150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/x2_bg.dds.phyre");
        _rewrite_data_str(0x92D250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/menuback.dds.phyre");
        _rewrite_data_str(0x92D350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/bk_blue.dds.phyre");
        _rewrite_data_str(0x92D450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/guide_circle.dds.phyre");
        _rewrite_data_str(0x92D550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/bg.dds.phyre");
        _rewrite_data_str(0x92D650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/texture.dds.phyre");
        _rewrite_data_str(0x92D750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/menu_mahojin/tex/D3D11/14336_19_0_0_512_512.dds.phyre");
        _rewrite_data_str(0x92D850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/Resultpage.dds.phyre");
        _rewrite_data_str(0x92D950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/UV.dds.phyre");
        _rewrite_data_str(0x92DA50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/window.dds.phyre");
        _rewrite_data_str(0x92DB50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/menu_black_maincommand.dds.phyre");
        _rewrite_data_str(0x92DC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/model/tex/D3D11/13696_19_0_0_128_128.dds.phyre");
        _rewrite_data_str(0x92DD50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/keyboard_icon.dds.phyre");
        _rewrite_data_str(0x92DE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/pad_icon.dds.phyre");
        _rewrite_data_str(0x92DF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_000.dds.phyre");
        _rewrite_data_str(0x92E050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_001.dds.phyre");
        _rewrite_data_str(0x92E150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_002.dds.phyre");
        _rewrite_data_str(0x92E250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_003.dds.phyre");
        _rewrite_data_str(0x92E350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_004.dds.phyre");
        _rewrite_data_str(0x92E450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_005.dds.phyre");
        _rewrite_data_str(0x92E550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_006.dds.phyre");
        _rewrite_data_str(0x92E650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_007.dds.phyre");
        _rewrite_data_str(0x92E750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_008.dds.phyre");
        _rewrite_data_str(0x92E850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_009.dds.phyre");
        _rewrite_data_str(0x92E950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_010.dds.phyre");
        _rewrite_data_str(0x92EA50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_011.dds.phyre");
        _rewrite_data_str(0x92EB50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_012.dds.phyre");
        _rewrite_data_str(0x92EC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_013.dds.phyre");
        _rewrite_data_str(0x92ED50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_014.dds.phyre");
        _rewrite_data_str(0x92EE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_015.dds.phyre");
        _rewrite_data_str(0x92EF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_016.dds.phyre");
        _rewrite_data_str(0x92F050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_017.dds.phyre");
        _rewrite_data_str(0x92F150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_018.dds.phyre");
        _rewrite_data_str(0x92F250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_019.dds.phyre");
        _rewrite_data_str(0x92F350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_020.dds.phyre");
        _rewrite_data_str(0x92F450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_021.dds.phyre");
        _rewrite_data_str(0x92F550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_022.dds.phyre");
        _rewrite_data_str(0x92F650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_023.dds.phyre");
        _rewrite_data_str(0x92F750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_024.dds.phyre");
        _rewrite_data_str(0x92F850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_025.dds.phyre");
        _rewrite_data_str(0x92F950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_026.dds.phyre");
        _rewrite_data_str(0x92FA50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_027.dds.phyre");
        _rewrite_data_str(0x92FB50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_028.dds.phyre");
        _rewrite_data_str(0x92FC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_029.dds.phyre");
        _rewrite_data_str(0x92FD50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_030.dds.phyre");
        _rewrite_data_str(0x92FE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_031.dds.phyre");
        _rewrite_data_str(0x92FF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_032.dds.phyre");
        _rewrite_data_str(0x930050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_033.dds.phyre");
        _rewrite_data_str(0x930150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_034.dds.phyre");
        _rewrite_data_str(0x930250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_035.dds.phyre");
        _rewrite_data_str(0x930350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_036.dds.phyre");
        _rewrite_data_str(0x930450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_037.dds.phyre");
        _rewrite_data_str(0x930550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_038.dds.phyre");
        _rewrite_data_str(0x930650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_039.dds.phyre");
        _rewrite_data_str(0x930750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_040.dds.phyre");
        _rewrite_data_str(0x930850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_041.dds.phyre");
        _rewrite_data_str(0x930950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_042.dds.phyre");
        _rewrite_data_str(0x930A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_043.dds.phyre");
        _rewrite_data_str(0x930B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_044.dds.phyre");
        _rewrite_data_str(0x930C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_045.dds.phyre");
        _rewrite_data_str(0x930D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_046.dds.phyre");
        _rewrite_data_str(0x930E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_047.dds.phyre");
        _rewrite_data_str(0x930F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_048.dds.phyre");
        _rewrite_data_str(0x931050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_049.dds.phyre");
        _rewrite_data_str(0x931150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_050.dds.phyre");
        _rewrite_data_str(0x931250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_051.dds.phyre");
        _rewrite_data_str(0x931350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_052.dds.phyre");
        _rewrite_data_str(0x931450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_053.dds.phyre");
        _rewrite_data_str(0x931550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_054.dds.phyre");
        _rewrite_data_str(0x931650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_055.dds.phyre");
        _rewrite_data_str(0x931750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_056.dds.phyre");
        _rewrite_data_str(0x931850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_057.dds.phyre");
        _rewrite_data_str(0x931950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_058.dds.phyre");
        _rewrite_data_str(0x931A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_059.dds.phyre");
        _rewrite_data_str(0x931B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_060.dds.phyre");
        _rewrite_data_str(0x931C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_061.dds.phyre");
        _rewrite_data_str(0x931D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_062.dds.phyre");
        _rewrite_data_str(0x931E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_063.dds.phyre");
        _rewrite_data_str(0x931F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_064.dds.phyre");
        _rewrite_data_str(0x932050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_065.dds.phyre");
        _rewrite_data_str(0x932150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_066.dds.phyre");
        _rewrite_data_str(0x932250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_067.dds.phyre");
        _rewrite_data_str(0x932350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_068.dds.phyre");
        _rewrite_data_str(0x932450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_069.dds.phyre");
        _rewrite_data_str(0x932550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_070.dds.phyre");
        _rewrite_data_str(0x932650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_071.dds.phyre");
        _rewrite_data_str(0x932750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_072.dds.phyre");
        _rewrite_data_str(0x932850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_073.dds.phyre");
        _rewrite_data_str(0x932950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_074.dds.phyre");
        _rewrite_data_str(0x932A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_075.dds.phyre");
        _rewrite_data_str(0x932B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_076.dds.phyre");
        _rewrite_data_str(0x932C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_077.dds.phyre");
        _rewrite_data_str(0x932D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_078.dds.phyre");
        _rewrite_data_str(0x932E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_079.dds.phyre");
        _rewrite_data_str(0x932F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_080.dds.phyre");
        _rewrite_data_str(0x933050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_081.dds.phyre");
        _rewrite_data_str(0x933150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_082.dds.phyre");
        _rewrite_data_str(0x933250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_083.dds.phyre");
        _rewrite_data_str(0x933350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_084.dds.phyre");
        _rewrite_data_str(0x933450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_085.dds.phyre");
        _rewrite_data_str(0x933550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_086.dds.phyre");
        _rewrite_data_str(0x933650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_087.dds.phyre");
        _rewrite_data_str(0x933750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_088.dds.phyre");
        _rewrite_data_str(0x933850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_089.dds.phyre");
        _rewrite_data_str(0x933950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_090.dds.phyre");
        _rewrite_data_str(0x933A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_091.dds.phyre");
        _rewrite_data_str(0x933B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_092.dds.phyre");
        _rewrite_data_str(0x933C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_093.dds.phyre");
        _rewrite_data_str(0x933D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_094.dds.phyre");
        _rewrite_data_str(0x933E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_095.dds.phyre");
        _rewrite_data_str(0x933F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_096.dds.phyre");
        _rewrite_data_str(0x934050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_097.dds.phyre");
        _rewrite_data_str(0x934150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_098.dds.phyre");
        _rewrite_data_str(0x934250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_099.dds.phyre");
        _rewrite_data_str(0x934350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_100.dds.phyre");
        _rewrite_data_str(0x934450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_101.dds.phyre");
        _rewrite_data_str(0x934550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_102.dds.phyre");
        _rewrite_data_str(0x934650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_103.dds.phyre");
        _rewrite_data_str(0x934750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_104.dds.phyre");
        _rewrite_data_str(0x934850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_105.dds.phyre");
        _rewrite_data_str(0x934950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_106.dds.phyre");
        _rewrite_data_str(0x934A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_107.dds.phyre");
        _rewrite_data_str(0x934B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_108.dds.phyre");
        _rewrite_data_str(0x934C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_109.dds.phyre");
        _rewrite_data_str(0x934D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_110.dds.phyre");
        _rewrite_data_str(0x934E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_111.dds.phyre");
        _rewrite_data_str(0x934F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_112.dds.phyre");
        _rewrite_data_str(0x935050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_113.dds.phyre");
        _rewrite_data_str(0x935150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_114.dds.phyre");
        _rewrite_data_str(0x935250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_115.dds.phyre");
        _rewrite_data_str(0x935350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_116.dds.phyre");
        _rewrite_data_str(0x935450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_117.dds.phyre");
        _rewrite_data_str(0x935550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_118.dds.phyre");
        _rewrite_data_str(0x935650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_119.dds.phyre");
        _rewrite_data_str(0x935750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_120.dds.phyre");
        _rewrite_data_str(0x935850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_121.dds.phyre");
        _rewrite_data_str(0x935950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_122.dds.phyre");
        _rewrite_data_str(0x935A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_123.dds.phyre");
        _rewrite_data_str(0x935B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_124.dds.phyre");
        _rewrite_data_str(0x935C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_125.dds.phyre");
        _rewrite_data_str(0x935D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_126.dds.phyre");
        _rewrite_data_str(0x935E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_127.dds.phyre");
        _rewrite_data_str(0x935F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_128.dds.phyre");
        _rewrite_data_str(0x936050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_129.dds.phyre");
        _rewrite_data_str(0x936150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_130.dds.phyre");
        _rewrite_data_str(0x936250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_131.dds.phyre");
        _rewrite_data_str(0x936350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_132.dds.phyre");
        _rewrite_data_str(0x936450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_133.dds.phyre");
        _rewrite_data_str(0x936550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_134.dds.phyre");
        _rewrite_data_str(0x936650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_135.dds.phyre");
        _rewrite_data_str(0x936750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_136.dds.phyre");
        _rewrite_data_str(0x936850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_137.dds.phyre");
        _rewrite_data_str(0x936950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_138.dds.phyre");
        _rewrite_data_str(0x936A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_139.dds.phyre");
        _rewrite_data_str(0x936B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_140.dds.phyre");
        _rewrite_data_str(0x936C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_141.dds.phyre");
        _rewrite_data_str(0x936D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_142.dds.phyre");
        _rewrite_data_str(0x936E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_143.dds.phyre");
        _rewrite_data_str(0x936F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_144.dds.phyre");
        _rewrite_data_str(0x937050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_145.dds.phyre");
        _rewrite_data_str(0x937150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_146.dds.phyre");
        _rewrite_data_str(0x937250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_147.dds.phyre");
        _rewrite_data_str(0x937350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_148.dds.phyre");
        _rewrite_data_str(0x937450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_149.dds.phyre");
        _rewrite_data_str(0x937550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_150.dds.phyre");
        _rewrite_data_str(0x937650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_151.dds.phyre");
        _rewrite_data_str(0x937750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_152.dds.phyre");
        _rewrite_data_str(0x937850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_153.dds.phyre");
        _rewrite_data_str(0x937950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_154.dds.phyre");
        _rewrite_data_str(0x937A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_155.dds.phyre");
        _rewrite_data_str(0x937B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_156.dds.phyre");
        _rewrite_data_str(0x937C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_157.dds.phyre");
        _rewrite_data_str(0x937D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_158.dds.phyre");
        _rewrite_data_str(0x937E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_159.dds.phyre");
        _rewrite_data_str(0x937F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_160.dds.phyre");
        _rewrite_data_str(0x938050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_161.dds.phyre");
        _rewrite_data_str(0x938150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_162.dds.phyre");
        _rewrite_data_str(0x938250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_163.dds.phyre");
        _rewrite_data_str(0x938350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_164.dds.phyre");
        _rewrite_data_str(0x938450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_165.dds.phyre");
        _rewrite_data_str(0x938550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_166.dds.phyre");
        _rewrite_data_str(0x938650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_167.dds.phyre");
        _rewrite_data_str(0x938750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_168.dds.phyre");
        _rewrite_data_str(0x938850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_169.dds.phyre");
        _rewrite_data_str(0x938950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_170.dds.phyre");
        _rewrite_data_str(0x938A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_171.dds.phyre");
        _rewrite_data_str(0x938B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_172.dds.phyre");
        _rewrite_data_str(0x938C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_173.dds.phyre");
        _rewrite_data_str(0x938D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_174.dds.phyre");
        _rewrite_data_str(0x938E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_175.dds.phyre");
        _rewrite_data_str(0x938F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_176.dds.phyre");
        _rewrite_data_str(0x939050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_177.dds.phyre");
        _rewrite_data_str(0x939150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_178.dds.phyre");
        _rewrite_data_str(0x939250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_179.dds.phyre");
        _rewrite_data_str(0x939350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_180.dds.phyre");
        _rewrite_data_str(0x939450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_181.dds.phyre");
        _rewrite_data_str(0x939550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_182.dds.phyre");
        _rewrite_data_str(0x939650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_183.dds.phyre");
        _rewrite_data_str(0x939750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_184.dds.phyre");
        _rewrite_data_str(0x939850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_185.dds.phyre");
        _rewrite_data_str(0x939950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_186.dds.phyre");
        _rewrite_data_str(0x939A50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_187.dds.phyre");
        _rewrite_data_str(0x939B50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_188.dds.phyre");
        _rewrite_data_str(0x939C50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_189.dds.phyre");
        _rewrite_data_str(0x939D50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_190.dds.phyre");
        _rewrite_data_str(0x939E50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/mface_191.dds.phyre");
        _rewrite_data_str(0x939F50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_000.dds.phyre");
        _rewrite_data_str(0x93A050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_001.dds.phyre");
        _rewrite_data_str(0x93A150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_002.dds.phyre");
        _rewrite_data_str(0x93A250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_003.dds.phyre");
        _rewrite_data_str(0x93A350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_004.dds.phyre");
        _rewrite_data_str(0x93A450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_005.dds.phyre");
        _rewrite_data_str(0x93A550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_006.dds.phyre");
        _rewrite_data_str(0x93A650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_007.dds.phyre");
        _rewrite_data_str(0x93A750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_008.dds.phyre");
        _rewrite_data_str(0x93A850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_009.dds.phyre");
        _rewrite_data_str(0x93A950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_010.dds.phyre");
        _rewrite_data_str(0x93AA50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_011.dds.phyre");
        _rewrite_data_str(0x93AB50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_012.dds.phyre");
        _rewrite_data_str(0x93AC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_013.dds.phyre");
        _rewrite_data_str(0x93AD50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_014.dds.phyre");
        _rewrite_data_str(0x93AE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_015.dds.phyre");
        _rewrite_data_str(0x93AF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_016.dds.phyre");
        _rewrite_data_str(0x93B050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_017.dds.phyre");
        _rewrite_data_str(0x93B150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/yunaface_018.dds.phyre");
        _rewrite_data_str(0x93B250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_000.dds.phyre");
        _rewrite_data_str(0x93B350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_001.dds.phyre");
        _rewrite_data_str(0x93B450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_002.dds.phyre");
        _rewrite_data_str(0x93B550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_003.dds.phyre");
        _rewrite_data_str(0x93B650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_004.dds.phyre");
        _rewrite_data_str(0x93B750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_005.dds.phyre");
        _rewrite_data_str(0x93B850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_006.dds.phyre");
        _rewrite_data_str(0x93B950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_007.dds.phyre");
        _rewrite_data_str(0x93BA50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_008.dds.phyre");
        _rewrite_data_str(0x93BB50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_009.dds.phyre");
        _rewrite_data_str(0x93BC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_010.dds.phyre");
        _rewrite_data_str(0x93BD50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_011.dds.phyre");
        _rewrite_data_str(0x93BE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_012.dds.phyre");
        _rewrite_data_str(0x93BF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_013.dds.phyre");
        _rewrite_data_str(0x93C050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_014.dds.phyre");
        _rewrite_data_str(0x93C150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_015.dds.phyre");
        _rewrite_data_str(0x93C250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_016.dds.phyre");
        _rewrite_data_str(0x93C350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_017.dds.phyre");
        _rewrite_data_str(0x93C450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/rikkuface_018.dds.phyre");
        _rewrite_data_str(0x93C550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_000.dds.phyre");
        _rewrite_data_str(0x93C650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_001.dds.phyre");
        _rewrite_data_str(0x93C750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_002.dds.phyre");
        _rewrite_data_str(0x93C850, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_003.dds.phyre");
        _rewrite_data_str(0x93C950, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_004.dds.phyre");
        _rewrite_data_str(0x93CA50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_005.dds.phyre");
        _rewrite_data_str(0x93CB50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_006.dds.phyre");
        _rewrite_data_str(0x93CC50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_007.dds.phyre");
        _rewrite_data_str(0x93CD50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_008.dds.phyre");
        _rewrite_data_str(0x93CE50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_009.dds.phyre");
        _rewrite_data_str(0x93CF50, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_010.dds.phyre");
        _rewrite_data_str(0x93D050, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_011.dds.phyre");
        _rewrite_data_str(0x93D150, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_012.dds.phyre");
        _rewrite_data_str(0x93D250, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_013.dds.phyre");
        _rewrite_data_str(0x93D350, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_014.dds.phyre");
        _rewrite_data_str(0x93D450, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_015.dds.phyre");
        _rewrite_data_str(0x93D550, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_016.dds.phyre");
        _rewrite_data_str(0x93D650, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_017.dds.phyre");
        _rewrite_data_str(0x93D750, 0x80, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/face_data/D3D11/paineface_018.dds.phyre");
        _rewrite_data_str(0x93E260, 0x48, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/keyboard_icon.dds.phyre");
        _rewrite_data_str(0x93E2A8, 0x43, FhDataStringType.ASCII, "/FFX-2_Data/GameData/PS3Data/menu/D3D11/pad_icon.dds.phyre");
    }

}
