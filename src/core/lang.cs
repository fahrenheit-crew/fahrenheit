// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit;

/// <summary>
///     The game's supported languages.
/// </summary>
public enum FhLangId : byte {
    JP    = 0,
    US    = 1,
    FR    = 2,
    SP    = 3,
    DE    = 4,
    IT    = 5,
    KR    = 9,
    CH_T  = 10,
    DEBUG = 11, // In newer Remasters, reused for CH_S (zh-Hans, Simplified Chinese)
}

/// <summary>
///     The game's region. Used mainly to select audio and FMV tracks.
/// </summary>
/// <remarks>Regions EU and ASIA_CHS are not used or supported by most Remasters.</remarks>
public enum FhRegionId {
    JP       = 0,
    US       = 1,
    EU       = 2,
    ASIA     = 3,
    ASIA_CHS = 4
}

[StructLayout(LayoutKind.Explicit, Size = 0x1C, Pack = 4)]
public struct LocalizationManager {
    [FieldOffset(0x00)] public FhRegionId region;
    [FieldOffset(0x04)] public FhLangId   lang_text;
    [FieldOffset(0x08)] public uint       _0x08;
    [FieldOffset(0x0C)] public uint       _0x0C;
    [FieldOffset(0x10)] public uint       _0x10;
    [FieldOffset(0x14)] public uint       ptr_lockit_0x14;
    [FieldOffset(0x18)] public uint       ptr_lockit_0x18;
}

/// <summary>
///     Contains language-related controls.
/// </summary>
public sealed class FhLanguage {

    static FhLanguage() {
        lang_boot = get_lang_boot();
    }

    public FhLanguage() {
        lang_interface = FhLangId.US;
    }

    private unsafe static LocalizationManager* _pal_get_loc_mgr() => *(LocalizationManager**)
        (FhEnvironment.BaseAddr + FhUtil.select(0x8DED58, 0x9D0210, 0x9D0210));

    /// <summary>
    ///     The game's boot language. Specified in the settings INI. Immutable.
    /// </summary>
    public static readonly FhLangId lang_boot;

    /// <summary>
    ///     Fahrenheit's interface language. The fallback for all localization unless specified otherwise.
    /// </summary>
    public static FhLangId lang_interface {
                 get;
        internal set;
    }

    /// <summary>
    ///     The game's current text language.
    /// </summary>
    public static FhLangId lang_text {
                 get { unsafe { return _pal_get_loc_mgr()->lang_text;  } }
        internal set { unsafe { _pal_get_loc_mgr()->lang_text = value; } }
    }

    /// <summary>
    ///     The game's current region. Controls voice and FMV selection.
    /// </summary>
    /// <remarks>Regions EU and ASIA_CHS are not used or supported by most Remasters.</remarks>
    public static FhRegionId region {
                 get { unsafe { return _pal_get_loc_mgr()->region;  } }
        internal set { unsafe { _pal_get_loc_mgr()->region = value; } }
    }

    /// <summary>
    ///     Determines the language the game will use for the session.
    /// </summary>
    private static FhLangId get_lang_boot() {
        string ini_path     = FhEnvironment.Finder.get_path_settings();
        string ini_lang_key = "Language=";
        // linebreaks can be inconsistent depending on whether INI edited by hand or by launcher
        char[] line_breaks  = [ '\r', '\n' ];

        if (!File.Exists(ini_path)) {
            FhInternal.Log.Warning($"no game INI available to probe language from; fallback to JP");
            return FhLangId.JP;
        }

        using FileStream   ini_stream = File.OpenRead(ini_path);
        using StreamReader ini_reader = new StreamReader(ini_stream);

        string ini = ini_reader.ReadToEnd();

        int ini_lang_s = ini.IndexOf(ini_lang_key) + ini_lang_key.Length;
        int ini_lang_e = ini[ ini_lang_s .. ].IndexOfAny(line_breaks) + ini_lang_s;

        return ini[ ini_lang_s .. ini_lang_e ] switch {
            "en"         => FhLangId.US,
            "ch" or "cn" => FhLangId.CH_T,
            "jp"         => FhLangId.JP,
            "kr"         => FhLangId.KR,
            "fr"         => FhLangId.FR,
            "es"         => FhLangId.SP,
            "it"         => FhLangId.IT,
            "de"         => FhLangId.DE,
            _            => FhLangId.JP, // mirror game default behavior
        };
    }

    /* [fkelava 30/09/26 19:47]
     * One of the rare differences between previous and later remaster
     * versions is that Simplified Chinese (zh-Hans) support was later added.
     *
     * Steam only supports Traditional (zh-Hant) though.
     */

    /// <summary>
    ///     Gets the default localization language for the current game language.
    /// </summary>
    /// <returns>The ISO 639 language ID of the default localization language.</returns>
    public static string get_lang_locale(FhLangId lang_id) {
        return lang_id switch {
            FhLangId.US    => "en-US",
            FhLangId.FR    => "fr-FR",
            FhLangId.SP    => "es-ES",
            FhLangId.DE    => "de-DE",
            FhLangId.IT    => "it-IT",
            FhLangId.CH_T  => "zh-Hant",
            FhLangId.KR    => "ko-KR",
            FhLangId.JP    or
            FhLangId.DEBUG => "ja-JP",
            _              => "en-US"
        };
    }

    /// <summary>
    ///     Maps a given language ID to its matching region ID.
    /// </summary>
    /// <param name="lang_id">The language ID to match.</param>
    /// <returns>The corresponding region ID.</returns>
    /// <remarks>
    ///     This follows the PC Remaster rules; EU and ASIA-CHS are ignored,
    ///     and US is the region for all Western languages.
    /// </remarks>
    public static FhRegionId get_lang_region(FhLangId lang_id) {
        return lang_id switch {
            FhLangId.JP    or
            FhLangId.DEBUG => FhRegionId.JP,
            FhLangId.US    or
            FhLangId.FR    or
            FhLangId.SP    or
            FhLangId.DE    or
            FhLangId.IT    => FhRegionId.US,
            FhLangId.KR    or
            FhLangId.CH_T  => FhRegionId.ASIA,
            _              => throw new UnreachableException("Unknown language ID.")
        };
    }

    /// <summary>
    ///     Maps a given language ID to its default voice language.
    /// </summary>
    /// <param name="lang_id">The language ID to match.</param>
    /// <returns>The corresponding voice language ID.</returns>
    public static FhLangId get_lang_voice(FhLangId lang_id) {
        return lang_id switch {
            FhLangId.JP    or
            FhLangId.DEBUG => FhLangId.JP,
            _              => FhLangId.US,
        };
    }

    public static bool is_cjk(FhLangId lang_id) {
        return lang_id is FhLangId.JP
                       or FhLangId.KR
                       or FhLangId.CH_T
                       or FhLangId.DEBUG;
    }

}
