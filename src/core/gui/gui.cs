// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Gui;

/// <summary>
///     Fonts, style, and helper functions for user interfaces in Fahrenheit.
/// </summary>
public unsafe partial class FhGui {

    // Fonts for standardized style across Fahrenheit
    public ImFontPtr FONT_DEFAULT { get; internal set; }
    public ImFontPtr FONT_JP      { get; internal set; }
    public ImFontPtr FONT_KR      { get; internal set; }
    public ImFontPtr FONT_CH_S    { get; internal set; }
    public ImFontPtr FONT_CH_T    { get; internal set; }

    public struct DrawTextConfig {
        /// <summary>The size of the text.</summary>
        public float font_size = 11f;

        /// <summary>The color of the text, in the format 0xAABBGGRR, i.e. RGBA8.</summary>
        public uint color = 0xFFFFFFFF;

        /// <summary>Whether a shadow should be drawn under the text.</summary>
        public bool draw_shadow = true;

        /// <summary>The alignment of the text inside the available content region.</summary>
        public Alignment2D align = Alignment2D.TOP_LEFT;

        /// <summary>Whether text position debugging helpers should be drawn.</summary>
        public bool draw_debug_helpers = false;

        public DrawTextConfig() { }
    }

    public struct DrawCursorConfig {
        /// <summary>The texture to draw.</summary>
        public FhTexture texture;

        /// <summary>The size of the cursor.</summary>
        public Vector2 cursor_size = new Vector2(92f, 55f);

        /// <summary>The maximum distance for the cursor to travel.</summary>
        public float max_offset = 16f;

        /// <summary>Whether the cursor slightly overlaps its target.</summary>
        public bool overlap = true;

        public DrawCursorConfig(FhTexture cursor_texture) {
            texture = cursor_texture;
        }
    }

    private void _init_fonts() {
        ImGuiIOPtr io        = ImGui.GetIO();
        string     dir_fonts = Path.Join(FhEnvironment.Finder.Binaries.FullName, "resources", "fonts");

        /* [fkelava 04/08/26 00:33]
         * https://github.com/HexaEngine/Hexa.NET.ImGui/issues/118
         * `new ImFontConfig()` does not work as expected due to technical limitations.
         *
         * The workaround is to call the native constructor and explicitly destroy after use.
         */

        ImFontConfigPtr font_config = ImGui.ImFontConfig();
        font_config.MergeMode = true;

        FONT_DEFAULT = io.Fonts.AddFontFromFileTTF(Path.Join(dir_fonts, "NotoSans-Regular.ttf"),   20f);
        FONT_JP      = io.Fonts.AddFontFromFileTTF(Path.Join(dir_fonts, "NotoSansJP-Regular.ttf"), 20f, font_config);
        FONT_KR      = io.Fonts.AddFontFromFileTTF(Path.Join(dir_fonts, "NotoSansKR-Regular.ttf"), 20f, font_config);
        FONT_CH_S    = io.Fonts.AddFontFromFileTTF(Path.Join(dir_fonts, "NotoSansSC-Regular.ttf"), 20f, font_config);
        FONT_CH_T    = io.Fonts.AddFontFromFileTTF(Path.Join(dir_fonts, "NotoSansTC-Regular.ttf"), 20f, font_config);

        font_config.Destroy();
    }

    //TODO: Reorganize the helpers into multiple sections/files:
    //      - Input
    //      - DrawList
    //      - High-level

    public readonly ImGuiWindowFlags WINDOW_FLAGS_FULLSCREEN =
            ImGuiWindowFlags.NoDecoration
          | ImGuiWindowFlags.NoMove
          | ImGuiWindowFlags.NoResize
          | ImGuiWindowFlags.NoBringToFrontOnFocus
          | ImGuiWindowFlags.NoNavFocus;

    /// <summary>The current display size.</summary>
    public Vector2 display_size => ImGui.GetMainViewport().WorkSize;

