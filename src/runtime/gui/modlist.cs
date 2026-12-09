// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime.Gui;

/// <summary>
///     Renders the modlist on the main menu.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public unsafe class FhModListDisplayModule : FhModule {

    private int     _mod_count;
    private string? _version;

    private FhSettingsUiSelector? _settings_ui;

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        ReadOnlySpan<FhModContext> mods = [ .. FhApi.Mods.get_mods() ];

        _mod_count = mods.Length;
        _version   = mod_context.Manifest.Version;

        return new FhModuleHandle<FhSettingsUiSelector>(this).try_get_module(out _settings_ui);
    }

    public override void render_imgui() {
        int curr_event_id = FhUtil.select(*FFX.Globals.event_id, *FFX2.Globals.event_id, *FFX2.Globals.event_id);

        // Do not render the mod list outside the main menu.
        if (   curr_event_id            != 0x17
            || FhSaves.pal_state_screen == SaveScreenState.OPEN
            || FhSaves.pal_state_screen == SaveScreenState.OPENING
            || _settings_ui!.is_open
        ) {
            return;
        }

        ImGuiIOPtr io = ImGui.GetIO();

        ImGui.SetNextWindowPos (Vector2.Zero);
        ImGui.SetNextWindowSize(new Vector2(io.DisplaySize.X, 500));

        if (ImGui.Begin("Fh.ModList", ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoInputs)) {
            ImGui.Text($"Fahrenheit {_version} - {_mod_count} mods loaded");
        }

        ImGui.End();
    }
}
