// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime.Gui;

public partial class FhSettingsUiX2 {
    private abstract class Renderer_Base<T> : SettingRenderer
        where T : FhSetting {

        public override Vector2 get_size(FhSettingsUiBase ui) => get_size((FhSettingsUiX2)ui);

        public override sealed bool handle_input(FhSettingsUiBase ui, FhSetting setting) {
            return handle_input((FhSettingsUiX2)ui, (T) setting);
        }

        public override sealed void render(FhSettingsUiBase ui, FhSetting setting, Rect max_bounds) {
            render((FhSettingsUiX2)ui, (T) setting, max_bounds);
        }

        protected virtual Vector2 get_size(FhSettingsUiX2 ui) => new(0f, 60f);

        protected abstract bool handle_input(FhSettingsUiX2 ui, T setting);
        protected abstract void render      (FhSettingsUiX2 ui, T setting, Rect max_bounds);

        protected bool render_background(
            FhSettingsUiX2 ui,
            Rect           max_bounds,

            [NotNullWhen(true)] out Rect? name_bounds,
            [NotNullWhen(true)] out Rect? value_bounds
        ) {
            if (!ui.texture_plate    .try_use(out ImTextureRef plate,  out FhTextureMetadata? plate_meta)
                || !ui.texture_window.try_use(out ImTextureRef window, out FhTextureMetadata? window_meta)
            ) {
                name_bounds  = null;
                value_bounds = null;
                return false;
            }

            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            // Background
            // Divide the bounds width into plate, gap, and window
            float plate_width  = max_bounds.size.X / 2.5f;
            float gap_width    = plate_width / 8.8f;
            float window_width = float.Max(0f, max_bounds.size.X - plate_width - gap_width);

            Rect plate_bounds = new() {
                pos  = max_bounds.pos,
                size = max_bounds.size with { X = plate_width }
            };

            Rect window_bounds = new() {
                pos  = max_bounds.pos  with { X = plate_bounds.right.X + gap_width },
                size = max_bounds.size with { X = window_width }
            };

            FhApi.Gui.draw_x2_plate(
                draw,
                plate_bounds.scale_to_aspect(FhApi.Gui.aspect_helper),
                ui.setting_idx,
                ui.plate_config
            );

            NineSliceHelper window_suv = NineSliceHelper.create(
                Vector2.One,
                window_bounds.scale_to_aspect(FhApi.Gui.aspect_helper),
                new(3f)
            );

            for (int slice_idx = 0; slice_idx < 9; slice_idx++) {
                Vector2[] screen_uv = window_suv.get_uvs(slice_idx);

                int       alt_idx    = 3 * (2 - slice_idx / 3) + (slice_idx % 3);
                Vector2[] alt_tex_uv = ui.window_helper.get_uvs(alt_idx);

                Vector2 screen_p0 = screen_uv[0];
                Vector2 screen_p1 = screen_uv[3];

                (screen_p0.Y, screen_p1.Y) = (screen_p1.Y, screen_p0.Y);

                draw.AddImage(window, screen_p0, screen_p1, alt_tex_uv[0], alt_tex_uv[3], 0xFF808080);
            }

            name_bounds  = plate_bounds;
            value_bounds = window_bounds;

            return true;
        }

        protected void render_name(FhSettingsUiX2 ui, Rect name_bounds, string name) {
            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            Vector2 text_pos = name_bounds.center;
            text_pos.Y -= 1f;

            FhApi.Gui.draw_text(
                draw,
                text_pos * ui.aspect_scale + FhApi.Gui.aspect_helper.pos,
                name,
                ui.text_config with { align = Alignment2D.CENTER }
            );
        }
    }

    private sealed class Renderer_Category : Renderer_Base<FhSettingsCategory> {
        public static readonly Renderer_Category instance = new();

        protected override Vector2 get_size(FhSettingsUiX2 ui) {
            return new Vector2(0f, 40f);
        }

