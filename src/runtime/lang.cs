// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime;

/// <summary>
///     A setting to control the 'UI' language; the language the localization system uses by default.
/// </summary>
public sealed class FhUiLangSetting(
    string   id,
    FhLangId def_value
) : FhSettingDynamicChoice<FhLangId>(id, def_value) {

    protected override IReadOnlyList<FhLangId> init_choices() => [
        FhLangId.US
    ];

}

/// <summary>
///     A setting to control the voice language.
/// </summary>
public sealed class FhVOLangSetting(
    string   id,
    FhLangId def_value
) : FhSettingDynamicChoice<FhLangId>(id, def_value) {

    protected override IReadOnlyList<FhLangId> init_choices() => [
        FhLangId.JP,
        FhLangId.US
    ];

}

/// <summary>
///     A setting to control the text language.
/// </summary>
public sealed class FhTextLangSetting(
    string   id,
    FhLangId def_value
) : FhSettingDynamicChoice<FhLangId>(id, def_value) {

    protected override IReadOnlyList<FhLangId> init_choices() => [
        FhLangId.JP,
        FhLangId.US,
        FhLangId.FR,
        FhLangId.SP,
        FhLangId.DE,
        FhLangId.IT,
        FhLangId.KR,
        FhLangId.CH_T,
    ];

}

internal sealed class FhLangControlSettings : FhSettingProvider<FhLangControlModule> {
    public readonly FhUiLangSetting   ui     = new("ui",    FhLangId.US);
    public readonly FhVOLangSetting   voice  = new("voice", FhLanguage.lang_boot is FhLangId.JP ? FhLangId.JP : FhLangId.US);
    public readonly FhTextLangSetting text   = new("text",  FhLanguage.lang_boot);

    protected internal override IEnumerable<FhSetting> get() {
        return [ ui, voice, text ];
    }
}

/// <summary>
///     Provides the ability to have separate voice and text languages.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public sealed class FhLangControlModule : FhModule {

    private readonly FhLangControlSettings _settings;

    public FhLangControlModule() {
        _settings = new();
    }

    public override unsafe bool init(FhModContext mod_context, FileStream global_state_file) {
        return FhCall.LocalizationManager_Initialize.hook(this, h_loc_mgr_init)
            && _settings.ui.PostSet.subscribe(h_iface_set);
    }

    private void h_iface_set(FhUiLangSetting.SetEventArgs args) {
        FhLanguage.lang_interface = _settings.ui.get();
    }

    private unsafe void h_loc_mgr_init(LocalizationManager* ptr_loc_mgr) {
        FhCall.LocalizationManager_Initialize.chain_from(h_loc_mgr_init).fnptr!(ptr_loc_mgr);

        ptr_loc_mgr->region_id = _settings.voice.get() switch {
            FhLangId.JP => FhRegionId.JP,
            _           => FhRegionId.US,
        };

        FhLanguage.lang_text  = _settings.text .get();
        FhLanguage.lang_voice = _settings.voice.get() switch {
            FhLangId.JP => FhLangId.JP,
            _           => FhLangId.US,
        };

        /* [fkelava 21/12/26 01:57]
         * In FF X-2 this function has an added side-effect of
         * setting the following global prefix. We replicate it.
         */

        if (FhGlobal.game_id is not FhGameId.FFX) {
            Span<byte> region = new(FhUtil.ptr_at<byte>(0x18CE100), 0x100);
            region.Clear();

            ReadOnlySpan<char> str = FhLanguage.lang_text switch {
                FhLangId.JP    or
                FhLangId.DEBUG => "/ffx_ps2/ffx2/master/new_jppc/",
                FhLangId.US    => "/ffx_ps2/ffx2/master/new_uspc/",
                FhLangId.FR    => "/ffx_ps2/ffx2/master/new_frpc/",
                FhLangId.SP    => "/ffx_ps2/ffx2/master/new_sppc/",
                FhLangId.DE    => "/ffx_ps2/ffx2/master/new_depc/",
                FhLangId.IT    => "/ffx_ps2/ffx2/master/new_itpc/",
                FhLangId.KR    => "/ffx_ps2/ffx2/master/new_krpc/",
                FhLangId.CH_T  => "/ffx_ps2/ffx2/master/new_chpc/",
                _              => throw new UnreachableException($"Invalid lang ID {FhLanguage.lang_text}."),
            };

            _ = Encoding.UTF8.GetBytes(str, region);
        }

    }

}
