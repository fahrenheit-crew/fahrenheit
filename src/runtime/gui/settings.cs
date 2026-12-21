// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime.Gui;

[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public sealed class FhSettingsUiSelector : FhModule {
    private static readonly uint SOUND_ID_ACTION = FhUtil.select(FFX.Ids.SoundId.UI_ACTION, FFX2.Ids.SoundId.UI_ACTION, FFX2.Ids.SoundId.UI_ACTION);
    private static readonly uint SOUND_ID_CANCEL = FhUtil.select(FFX.Ids.SoundId.UI_CANCEL, FFX2.Ids.SoundId.UI_CANCEL, FFX2.Ids.SoundId.UI_CANCEL);

    private static readonly float ACTION_VOLUME   = FhUtil.select(1f, 0.5f, 0.5f);

    private FhSettingsUiX?  _ui_x;
    private FhSettingsUiX2? _ui_x2;

    private FhSettingsUi? _selected_ui;

    internal bool is_open { get; private set; }

    internal sealed class UiSelectionSetting(string id, string def_value) : FhSettingDynamicChoice<string>(id, def_value) {
        public override string get_choice_name(string choice) => $"{typeof(FhSettingsUi).FullName}.ui.{choice}.name";
        public override string get_choice_desc(string choice) => $"{typeof(FhSettingsUi).FullName}.ui.{choice}.desc";

        protected override IReadOnlyList<string> init_choices() {
            //TODO: Unhardcode this once we can safely retrieve all registered UIs (post module ctor, pre module init)
            List<string> ui_types = [
                typeof(FhSettingsUiX) .FullName!,
                typeof(FhSettingsUiX2).FullName!,
            ];

            return ui_types;
        }

        internal override void init() {
            base.init();

            set(get_default_ui_id());
        }
    }

    internal class Settings : FhSettingProvider<FhSettingsUiSelector> {
        /*
         * We provide different IDs here depending on the running game,
         * so that the selection is effectively done per-game instead
         * of being truly global. This technique should *only* be used
         * when the player would *expect* the setting to be per-game.
         */
        public readonly UiSelectionSetting selected_ui = new(
            FhGlobal.game_id == FhGameId.FFX
                ? "selected_ui_x"
                : "selected_ui_x2",
            string.Empty
        );

        internal protected override IEnumerable<FhSetting> get() {
            return [ selected_ui ];
        }
    }

    private readonly Settings _settings = new();

    private static string get_default_ui_id() {
        return FhUtil.select(
            typeof(FhSettingsUiX) .FullName!,
            typeof(FhSettingsUiX2).FullName!,
            typeof(FhSettingsUiX2).FullName!
        );
    }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        return new FhModuleHandle<FhSettingsUiX> (this).try_get_module(out _ui_x)
            && new FhModuleHandle<FhSettingsUiX2>(this).try_get_module(out _ui_x2);
    }

    private FhSettingsUi get_ui() {
        if (FhInternal.Settings.get_ui(_settings.selected_ui.get(), out FhSettingsUi? ui)) {
            return ui;
        }

        // Previous UI is missing (provider mod updated and broke API?)
        // So we try to fall back to default
        _logger.Warning($"Failed to find desired settings UI \"{_settings.selected_ui.get()}\", falling back to default.");

        _settings.selected_ui.set(get_default_ui_id());

        if (FhInternal.Settings.get_ui(_settings.selected_ui.get(), out ui)) {
            return ui;
        }

        // Something has gone disastrously wrong – we're missing our default UI!
        _logger.Error("Failed to find default settings UI.");

        throw new NotImplementedException("Failed to find default settings UI.");
    }

    private void open() {
        is_open = true;

        _selected_ui = get_ui();

        FhInternal.Execution.lock_on();

        FhApi.Input.lock_on();
        FhApi.Events.Common.GameLoop.PostOpenSettingsMenu.invoke(EventArgs.Empty);
    }

    internal void close() {
        is_open = false;

        _selected_ui = null;
        FhInternal.Settings.save_all();

        FhInternal.Execution.lock_off();

        FhApi.Input.lock_off();
        FhApi.Events.Common.GameLoop.PostCloseSettingsMenu.invoke(EventArgs.Empty);
    }

    public override void render_imgui() {
        if (FhSaves.pal_state_screen != SaveScreenState.CLOSED) {
            if (is_open) {
                close();
            }

            return;
        }

        if (ImGui.IsKeyPressed(ImGuiKey.F7)) {
            is_open = !is_open;

            if (is_open) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);

                open();
            }
            else {
                FhApi.Audio.play_sound(SOUND_ID_CANCEL);

                close();
            }
        }

        //TODO: Add visual button to open the UI on the main menu
        //TODO: Prevent settings UI from being opened outside of the main menu

        if (!is_open) {
            return;
        }

        _selected_ui!.render_ui();
    }
}