    //TODO: Change these keys arrays to private and add ReadOnlySpan accessors
    public ImGuiKey[] keys_up => [
        ImGuiKey.W,
        ImGuiKey.UpArrow,
        ImGuiKey.GamepadDpadUp,
        ImGuiKey.GamepadLStickUp,
    ];

    public ImGuiKey[] keys_down => [
        ImGuiKey.S,
        ImGuiKey.DownArrow,
        ImGuiKey.GamepadDpadDown,
        ImGuiKey.GamepadLStickDown,
    ];

    public ImGuiKey[] keys_left => [
        ImGuiKey.A,
        ImGuiKey.LeftArrow,
        ImGuiKey.GamepadDpadLeft,
        ImGuiKey.GamepadLStickLeft,
    ];

    public ImGuiKey[] keys_right => [
        ImGuiKey.D,
        ImGuiKey.RightArrow,
        ImGuiKey.GamepadDpadRight,
        ImGuiKey.GamepadLStickRight,
    ];

    public ImGuiKey[] keys_confirm => [
        ImGuiKey.Enter,
        FhGlobal.lang_id == FhLangId.Japanese
            ? ImGuiKey.GamepadFaceRight
            : ImGuiKey.GamepadFaceDown,
    ];

    public ImGuiKey[] keys_cancel => [
        ImGuiKey.Escape,
        ImGuiKey.Backspace,
        FhGlobal.lang_id == FhLangId.Japanese
            ? ImGuiKey.GamepadFaceDown
            : ImGuiKey.GamepadFaceRight,
    ];

    /// <summary>
    /// Initialize values that require ImGui to be running. Called by Runtime.
    /// </summary>
    internal void init(FhGuiThemes? theme = null) {
        _init_fonts();
        _init_style(theme ?? FhGuiThemes.CLASSIC_FF);
    }

    /// <summary>Check whether any of the specified keys were pressed.</summary>
    /// <param name="keys">Set of keys to be checked.</param>
    /// <param name="repeat">Whether the method should repeatedly return <c>true</c> for held inputs.</param>
    /// <returns>Whether any of the keys were pressed.</returns>
    public bool is_any_pressed(ReadOnlySpan<ImGuiKey> keys, bool repeat = false) {
        foreach (ImGuiKey key in keys) {
            if (ImGui.IsKeyPressed(key, repeat)) {
                return true;
            }
        }

        return false;
    }

    /// <summary>Check whether any of the specified keys were held down.</summary>
    /// <param name="keys">Set of keys to be checked.</param>
    /// <returns>Whether any of the keys were held down.</returns>
    public bool is_any_down(ReadOnlySpan<ImGuiKey> keys) {
        foreach (ImGuiKey key in keys) {
            if (ImGui.IsKeyDown(key)) {
                return true;
            }
        }

        return false;
    }

    /// <summary>Check whether any of the specified keys were released.</summary>
    /// <param name="keys">Set of keys to be checked.</param>
    /// <returns>Whether any of the keys were released.</returns>
    public bool is_any_released(ReadOnlySpan<ImGuiKey> keys) {
        foreach (ImGuiKey key in keys) {
            if (ImGui.IsKeyReleased(key)) {
                return true;
            }
        }

        return false;
    }

    /// <summary>Detect whether the mouse cursor is hovering over a specified rectangle.</summary>
    /// <param name="rect">The rect describing an area of the game window to detect the mouse cursor over.</param>
    /// <param name="require_movement">
    ///     Whether the method should return <c>false</c> if the mouse is not moving.
    /// </param>
    /// <param name="respect_want_capture">
    ///     Whether the method should return <c>false</c> if something else is capturing mouse input.
    /// </param>
    /// <returns>Whether the mouse cursor is hovering the specified rectangle.</returns>
    public bool mouse_hovering(
        Rect rect,
        bool require_movement     = false,
        bool respect_want_capture = true
    ) {
        return (!respect_want_capture || !ImGui.GetIO().WantCaptureMouse)
            && (!require_movement     || ImGui.GetIO().MouseDelta.LengthSquared() > 0)
            && ImGui.IsMouseHoveringRect(rect.pos, rect.pos + rect.size, false);
    }