        protected override void render(FhSettingsUiX2 ui, FhSettingsCategory category, Rect max_bounds) {
            if (!ui.texture_b_menu1.try_use(out ImTextureRef b_menu1, out FhTextureMetadata? b_menu1_meta)) {
                return;
            }

            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            // Background
            FhApi.Gui.draw_x2_plate(
                draw,
                max_bounds.scale_to_aspect(FhApi.Gui.aspect_helper),
                2,
                ui.plate_config with {
                    color       = 0xFFFFFFFF,
                    draw_header = true,
                }
            );

            // Arrow
            Rect arrow_tuv = new Rect {
                pos  = new(965f, 913f),
                size = new( 54f,  30f),
            }.scale_raw(Vector2.One / b_menu1_meta.size);

            // We do some shenanigans for the various corner accessors
            // to work like we want them to
            arrow_tuv.pos.Y  += arrow_tuv.size.Y;
            arrow_tuv.size.Y *= -1f;

            Rect arrow_bounds = new() {
                pos = max_bounds.left with {
                    X = max_bounds.left.X + 35f,
                },
                size = new(28f, 24f),
            };

            arrow_bounds.pos.Y -= arrow_bounds.size.Y / 2f;

            Rect arrow_suv = arrow_bounds.scale_to_aspect(FhApi.Gui.aspect_helper);

            Rect hitbox = max_bounds.scale_to_aspect(FhApi.Gui.aspect_helper);

            bool hovering    = ui.mouse_hovered(hitbox, false);
            uint arrow_color = ui.focus == UiFocus.SETTINGS && hovering ? 0xFFA0F0FF : 0xFFFFFFFF;

            // Upside-right if collapsed, upside-down otherwise
            draw.AddImageQuad(
                b_menu1,

                category.collapsed ? arrow_suv.top_right    : arrow_suv.bottom_right,
                category.collapsed ? arrow_suv.bottom_right : arrow_suv.bottom_left,
                category.collapsed ? arrow_suv.bottom_left  : arrow_suv.top_left,
                category.collapsed ? arrow_suv.top_left     : arrow_suv.top_right,

                arrow_tuv.bottom_left,
                arrow_tuv.bottom_right,
                arrow_tuv.top_right,
                arrow_tuv.top_left,

                arrow_color
            );

            // Name
            Vector2 name_pos = arrow_bounds.right;
            name_pos.X += 30f;
            name_pos.Y -=  1f;

            FhApi.Gui.draw_text(
                draw,
                name_pos * ui.aspect_scale + FhApi.Gui.aspect_helper.pos,
                category.name,
                ui.text_config with {
                    font_size = 40f * ui.font_scale,
                    align     = Alignment2D.LEFT
                }
            );

            // Input handling
            if (ui.focus != UiFocus.SETTINGS)
                return;

            if (ui.mouse_clicked(hitbox)) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);
                ui.toggle_category_collapsed(category);
            }
        }

        protected override bool handle_input(FhSettingsUiX2 ui, FhSettingsCategory category) {
            if (!FhApi.Gui.is_any_pressed(FhApi.Gui.keys_confirm))
                return false;

            FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);
            ui.toggle_category_collapsed(category);
            return true;
        }
    }

    private sealed class Renderer_Toggle : Renderer_Base<FhSettingToggle> {
        public static readonly Renderer_Toggle instance = new();

        private static string _text_on  => FhApi.Localization.localize($"{typeof(FhSettingsUi).FullName}.input.on");
        private static string _text_off => FhApi.Localization.localize($"{typeof(FhSettingsUi).FullName}.input.off");

        private void render_options(FhSettingsUiX2 ui, FhSettingToggle toggle, Rect value_bounds) {
            if (!ui.texture_meswin.try_use(out ImTextureRef meswin, out FhTextureMetadata? meswin_meta)) {
                return;
            }

            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            // Options
            Vector2 on_pos  = value_bounds.left;
            Vector2 off_pos = value_bounds.left;

            on_pos.X  += value_bounds.size.X * 3.5f/12f;
            off_pos.X += value_bounds.size.X * 8.5f/12f;

            FhApi.Gui.draw_text(
                draw,
                on_pos * ui.aspect_scale + FhApi.Gui.aspect_helper.pos,
                _text_on,
                ui.text_config with { align = Alignment2D.CENTER }
            );

            FhApi.Gui.draw_text(
                draw,
                off_pos * ui.aspect_scale + FhApi.Gui.aspect_helper.pos,
                _text_off,
                ui.text_config with { align = Alignment2D.CENTER }
            );

            // Underline
            Vector2 underline_size = new(220f, 9f);

            Rect underline_on = new Rect {
                pos = new() {
                    X = on_pos.X - underline_size.X / 2f,
                    Y = on_pos.Y + 15f,
                },
                size = underline_size,
            }.scale_to_aspect(FhApi.Gui.aspect_helper);

            Rect underline_off = new Rect {
                pos = new() {
                    X = off_pos.X - underline_size.X / 2f,
                    Y = off_pos.Y + 15f,
                },
                size = underline_size,
            }.scale_to_aspect(FhApi.Gui.aspect_helper);

            (Rect underline_active, Rect underline_inactive) = toggle.get()
                ? (underline_on,  underline_off)
                : (underline_off, underline_on);

            UV underline_tuv = new Rect {
                pos  = new(  0f, 582f),
                size = new(300f,   9f),
            }.as_uv(meswin_meta.size);

            UV underline_suv = underline_active.as_uv();

            draw.AddImage(
                meswin,
                underline_suv.p0,
                underline_suv.p1,
                underline_tuv.p0,
                underline_tuv.p1
            );

            Rect hitbox_inactive = new Rect {
                pos  = (toggle.get() ? off_pos : on_pos) with {
                    Y = value_bounds.top.Y,
                },
                size = new() {
                    Y = value_bounds.size.Y,
                },
            }.expand(
                new Vector2(off_pos.X - on_pos.X, 0f),
                Alignment2D.TOP
            ).scale_to_aspect(FhApi.Gui.aspect_helper);

            // Input handling
            if (ui.focus != UiFocus.SETTINGS)
                return;

            if (ui.mouse_hovered(hitbox_inactive, false)) {
                underline_suv = underline_inactive.as_uv();

                draw.AddImage(
                    meswin,
                    underline_suv.p0,
                    underline_suv.p1,
                    underline_tuv.p0,
                    underline_tuv.p1,
                    0x80FFFFFF
                );
            }

            if (ui.mouse_clicked(hitbox_inactive)) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);

                toggle.set(!toggle.get());
            }
        }

        protected override void render(FhSettingsUiX2 ui, FhSettingToggle toggle, Rect max_bounds) {
            if (!render_background(
                ui,
                max_bounds,
                out Rect? name_bounds,
                out Rect? value_bounds
            )) {
                return;
            }

            render_name(ui, name_bounds.Value, toggle.name);

            render_options(ui, toggle, value_bounds.Value);
        }

        protected override bool handle_input(FhSettingsUiX2 ui, FhSettingToggle toggle) {
            ReadOnlySpan<ImGuiKey> toggle_keys = [
                .. FhApi.Gui.keys_confirm,
                .. FhApi.Gui.keys_left,
                .. FhApi.Gui.keys_right,
            ];

            if (FhApi.Gui.is_any_pressed(toggle_keys)) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);

                toggle.set(!toggle.get());
                return true;
            }

            return false;
        }
    }

    private sealed class Renderer_Number : Renderer_Base<FhSettingNumber> {
        public static readonly Renderer_Number instance = new();

        private const int   MAX_PRECISION  = 4;
        private const float PROGRESS_DECAY = 7f; // per second

        private static readonly Dictionary<FhSettingNumber, float> progress_arrow_left  = [];
        private static readonly Dictionary<FhSettingNumber, float> progress_arrow_right = [];

        private void render_value(FhSettingsUiX2 ui, FhSettingNumber number, Rect value_bounds) {
            double value = number.get();

            Vector2 value_pos = value_bounds.center;

            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            int precision = int.Min(number.precision, MAX_PRECISION);

            string value_text = number.integers_only
                ? value.ToString( "D",            CultureInfo.InvariantCulture)
                : value.ToString($"F{precision}", CultureInfo.InvariantCulture);

            FhApi.Gui.draw_text(
                draw,
                value_pos * ui.aspect_scale + FhApi.Gui.aspect_helper.pos,
                value_text,
                ui.text_config with { align = Alignment2D.CENTER }
            );
        }

        private void render_arrows(FhSettingsUiX2 ui, FhSettingNumber number, Rect value_bounds) {
            if (!ui.texture_b_menu1.try_use(out ImTextureRef b_menu1, out FhTextureMetadata? b_menu1_meta)) {
                return;
            }

            Vector2 max_offset = new(10f, 0f);

            Rect arrow_tuv = new Rect {
                pos  = new(965f, 913f),
                size = new( 54f,  30f),
            }.scale_raw(Vector2.One / b_menu1_meta.size);

            Vector2 arrow_size = new(26f, 31f);

            Rect arrow_left  = new() { pos = value_bounds.left  + max_offset };
            Rect arrow_right = new() { pos = value_bounds.right - max_offset };

            arrow_left  = arrow_left .expand(arrow_size, Alignment2D.LEFT);
            arrow_right = arrow_right.expand(arrow_size, Alignment2D.RIGHT);

            float progress_left  = progress_arrow_left [number];
            float progress_right = progress_arrow_right[number];

            if (progress_left > 0f)
                arrow_left.pos  -= Vector2.Lerp(Vector2.Zero, max_offset, progress_left);

            if (progress_right > 0f)
                arrow_right.pos += Vector2.Lerp(Vector2.Zero, max_offset, progress_right);

            Rect arrow_left_suv  = arrow_left .scale_to_aspect(FhApi.Gui.aspect_helper);
            Rect arrow_right_suv = arrow_right.scale_to_aspect(FhApi.Gui.aspect_helper);

            uint left_color  = number.get() <= number.min ? 0x90D0D0D0 : 0xFFFFFFFF;
            uint right_color = number.get() >= number.max ? 0x90D0D0D0 : 0xFFFFFFFF;

            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            draw.AddImageQuad(
                b_menu1,

                arrow_left_suv.top_right,
                arrow_left_suv.bottom_right,
                arrow_left_suv.bottom_left,
                arrow_left_suv.top_left,

                arrow_tuv.bottom_left,
                arrow_tuv.bottom_right,
                arrow_tuv.top_right,
                arrow_tuv.top_left,

                left_color
            );

            draw.AddImageQuad(
                b_menu1,

                arrow_right_suv.top_left,
                arrow_right_suv.bottom_left,
                arrow_right_suv.bottom_right,
                arrow_right_suv.top_right,

                arrow_tuv.bottom_left,
                arrow_tuv.bottom_right,
                arrow_tuv.top_right,
                arrow_tuv.top_left,

                right_color
            );

            if (ui.focus != UiFocus.SETTINGS)
                return;

            Rect hitbox_left  = new() { pos = value_bounds.left  };
            Rect hitbox_right = new() { pos = value_bounds.right };

            Vector2 hitbox_size = value_bounds.size;
            hitbox_size.X *= 0.35f;

            hitbox_left  = hitbox_left .expand(hitbox_size, Alignment2D.LEFT);
            hitbox_right = hitbox_right.expand(hitbox_size, Alignment2D.RIGHT);

            hitbox_left  = hitbox_left. scale_to_aspect(FhApi.Gui.aspect_helper);
            hitbox_right = hitbox_right.scale_to_aspect(FhApi.Gui.aspect_helper);

            if (ui.mouse_clicked(hitbox_left) && number.get() > number.min) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);

                number.set(number.get() - number.step);
                progress_arrow_left[number] = 1f;
            }

            if (ui.mouse_clicked(hitbox_right) && number.get() < number.max) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);

                number.set(number.get() + number.step);
                progress_arrow_right[number] = 1f;
            }
        }

        protected override void render(FhSettingsUiX2 ui, FhSettingNumber number, Rect max_bounds) {
            if (!render_background(
                ui,
                max_bounds,
                out Rect? name_bounds,
                out Rect? value_bounds
            )) {
                return;
            }

            _ = progress_arrow_left .TryAdd(number, 0f);
            _ = progress_arrow_right.TryAdd(number, 0f);

            float progress_left  = progress_arrow_left [number];
            float progress_right = progress_arrow_right[number];

            if (progress_left != 0f) {
                float decay       = PROGRESS_DECAY * ImGui.GetIO().DeltaTime;
                float decay_scale = float.Lerp(progress_left, 1f, 0.5f);

                decay = float.Min(progress_left, decay * decay_scale);

                progress_arrow_left[number] -= decay;
            }

            if (progress_right != 0f) {
                float decay       = PROGRESS_DECAY * ImGui.GetIO().DeltaTime;
                float decay_scale = float.Lerp(progress_right, 1f, 0.5f);

                decay = float.Min(progress_right, decay * decay_scale);

                progress_arrow_right[number] -= decay;
            }

            render_name  (ui, name_bounds.Value, number.name);
            render_value (ui, number, value_bounds.Value);
            render_arrows(ui, number, value_bounds.Value);
        }

        protected override bool handle_input(FhSettingsUiX2 ui, FhSettingNumber number) {
            if (FhApi.Gui.is_any_pressed(FhApi.Gui.keys_left, repeat: true)
                && number.get() > number.min
            ) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);

                number.set(number.get() - number.step);
                progress_arrow_left[number] = 1f;

                return true;
            }

            if (FhApi.Gui.is_any_pressed(FhApi.Gui.keys_right, repeat: true)
                && number.get() < number.max
            ) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);

                number.set(number.get() + number.step);
                progress_arrow_right[number] = 1f;

                return true;
            }

            return false;
        }
    }

    private class Renderer_Choice<T> : Renderer_Base<FhSettingChoice<T>> {
        private const float SPIN_SPEED       = 1.6f; // in progress per second
        private const float OPTION_SPIN_DIFF = 1f/2f;

        private const float ARROW_PROGRESS_DECAY = 7f; // per second

        private static readonly Dictionary<FhSettingChoice<T>, float> progress_arrow_left  = [];
        private static readonly Dictionary<FhSettingChoice<T>, float> progress_arrow_right = [];

        // Between -1 and 1. 0 when no spin is happening
        // Technically between -OPTION_SPIN_DIFF and OPTION_SPIN_DIFF
        // Equal to the spin progress of the current value
        private static readonly Dictionary<FhSettingChoice<T>, float> progress_spin = [];

        private int get_prev_index(ReadOnlySpan<T> choices, T choice) {
            int index = choices.IndexOf(choice);
            if (index == 0) return choices.Length - 1;
            return index - 1;
        }

        private int get_next_index(ReadOnlySpan<T> choices, T choice) {
            int index = choices.IndexOf(choice);
            return (index + 1) % choices.Length;
        }

        private float remap_spin_progress(float t) {
            // We remap progress to give us a nice arc
            float sign = t < 0 ? -1 : 1;
            return sign * float.Abs(1f - float.Cos((t + 1f) * (float.Pi / 2f)) - 1f);
        }

        private uint get_alpha_for_spin(float progress) {
            byte alpha = (byte)(0xFF * float.Pow(1f - remap_spin_progress(progress), 0.3f));
            return (uint)((alpha << 24) | 0xFFFFFF);
        }

        private Vector2 get_offset_for_spin(Vector2 center, Vector2 side, float progress) {
            bool other_way = progress < 0f;

            progress = float.Abs(1f - float.Cos((progress + 1f) * (float.Pi / 2f)) - 1f);

            Vector2 max_offset = side - center;
            Vector2 offset     = Vector2.Lerp(Vector2.Zero, max_offset, progress);

            if (other_way) offset.X *= -1f;

            return offset;
        }

        private void render_option(
            FhSettingsUiX2     ui,
            FhSettingChoice<T> choice,
            int                index,
            float              progress,
            Rect               value_bounds
        ) {
            if (progress < -1f || progress > 1f) {
                return;
            }

            Vector2 center = value_bounds.center;
            Vector2 right  = value_bounds.right;
            right.X -= value_bounds.size.X / 6f;

            ReadOnlySpan<T> choices = choice.get_choice_values();

            float abs_progress = float.Abs(progress);

            Vector2 pos   = center + get_offset_for_spin(center, right, progress);
            uint    color = get_alpha_for_spin(abs_progress);
            float   scale = 1f - remap_spin_progress(abs_progress) / 3f;
            string  name  = FhApi.Localization.localize(choice.get_choice_name(choices[index]));

            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            FhApi.Gui.draw_text(
                draw,
                pos * ui.aspect_scale + FhApi.Gui.aspect_helper.pos,
                name,
                ui.text_config with {
                    align     = Alignment2D.CENTER,
                    font_size = ui.text_config.font_size * scale,
                    color     = color,
                }
            );
        }

        private void render_options(FhSettingsUiX2 ui, FhSettingChoice<T> choice, Rect value_bounds) {
            T curr_choice = choice.get();
            ReadOnlySpan<T> choices = choice.get_choice_values();

            int curr_index = choices.IndexOf(curr_choice);
            int prev_index = get_prev_index(choices, curr_choice);
            int next_index = get_next_index(choices, curr_choice);

            float spin_progress = progress_spin[choice];

            ReadOnlySpan<int> choice_indices = spin_progress switch {
                0f => [
                    prev_index,
                    curr_index,
                    next_index,
                ],

                > 0f => [
                    get_prev_index(choices, choices[prev_index]),
                    prev_index,
                    curr_index,
                    next_index,
                ],

                < 0f => [
                    prev_index,
                    curr_index,
                    next_index,
                    get_next_index(choices, choices[next_index]),
                ],

                _ => throw new UnreachableException(),
            };

            int main_index = spin_progress switch {
                  0f => 1,
                > 0f => 2,
                < 0f => 1,

                _ => throw new UnreachableException(),
            };

            for (int i = 0; i < main_index; i++) {
                float spin = spin_progress  - OPTION_SPIN_DIFF * (main_index - i);

                render_option(ui, choice, choice_indices[i], spin, value_bounds);
            }

            render_option(ui, choice, choice_indices[main_index], spin_progress, value_bounds);

            for (int i = main_index + 1; i < choice_indices.Length; i++) {
                float spin = spin_progress + OPTION_SPIN_DIFF * (i - main_index);

                render_option(ui, choice, choice_indices[i], spin, value_bounds);
            }
        }

        private void render_arrows(FhSettingsUiX2 ui, FhSettingChoice<T> choice, Rect value_bounds) {
            if (!ui.texture_b_menu1.try_use(out ImTextureRef b_menu1, out FhTextureMetadata? b_menu1_meta)) {
                return;
            }

            Vector2 max_offset = new(10f, 0f);

            Rect arrow_tuv = new Rect {
                pos  = new(965f, 913f),
                size = new( 54f,  30f),
            }.scale_raw(Vector2.One / b_menu1_meta.size);

            Vector2 arrow_size = new(26f, 31f);

            Rect arrow_left  = new() { pos = value_bounds.left  + max_offset };
            Rect arrow_right = new() { pos = value_bounds.right - max_offset };

            arrow_left  = arrow_left .expand(arrow_size, Alignment2D.LEFT);
            arrow_right = arrow_right.expand(arrow_size, Alignment2D.RIGHT);

            float progress_left  = progress_arrow_left [choice];
            float progress_right = progress_arrow_right[choice];

            if (progress_left > 0f)
                arrow_left.pos  -= Vector2.Lerp(Vector2.Zero, max_offset, progress_left);

            if (progress_right > 0f)
                arrow_right.pos += Vector2.Lerp(Vector2.Zero, max_offset, progress_right);

            Rect arrow_left_suv  = arrow_left .scale_to_aspect(FhApi.Gui.aspect_helper);
            Rect arrow_right_suv = arrow_right.scale_to_aspect(FhApi.Gui.aspect_helper);

            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            draw.AddImageQuad(
                b_menu1,

                arrow_left_suv.top_right,
                arrow_left_suv.bottom_right,
                arrow_left_suv.bottom_left,
                arrow_left_suv.top_left,

                arrow_tuv.bottom_left,
                arrow_tuv.bottom_right,
                arrow_tuv.top_right,
                arrow_tuv.top_left
            );

            draw.AddImageQuad(
                b_menu1,

                arrow_right_suv.top_left,
                arrow_right_suv.bottom_left,
                arrow_right_suv.bottom_right,
                arrow_right_suv.top_right,

                arrow_tuv.bottom_left,
                arrow_tuv.bottom_right,
                arrow_tuv.top_right,
                arrow_tuv.top_left
            );

            if (progress_spin[choice] != 0f || ui.focus != UiFocus.SETTINGS)
                return;

            Rect hitbox_left  = new() { pos = value_bounds.left  };
            Rect hitbox_right = new() { pos = value_bounds.right };

            Vector2 hitbox_size = value_bounds.size;
            hitbox_size.X *= 0.35f;

            hitbox_left  = hitbox_left .expand(hitbox_size, Alignment2D.LEFT);
            hitbox_right = hitbox_right.expand(hitbox_size, Alignment2D.RIGHT);

            hitbox_left  = hitbox_left. scale_to_aspect(FhApi.Gui.aspect_helper);
            hitbox_right = hitbox_right.scale_to_aspect(FhApi.Gui.aspect_helper);

            if (ui.mouse_clicked(hitbox_left)) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);
                spin_right(choice);
            }

            if (ui.mouse_clicked(hitbox_right)) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);
                spin_left(choice);
            }
        }

        protected override void render(FhSettingsUiX2 ui, FhSettingChoice<T> choice, Rect max_bounds) {
            if (!render_background(
                ui,
                max_bounds,
                out Rect? name_bounds,
                out Rect? value_bounds
            )) {
                return;
            }

            render_name(ui, name_bounds.Value, choice.name);

            _ = progress_spin.TryAdd(choice, 0f);

            _ = progress_arrow_left .TryAdd(choice, 0f);
            _ = progress_arrow_right.TryAdd(choice, 0f);

            float spin  = progress_spin[choice];
            float left  = progress_arrow_left [choice];
            float right = progress_arrow_right[choice];

            if (spin != 0f) {
                float spin_delta = SPIN_SPEED * ImGui.GetIO().DeltaTime;
                spin_delta = float.Min(spin_delta, float.Abs(spin));

                progress_spin[choice] -= spin_delta * float.Sign(spin);
                progress_spin[choice]  = float.Clamp(progress_spin[choice], -1f, 1f);
            }

            if (left != 0f) {
                float decay       = ARROW_PROGRESS_DECAY * ImGui.GetIO().DeltaTime;
                float decay_scale = float.Lerp(left, 1f, 0.5f);

                decay = float.Min(left, decay * decay_scale);

                progress_arrow_left[choice] -= decay;
            }

            if (right != 0f) {
                float decay       = ARROW_PROGRESS_DECAY * ImGui.GetIO().DeltaTime;
                float decay_scale = float.Lerp(right, 1f, 0.5f);

                decay = float.Min(right, decay * decay_scale);

                progress_arrow_right[choice] -= decay;
            }

            render_options(ui, choice, value_bounds.Value);
            render_arrows (ui, choice, value_bounds.Value);
        }

        private void spin_left(FhSettingChoice<T> choice) {
            ReadOnlySpan<T> choices = choice.get_choice_values();

            T   curr_choice = choice.get();
            int prev_index  = get_next_index(choices, curr_choice);
            T   prev_choice = choices[prev_index];

            choice.set(prev_choice);

            progress_spin       [choice] = OPTION_SPIN_DIFF;
            progress_arrow_right[choice] = 1f;
        }

        private void spin_right(FhSettingChoice<T> choice) {
            ReadOnlySpan<T> choices = choice.get_choice_values();

            T   curr_choice = choice.get();
            int next_index  = get_prev_index(choices, curr_choice);
            T   next_choice = choices[next_index];

            choice.set(next_choice);

            progress_spin      [choice] = -OPTION_SPIN_DIFF;
            progress_arrow_left[choice] = 1f;
        }

        protected override bool handle_input(FhSettingsUiX2 ui, FhSettingChoice<T> choice) {
            if (progress_spin[choice] != 0f)
                return false;

            if (FhApi.Gui.is_any_pressed(FhApi.Gui.keys_left)) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);
                spin_right(choice);
                return true;
            }

            if (FhApi.Gui.is_any_pressed(FhApi.Gui.keys_right)) {
                FhApi.Audio.play_sound(SOUND_ID_ACTION, ACTION_VOLUME);
                spin_left(choice);
                return true;
            }

            return false;
        }
    }

    private sealed class Renderer_EnumChoice : Renderer_Choice<long> {
        public static readonly Renderer_EnumChoice instance = new();
    }

    private sealed class Renderer_DynamicChoice : Renderer_Choice<object> {
        public static readonly Renderer_DynamicChoice instance = new();
    }
}
