// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime.Gui;

[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public partial class FhSettingsUiX2 : FhSettingsUiBase {

    public const int   INDENT_MAX  = 5;
    public const float INDENT_SIZE = 40f;

    public const float SETTINGS_LIST_HEIGHT = 760f;

    public const float SETTING_HOVER_MARGIN = 15f;

    public const float SETTING_MARGIN_SIZE  = 18f;
    public const float CATEGORY_MARGIN_SIZE = 10f;

    private int setting_idx; // Used for plate texture UV

    // Textures
    internal readonly FhTexture texture_menuback = new(Path.Join(DIR_X2_MENU,    "menuback.dds.phyre"),             FhTextureType.GAME_PHYRE_2D);
    internal readonly FhTexture texture_black0   = new(Path.Join(DIR_X2_PLATE,   "black0.dds.phyre"),               FhTextureType.GAME_PHYRE_2D);
    internal readonly FhTexture texture_mahojin  = new(Path.Join(DIR_X2_MAHOJIN, "14336_19_0_0_512_512.dds.phyre"), FhTextureType.GAME_PHYRE_2D);
    internal readonly FhTexture texture_bk_blue  = new(Path.Join(DIR_X2_MENU,    "bk_blue.dds.phyre"),              FhTextureType.GAME_PHYRE_2D);
    internal readonly FhTexture texture_freetex  = new(Path.Join(DIR_X2_MENU,    "freetex.dds.phyre"),              FhTextureType.GAME_PHYRE_2D);
    internal readonly FhTexture texture_plate    = new(Path.Join(DIR_X2_PLATE,   "12288_19_0_0_256_256.dds.phyre"), FhTextureType.GAME_PHYRE_2D);
    internal readonly FhTexture texture_window   = new(Path.Join(DIR_X2_MENU,    "window.dds.phyre"),               FhTextureType.GAME_PHYRE_2D);
    internal readonly FhTexture texture_b_menu1  = new(Path.Join(DIR_X2_MENU,    "b_menu1.dds.phyre"),              FhTextureType.GAME_PHYRE_2D);

    internal readonly Vector2 tex_window_size = new(1024f, 256f);

    internal readonly FhTexture texture_meswin = new(Path.Join(DIR_X_MENU, "meswin.dds.phyre"), FhTextureType.GAME_PHYRE_2D);

    protected override FhTexture[] textures => [
        texture_menuback,
        texture_black0,
        texture_mahojin,
        texture_bk_blue,
        texture_freetex,
        texture_plate,
        texture_window,
        texture_b_menu1,

        texture_meswin,
    ];

    FhGui.DrawPlateConfig plate_config => new(texture_plate) {
        color = 0xFFD3EEF2,
        border_width = 5f * aspect_scale.Y,
        shadow_offset = new Vector2(7f) * aspect_scale,
    };

    FhGui.DrawCursorConfig cursor_config => new(texture_freetex) {
        cursor_size = new Vector2(92f, 55f) * aspect_scale,
        max_offset = 18f * aspect_scale.X,
    };

    private readonly NineSliceHelper window_helper;

    public FhSettingsUiX2() {
        scrollable_settings.visible = SETTINGS_LIST_HEIGHT;

        window_helper = NineSliceHelper.create(
            tex_window_size,
            new(  -2f,  -1f),
            new(1026f, 257f),
            new(   3f,   3f)
        );
    }

    protected override float get_setting_margin(FhSetting setting) {
        ArgumentOutOfRangeException.ThrowIfEqual(setting, displayed_settings);

        if (!try_get_setting_parent(setting, out FhSettingsCategory? parent, out int? index)) {
            throw new UnreachableException();
        }

        return index == parent.settings.Length - 1
            ? SETTING_MARGIN_SIZE + CATEGORY_MARGIN_SIZE
            : SETTING_MARGIN_SIZE;
    }

    // Rendering

    /// <summary>Render the background.</summary>
    protected override void ui_background() {
        if (!texture_menuback  .try_use(out ImTextureRef menuback, out FhTextureMetadata? menuback_meta)
            || !texture_black0 .try_use(out ImTextureRef black0,   out FhTextureMetadata? black0_meta)
            || !texture_mahojin.try_use(out ImTextureRef mahojin,  out FhTextureMetadata? mahojin_meta)
            || !texture_bk_blue.try_use(out ImTextureRef bk_blue,  out FhTextureMetadata? bk_blue_meta)
        ) {
            return;
        }

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

        UV screen_uv = new Rect {
            pos  = new(   0f,    0f),
            size = new(1920f, 1080f),
        }.scale_to_aspect(aspect_helper).as_uv();

        // Draws a scissor over the screen to prevent the mahojin glyph drawing out of bounds
        draw.PushClipRect(screen_uv.p0, screen_uv.p1, false);

        UV menuback_tuv = new Rect {
            pos  = new(  0f,   0f),
            size = new(512f, 512f),
        }.as_uv(menuback_meta.size);

        // Draw the background in 4 chunks, top/bottom, left/right
        Rect menuback_screen = new Rect {
            pos  = new(  0f,   0f),
            size = new(960f, 665f),
        };

        Rect[] menuback_rects = [
            menuback_screen,
            menuback_screen with { pos = new(menuback_screen.size.X, menuback_screen.pos.Y) },
            menuback_screen with { pos = new(menuback_screen.pos.X, menuback_screen.size.Y) },
            menuback_screen with { pos = menuback_screen.size },
        ];

        foreach (Rect rect in menuback_rects) {
            UV suv = rect.scale_to_aspect(aspect_helper).as_uv();
            draw.AddImage(menuback, suv.p0, suv.p1, menuback_tuv.p0, menuback_tuv.p1);
        }

        draw.AddRectFilled(
            screen_uv.p0,
            screen_uv.p1,
            0x40000000
        );

        UV black0_tuv = new Rect {
            pos  = new(   0f,    0f),
            size = new(1024f, 1024f),
        }.as_uv(black0_meta.size);

        draw.AddImage(
            black0,
            screen_uv.p0,
            screen_uv.p1,
            black0_tuv.p0,
            black0_tuv.p1
        );

        UV mahojin_tuv = new Rect {
            pos  = new(   6f,  529f),
            size = new(1508f, 1509f),
        }.as_uv(mahojin_meta.size);

        UV mahojin_suv = new Rect {
            pos  = new(-335f, -422f),
            size = new(1277f, 1279f),
        }.scale_to_aspect(aspect_helper).as_uv();

        // Background glyph (top left)
        draw.AddImage(
            mahojin,
            mahojin_suv.p0,
            mahojin_suv.p1,
            mahojin_tuv.p0,
            mahojin_tuv.p1,
            0x80FFFFFF
        );

        UV bk_blue_tuv = new Rect {
            pos  = new(  0f,   0f),
            size = new(280f, 369f),
        }.as_uv(bk_blue_meta.size);

        UV bk_blue_suv = new Rect {
            pos  = new(1537f,  -2f),
            size = new( 383f, 503f),
        }.scale_to_aspect(aspect_helper).as_uv();

        // Background glyph (top right)
        draw.AddImage(
            bk_blue,
            bk_blue_suv.p0,
            bk_blue_suv.p1,
            bk_blue_tuv.p0,
            bk_blue_tuv.p1
        );

        draw.PopClipRect();
    }

    /// <summary>Render the help text.</summary>
    protected override void ui_help() {
        if (!texture_freetex.try_use(out ImTextureRef freetex, out FhTextureMetadata? freetex_meta)) {
            return;
        }

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

        uint bg_grad_l = 0xFF000000; // black
        uint bg_grad_r = 0x00000000; // transparent black

        // Saving this one as a rect to more easily calculate the text position later
        Rect bg_screen = new Rect {
            pos  = new(   0f, 85f),
            size = new(1920f, 47f),
        }.scale_to_aspect(aspect_helper);

        UV bg_suv = bg_screen.as_uv();

        draw.AddRectFilledMultiColor(
            bg_suv.p0,
            bg_suv.p1,
            bg_grad_l,
            bg_grad_r,
            bg_grad_r,
            bg_grad_l
        );

        uint accent_grad_l = 0xFF006F6F; // yellow
        uint accent_grad_r = 0x00006F6F; // transparent yellow

        UV accent_suv = new Rect {
            pos  = new(   0f, 124f),
            size = new(1920f,   3f),
        }.scale_to_aspect(aspect_helper).as_uv();

        draw.AddRectFilledMultiColor(
            accent_suv.p0,
            accent_suv.p1,
            accent_grad_l,
            accent_grad_r,
            accent_grad_r,
            accent_grad_l
        );

        UV title_tuv = new Rect {
            pos  = new(641f, 576f),
            size = new(142f,  60f),
        }.as_uv(freetex_meta.size);

        UV title_suv = new Rect {
            pos  = new(147f, 81f),
            size = new( 60f, 23f),
        }.scale_to_aspect(aspect_helper).as_uv();

        draw.AddImage(
            freetex,
            title_suv.p0,
            title_suv.p1,
            title_tuv.p0,
            title_tuv.p1
        );

        string text = focus switch {
            UiFocus.MODS     => localize("help.mod_list"),
            UiFocus.MODULES  => localize("help.module_list"),
            UiFocus.SETTINGS => hovered_setting!.desc,

            _ => throw new NotImplementedException(),
        };

        Vector2 text_pos = bg_screen.left + new Vector2(219f, 0f) * aspect_scale;

        FhApi.Gui.draw_text(
            draw,
            text_pos,
            text,
            text_config with { align = Alignment2D.LEFT }
        );
    }

    /// <summary>Renders a mod plate.</summary>
    /// <param name="mod_ctx">The context of the mod to render the plate for.</param>
    /// <param name="global_index">The index of the mod in the mod list.</param>
    /// <param name="local_index">The index of the plate on the screen.</param>
    private void ui_mod(FhModContext mod_ctx, int global_index, int local_index) {
        if (!texture_plate.try_use(out ImTextureRef plate, out FhTextureMetadata? plate_meta)) {
            return;
        }

        Vector2 plate_screen_size = new(475f, 60f);

        float plate_screen_dy = plate_screen_size.Y + 20f;

        Rect plate_screen = new Rect {
            pos  = new(35f, 174f + plate_screen_dy * local_index),
            size = plate_screen_size,
        }.scale_to_aspect(aspect_helper);

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

        FhApi.Gui.draw_x2_plate(
            draw,
            plate_screen,
            local_index,
            plate_config with {
                border_width = 6f * aspect_scale.Y,
            }
        );

        Vector2 text_pos = plate_screen.center;
        text_pos.Y -= 1f;

        Vector2 text_size = FhApi.Gui.draw_text(
            draw,
            text_pos,
            mod_ctx.Manifest.Name,
            text_config with { align = Alignment2D.CENTER }
        );

        if (mouse_hovered(plate_screen) && scrollable_mods.hovered != global_index) {
            FhApi.Audio.play_sound(SOUND_ID_MOVE, ACTION_VOLUME);

            scrollable_mods.hovered = global_index;
        }

        if (global_index == scrollable_mods.hovered) {
            Vector2 cursor_target = text_pos;
            cursor_target.X -= text_size.X / 2f;
            cursor_target.X -= 10f * aspect_scale.X;

            if (cursor_target.X < 60f * aspect_scale.X) {
                cursor_target.X = 60f * aspect_scale.X;
            }

            FhApi.Gui.draw_x2_cursor(
                draw,
                cursor_target,
                cursor_config with { overlap = false }
            );
        }

        if (mouse_clicked(plate_screen)) {
            select_mod(global_index);
        }
    }

    /// <summary>Renders all mod plates.</summary>
    protected override void ui_list_mods() {
        int max_i = int.Min(scrollable_mods.max, scrollable_mods.visible);

        for (int i = 0, mod_i = scrollable_mods.current; i < max_i; i++, mod_i++) {
            ui_mod(settings_map[mod_i].mod, mod_i, i);
        }
    }

    /// <summary>Renders a module plate.</summary>
    /// <param name="module_ctx">The context of the module to render the plate for.</param>
    /// <param name="global_index">The index of the module in the mod list.</param>
    /// <param name="local_index">The index of the plate on the screen.</param>
    private void ui_module(FhModuleContext module_ctx, int global_index, int local_index) {
        if (!texture_plate.try_use(out ImTextureRef plate, out FhTextureMetadata? plate_meta)) {
            return;
        }

        Vector2 plate_screen_size = new(415f, 60f);

        float plate_screen_dy = plate_screen_size.Y + 10f;

        Rect plate_screen = new Rect {
            pos  = new(95f, 179f + plate_screen_dy * local_index),
            size = plate_screen_size,
        }.scale_to_aspect(aspect_helper);

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

        FhApi.Gui.draw_x2_plate(
            draw,
            plate_screen,
            local_index + 1,
            plate_config with { color = 0xFFC6B1AF }
        );

        draw.PushClipRect(plate_screen.top_left, plate_screen.bottom_right);

        Vector2 text_pos = plate_screen.center;
        text_pos.Y -= 1f;

        if (!FhInternal.Settings.try_get_settings(module_ctx.Module, out FhSettingsCategory? settings)) {
            return;
        }

        string module_name = settings.name;

        Vector2 text_size = FhApi.Gui.draw_text(
            draw,
            text_pos,
            module_name,
            text_config with { align = Alignment2D.CENTER }
        );

        draw.PopClipRect();

        if (focus == UiFocus.MODULES
            && mouse_hovered(plate_screen)
            && scrollable_modules.hovered != global_index
        ) {
            FhApi.Audio.play_sound(SOUND_ID_MOVE, ACTION_VOLUME);

            hover_module(global_index);
        }

        if (global_index == scrollable_modules.hovered) {
            Vector2 cursor_target = text_pos;
            cursor_target.X -= text_size.X / 2f;
            cursor_target.X -= 10f * aspect_scale.X;

            if (cursor_target.X < 60f * aspect_scale.X) {
                cursor_target.X = 60f * aspect_scale.X;
            }

            FhApi.Gui.draw_x2_cursor(
                draw,
                cursor_target,
                cursor_config with { overlap = false }
            );
        }

        if (focus == UiFocus.MODULES && mouse_clicked(plate_screen)) {
            if (settings.settings.Length == 0) {
                FhApi.Audio.play_sound(SOUND_ID_DISABLED);
                return;
            }

            select_module(global_index);
        }
    }

    /// <summary>Renders all module plates.</summary>
    protected override void ui_list_modules() {
        ui_mod(selected_mod, scrollable_mods.hovered, 0);

        //TODO: Move this line to when a mod is selected
        scrollable_modules.max = selected_modules.Count;

        int max_i = int.Min(scrollable_modules.max, scrollable_modules.visible);

        for (int i = 1, module_i = scrollable_modules.current; i < max_i + 1; i++, module_i++) {
            ui_module(selected_modules[module_i], module_i, i);
        }
    }

    protected override bool get_setting_renderer(FhSetting setting, [NotNullWhen(true)] out SettingRenderer? renderer) {
        //TODO: Simplify once FhSetting is marked `closed`
        renderer = 0 switch {
            _ when setting is FhSettingsCategory     => Renderer_Category     .instance,
            _ when setting is FhSettingToggle        => Renderer_Toggle       .instance,
            _ when setting is FhSettingNumber        => Renderer_Number       .instance,
            _ when setting is FhSettingEnumChoice    => Renderer_EnumChoice   .instance,
            _ when setting is FhSettingDynamicChoice => Renderer_DynamicChoice.instance,
            _ => null,
        };

        return renderer != null;
    }

    private void ui_setting(FhSetting setting, Rect outer_bounds) {
        if (!get_setting_renderer(setting, out SettingRenderer? renderer)) {
            Rect debug_bounds = new() {
                pos  = new(610f, 204f + setting_y),
                size = new(outer_bounds.size.X, 40f),
            };

            FhApi.Gui.draw_text(
                ImGui.GetBackgroundDrawList(),
                debug_bounds.scale_to_aspect(aspect_helper).center,
                $"Renderer not found for {setting.GetType()}.",
                text_config with { align = Alignment2D.CENTER }
            );

            setting_y += 30f;

            return;
        }

        float indent_size = int.Min(indent_level, INDENT_MAX) * INDENT_SIZE;

        Vector2 pos = new(610f, 204f);
        pos.X += indent_size;
        pos.Y += setting_y;

        if (pos.Y > outer_bounds.bottom.Y) {
            return;
        }

        Vector2 size = renderer.get_size(this);

        if (size.X == 0f || size.X + pos.X > outer_bounds.right.X) {
            size.X = outer_bounds.size.X - indent_size;
        }

        Rect bounds = new() {
            pos  = pos,
            size = size,
        };

        if (bounds.bottom.Y >= outer_bounds.top.Y) {
            ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

            Rect scaled_bounds       = bounds      .scale_to_aspect(aspect_helper);
            Rect scaled_outer_bounds = outer_bounds.scale_to_aspect(aspect_helper);

            draw.PushClipRect(scaled_bounds      .top_left, scaled_bounds      .bottom_right);
            draw.PushClipRect(scaled_outer_bounds.top_left, scaled_outer_bounds.bottom_right);

            renderer.render(this, setting, bounds);

            draw.PopClipRect();
            draw.PopClipRect();

            if (focus == UiFocus.SETTINGS
                && mouse_hovered(scaled_bounds)
                && hovered_setting != setting
                && bounds.bottom.Y - SETTING_HOVER_MARGIN >= outer_bounds.top.Y
                && bounds.top.Y + SETTING_HOVER_MARGIN <= outer_bounds.bottom.Y
            ) {
                hovered_setting = setting;
                ensure_setting_visible(hovered_setting);
            }

            if (setting == hovered_setting) {
                FhApi.Gui.draw_x2_cursor(
                    draw,
                    scaled_bounds.left,
                    cursor_config
                );
            }
        }

        setting_idx++;
        setting_y += size.Y + SETTING_MARGIN_SIZE;

        if (setting is FhSettingsCategory category && !category.collapsed) {
            indent();

            foreach (FhSetting inner_setting in category.settings) {
                ui_setting(inner_setting, outer_bounds);
            }

            unindent();

            setting_y += CATEGORY_MARGIN_SIZE;
        }
    }

    protected override void ui_list_settings() {
        // Debugging
        if (displayed_settings == null) {
            FhInternal.Settings.try_get_settings(selected_module.Module, out displayed_settings);
        }

        if (displayed_settings == null) return;

        indent_level = 0;
        setting_y    = 0f;
        setting_idx  = 0;

        Rect bounds = new() {
            pos  = new( 610f, 204f),
            size = new(1100f, SETTINGS_LIST_HEIGHT),
        };

        float clip_start = scrollable_settings.get_clip_start();
        float clip_end   = scrollable_settings.get_clip_end();

        foreach (FhSetting setting in displayed_settings.settings) {
            float top    = calculate_setting_top(setting);
            float height = get_setting_height(setting);

            // off-screen on the top
            if (top + height < clip_start)
                continue;

            // off-screen on the bottom
            if (top > clip_end)
                continue;

            if (setting_y == 0f && top < scrollable_settings.get_clip_start()) {
                setting_y = top - scrollable_settings.get_clip_start();
            }

            ui_setting(setting, bounds);
        }
    }

    /// <summary>Renders all scrollbars.</summary>
    protected override void ui_scrollbars() {
        Rect scrollbar_mods = new() {
            pos  = new(530f, 202f),
            size = new( 15f, 784f),
        };

        Rect scrollbar_settings = new() {
            pos  = new(1730f, 202f),
            size = new(  15f, SETTINGS_LIST_HEIGHT),
        };

        if (focus == UiFocus.MODS) {
            ui_scrollbar(scrollable_mods, scrollbar_mods);
            return;
        }

        ui_scrollbar(scrollable_modules,  scrollbar_mods);
        ui_scrollbar(scrollable_settings, scrollbar_settings);
    }

    protected override void ui_scrollbar_direct<T>(ref ScrollbarData<T> data) {
        if (!texture_b_menu1.try_use(out ImTextureRef b_menu1, out FhTextureMetadata? b_menu1_meta)) {
            return;
        }

        uint track_color = 0xFF010101;
        uint thumb_color = 0xFFFCFCFC;

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();

        draw.AddRectFilled(
            data.bounds_track.top_left,
            data.bounds_track.bottom_right,
            track_color
        );

        draw.AddRectFilled(
            data.bounds_thumb.top_left,
            data.bounds_thumb.bottom_right,
            thumb_color
        );

        UV triangle_top_suv    = data.bounds_arrow_begin.as_uv();
        UV triangle_bottom_suv = data.bounds_arrow_end  .as_uv();

        UV triangle_tuv = new Rect {
            pos  = new(965f, 913f),
            size = new( 54f,  30f),
        }.as_uv(b_menu1_meta.size);

        draw.AddImage(
            b_menu1,
            triangle_top_suv.p0,
            triangle_top_suv.p1,
            triangle_tuv.p1,
            triangle_tuv.p0,
            !data.at_top ? 0xFFFFFFFF : 0x90D0D0D0
        );

        draw.AddImage(
            b_menu1,
            triangle_bottom_suv.p0,
            triangle_bottom_suv.p1,
            triangle_tuv.p0,
            triangle_tuv.p1,
            !data.at_bottom ? 0xFFFFFFFF : 0x90D0D0D0
        );
    }
}