    /// <summary>Detect whether the user clicked on a specified rectangle.</summary>
    /// <param name="rect">The rect describing an area of the game window to detect mouse clicks on.</param>
    /// <param name="button">The button of the mouse to detect clicks of.</param>
    /// <param name="repeat">Whether the method should repeatedly return <c>true</c> for held inputs.</param>
    /// <param name="respect_want_capture">
    ///     Whether the method should return <c>false</c> if something else is capturing mouse input.
    /// </param>
    /// <returns>Whether the user clicked with the button on the specified rectangle.</returns>
    public bool mouse_clicked(
        Rect             rect,
        ImGuiMouseButton button               = ImGuiMouseButton.Left,
        bool             repeat               = false,
        bool             respect_want_capture = true
    ) {
        return (!respect_want_capture || !ImGui.GetIO().WantCaptureMouse)
            && ImGui.IsMouseHoveringRect(rect.pos, rect.pos + rect.size, false)
            && ImGui.IsMouseClicked(button, repeat);
    }

    /// <summary>
    ///     Draw text with a given size, alignment, and color.
    ///     Optionally, draws a shadow under the text.
    /// </summary>
    /// <remarks>
    ///     The alignment will use the entire available content region to determine center and end positions.
    /// </remarks>
    /// <param name="text">The text to be drawn.</param>
    /// <param name="config">The configuration to draw the text with.</param>
    public void draw_text(
        string         text,
        DrawTextConfig config
    ) {
        Vector2 position = ImGui.GetContentRegionAvail();

        position.X = config.align.h switch {
            Alignment.BEGIN  => 0f,
            Alignment.CENTER => position.X / 2f,
            Alignment.END    => position.X,

            _ => throw new NotImplementedException(),
        };

        position.Y = config.align.v switch {
            Alignment.BEGIN  => 0f,
            Alignment.CENTER => position.Y / 2f,
            Alignment.END    => position.Y,

            _ => throw new NotImplementedException(),
        };

        position += ImGui.GetCursorPos();

        // Instead of repeating the text alignment logic here using ImGui.SetCursorPos,
        // we call through to the draw list variant with the window's draw list.
        draw_text(
            ImGui.GetWindowDrawList(),
            position,
            text,
            config
        );
    }

    /// <summary>
    ///     Draw text with a given size, alignment, and color at some position in a draw list.
    ///     Optionally, draws a shadow under the text.
    /// </summary>
    /// <remarks>
    ///     The text will be aligned relative to the position. For example:
    ///     <ul>
    ///         <li>Text aligned to (BEGIN, BEGIN) will be drawn with its top-left corner at the position.</li>
    ///         <li>Text aligned to (CENTER, CENTER) will be drawn with its center at the position.</li>
    ///         <li>Text aligned to (END, END) will be drawn with its bottom-right corner at the position.</li>
    ///     </ul>
    /// </remarks>
    /// <param name="draw_list">The draw list to add the text to.</param>
    /// <param name="position">The position to draw the text at.</param>
    /// <param name="text">The text to be drawn.</param>
    /// <param name="config">The configuration to draw the text with.</param>
    /// <returns>The size of the drawn text.</returns>
    /// <seealso cref="ImGui.GetWindowDrawList()"/>
    /// <seealso cref="ImGui.GetBackgroundDrawList()"/>
    /// <seealso cref="ImGui.GetForegroundDrawList()"/>
    public Vector2 draw_text(
        ImDrawListPtr  draw_list,
        Vector2        position,
        string         text,
        DrawTextConfig config
    ) {
        ImGui.PushFont(null, config.font_size);

        Vector2 text_size = ImGui.CalcTextSize(text);

        Rect text_bounds = new() { pos = position };
        text_bounds = text_bounds.expand(text_size, config.align);

        ReadOnlySpan<char> text_span = text;
                Span<byte> text_u8   = stackalloc byte[1024];

        float line_y      = text_bounds.top_left.Y;
        float line_height = ImGui.GetTextLineHeightWithSpacing();

        foreach (ReadOnlySpan<char> text_segment in text_span.EnumerateLines()) {
            text_u8.Clear();

            Encoding.UTF8.GetBytes(text_segment, text_u8);

            Vector2 line_size = ImGui.CalcTextSize(text_u8);

            float line_x = position.X - config.align.h switch {
                Alignment.BEGIN  => 0f,
                Alignment.CENTER => line_size.X / 2f,
                Alignment.END    => line_size.X,

                _ => throw new NotImplementedException(),
            };

            Vector2 line_pos = new(line_x, line_y);
            line_y += line_height;

            if (config.draw_shadow) {
                // Use the alpha from the provided color
                uint shadow_color = 0 | (config.color & 0xFF000000);

                draw_list.AddText(line_pos + new Vector2(2f), shadow_color, text_u8);
            }

            draw_list.AddText(line_pos, config.color, text_u8);

            if (config.draw_debug_helpers) {
                draw_list.AddCircle(line_pos, 3f, 0xFF00FFFF, 4);
            }
        }

        ImGui.PopFont();

        if (config.draw_debug_helpers) {
            draw_list.AddRect(text_bounds.top_left, text_bounds.bottom_right, 0xFFFFFF00, 0f, 1f);
            draw_list.AddCircle(position, 3f, 0xFF0000FF, 4);
        }

        return text_size;
    }

    /// <summary>Draw a filled triangle with a gradient to the given draw list.</summary>
    /// <param name="draw_list">The draw list to draw the triangle to.</param>
    /// <param name="bounds">The bounding box of the desired triangle.</param>
    /// <param name="direction">The cardinal direction the triangle should point in.</param>
    /// <param name="color_base_l">The color of the left point of the base of the triangle.</param>
    /// <param name="color_base_r">The color of the right point of the base of the triangle.</param>
    /// <param name="color_peak">The color of the top point of the triangle.</param>
    /// <seealso cref="ImGui.GetWindowDrawList()"/>
    /// <seealso cref="ImGui.GetBackgroundDrawList()"/>
    /// <seealso cref="ImGui.GetForegroundDrawList()"/>
    public void draw_triangle_gradient(
        ImDrawListPtr     draw_list,
        Rect              bounds,
        GradientDirection direction,
        uint              color_base_l,
        uint              color_base_r,
        uint              color_peak
    ) {
        if (((color_base_l | color_base_r | color_peak) & 0xFF000000) == 0) {
            return;
        }

        Vector2 uv = draw_list.Data.TexUvWhitePixel;

        draw_list.PrimReserve(3, 3);

        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 0));
        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 1));
        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 2));

        Vector2 peak = direction switch {
            GradientDirection.UP    => bounds.top,
            GradientDirection.RIGHT => bounds.right,
            GradientDirection.DOWN  => bounds.bottom,
            GradientDirection.LEFT  => bounds.left,

            _ => throw new UnreachableException(),
        };

        Vector2 base_l = direction switch {
            GradientDirection.UP    => bounds.bottom_left,
            GradientDirection.RIGHT => bounds.top_left,
            GradientDirection.DOWN  => bounds.top_right,
            GradientDirection.LEFT  => bounds.bottom_right,

            _ => throw new UnreachableException(),
        };

        Vector2 base_r = direction switch {
            GradientDirection.UP    => bounds.bottom_right,
            GradientDirection.RIGHT => bounds.bottom_left,
            GradientDirection.DOWN  => bounds.top_left,
            GradientDirection.LEFT  => bounds.top_right,

            _ => throw new UnreachableException(),
        };

        draw_list.PrimWriteVtx(peak  , uv, color_peak);
        draw_list.PrimWriteVtx(base_l, uv, color_base_l);
        draw_list.PrimWriteVtx(base_r, uv, color_base_r);
    }

    private void draw_rectangle_gradient_up(
        ImDrawListPtr              draw_list,
        Rect                       bounds,
        ReadOnlySpan<GradientStep> steps
    ) {
        for (int i = 1; i < steps.Length; i++)  {
            GradientStep step1 = steps[i - 1];
            GradientStep step2 = steps[i];

            Rect step_bounds = new() {
                pos  = Vector2.Lerp(bounds.bottom_left, bounds.top_left, step1.progress),
                size = bounds.size with {
                    Y = bounds.size.Y * (step2.progress - step1.progress),
                },
            };

            draw_list.AddRectFilledMultiColor(
                step_bounds.top_left,
                step_bounds.bottom_right,
                step2.color_a,
                step2.color_b,
                step1.color_b,
                step1.color_a
            );
        }
    }

    private void draw_rectangle_gradient_right(
        ImDrawListPtr              draw_list,
        Rect                       bounds,
        ReadOnlySpan<GradientStep> steps
    ) {
        for (int i = 1; i < steps.Length; i++)  {
            GradientStep step1 = steps[i - 1];
            GradientStep step2 = steps[i];

            Rect step_bounds = new() {
                pos  = Vector2.Lerp(bounds.top_left, bounds.top_right, step1.progress),
                size = bounds.size with {
                    X = bounds.size.X * (step2.progress - step1.progress),
                },
            };

            draw_list.AddRectFilledMultiColor(
                step_bounds.top_left,
                step_bounds.bottom_right,
                step1.color_a,
                step2.color_a,
                step2.color_b,
                step1.color_b
            );
        }
    }

    private void draw_rectangle_gradient_down(
        ImDrawListPtr              draw_list,
        Rect                       bounds,
        ReadOnlySpan<GradientStep> steps
    ) {
        for (int i = 1; i < steps.Length; i++)  {
            GradientStep step1 = steps[i - 1];
            GradientStep step2 = steps[i];

            Rect step_bounds = new() {
                pos  = Vector2.Lerp(bounds.top_left, bounds.bottom_left, step1.progress),
                size = bounds.size with {
                    Y = bounds.size.Y * (step2.progress - step1.progress),
                },
            };

            draw_list.AddRectFilledMultiColor(
                step_bounds.top_left,
                step_bounds.bottom_right,
                step1.color_b,
                step1.color_a,
                step2.color_a,
                step2.color_b
            );
        }
    }

    private void draw_rectangle_gradient_left(
        ImDrawListPtr              draw_list,
        Rect                       bounds,
        ReadOnlySpan<GradientStep> steps
    ) {
        for (int i = 1; i < steps.Length; i++)  {
            GradientStep step1 = steps[i - 1];
            GradientStep step2 = steps[i];

            Rect step_bounds = new() {
                pos  = Vector2.Lerp(bounds.top_right, bounds.top_left, step1.progress),
                size = bounds.size with {
                    X = bounds.size.X * (step2.progress - step1.progress),
                },
            };

            draw_list.AddRectFilledMultiColor(
                step_bounds.top_left,
                step_bounds.bottom_right,
                step2.color_b,
                step1.color_b,
                step1.color_a,
                step2.color_a
            );
        }
    }

    public void draw_rectangle_gradient(
        ImDrawListPtr              draw_list,
        Rect                       bounds,
        GradientDirection          direction,
        ReadOnlySpan<GradientStep> steps
    ) {
        ArgumentOutOfRangeException.ThrowIfLessThan(steps.Length, 1);

        List<GradientStep> full_steps = [ .. steps ];

        if (steps[0].progress != 0f)
            full_steps.Insert(0, steps[0] with { progress = 0f });

        if (steps[^1].progress != 1f)
            full_steps.Add(steps[^1] with { progress = 1f });

        ReadOnlySpan<GradientStep> gradient_steps = CollectionsMarshal.AsSpan(full_steps);

        switch (direction) {
            case GradientDirection.UP:    draw_rectangle_gradient_up   (draw_list, bounds, gradient_steps); break;
            case GradientDirection.RIGHT: draw_rectangle_gradient_right(draw_list, bounds, gradient_steps); break;
            case GradientDirection.DOWN:  draw_rectangle_gradient_down (draw_list, bounds, gradient_steps); break;
            case GradientDirection.LEFT:  draw_rectangle_gradient_left (draw_list, bounds, gradient_steps); break;

            default: throw new UnreachableException();
        }
    }

    public void draw_quad_gradient(
        ImDrawListPtr draw_list,
        Vector2[]     points,
        uint[]        colors
    ) {
        ArgumentOutOfRangeException.ThrowIfNotEqual(points.Length, 4);
        ArgumentOutOfRangeException.ThrowIfNotEqual(colors.Length, 4);

        // Return early if all colors are transparent
        for (int i = 0; i < 4; i++) {
            if ((colors[i] & 0xFF000000) != 0) break;
            if (i == 3) return;
        }

        Vector2 uv = draw_list.Data.TexUvWhitePixel;

        draw_list.PrimReserve(6, 4);

        /*       0 ----- 1
         *      /       /
         *     /       /
         *    /       /
         *   2 ----- 3
         */

        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 0));
        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 1));
        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 2));

        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 1));
        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 2));
        draw_list.PrimWriteIdx((ushort)(draw_list.VtxCurrentIdx + 3));

        for (int i = 0; i < 4; i++) {
            draw_list.PrimWriteVtx(points[i], uv, colors[i]);
        }
    }

    public void draw_image_gradient(
        ImDrawListPtr draw_list,
        FhTexture     image,
        Rect          screen_bounds,
        UV            texture_bounds,
        uint          color_tl,
        uint          color_tr,
        uint          color_br,
        uint          color_bl
    ) {
        if (((color_tl | color_tr | color_br | color_bl) & 0xFF000000) == 0) {
            return;
        }

        if (!image.try_use(out ImTextureRef tex, out _)) {
            return;
        }

        draw_list.PushTexture(tex);
        draw_list.PrimReserve(6, 4);

        ushort idx = (ushort) draw_list.VtxCurrentIdx;

        draw_list.PrimWriteIdx((ushort) (idx + 0));
        draw_list.PrimWriteIdx((ushort) (idx + 1));
        draw_list.PrimWriteIdx((ushort) (idx + 2));
        draw_list.PrimWriteIdx((ushort) (idx + 0));
        draw_list.PrimWriteIdx((ushort) (idx + 2));
        draw_list.PrimWriteIdx((ushort) (idx + 3));

        Vector2 tex_tl = new(texture_bounds.p0.X, texture_bounds.p0.Y);
        Vector2 tex_tr = new(texture_bounds.p1.X, texture_bounds.p0.Y);
        Vector2 tex_br = new(texture_bounds.p1.X, texture_bounds.p1.Y);
        Vector2 tex_bl = new(texture_bounds.p0.X, texture_bounds.p1.Y);

        draw_list.PrimWriteVtx(screen_bounds.top_left,     tex_tl, color_tl);
        draw_list.PrimWriteVtx(screen_bounds.top_right,    tex_tr, color_tr);
        draw_list.PrimWriteVtx(screen_bounds.bottom_right, tex_br, color_br);
        draw_list.PrimWriteVtx(screen_bounds.bottom_left,  tex_bl, color_bl);

        draw_list.PopTexture();
    }
}
