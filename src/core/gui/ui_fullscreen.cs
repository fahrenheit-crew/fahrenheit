// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Gui;

public abstract class FhFullscreenUi : FhModule {
    /// <summary>The ratio between the current and reference display sizes.</summary>
    /// <example>
    ///     To scale a rectangle from the reference size to the display size,
    ///     we can use the <c>Rect.scale_raw</c> method.
    ///     <code>
    ///     Rect rect = new Rect {
    ///         pos  = pos,
    ///         size = size,
    ///     };
    ///
    ///     Rect rect_scaled     = rect       .scale_raw(scale_factor);
    ///     UV   rect_screen_uvs = rect_scaled.as_uv();
    ///     </code>
    ///
    ///     To scale a font size, we should use only the vertical scale factor:
    ///     <code>
    ///     float font_size = 36f * scale_factor.Y;
    ///     </code>
    /// </example>
    protected Vector2 display_scale => FhApi.Gui.display_size / get_ref_size();

    /// <summary>The ratio between the game's forced 16:9 aspect ratio and reference display sizes.</summary>
    protected Vector2 aspect_scale => FhApi.Gui.aspect_helper.size;

    /// <summary>The scale for font sizes at the game's forced 16:9 aspect ratio.</summary>
    protected float font_scale => float.Min(aspect_scale.X, aspect_scale.Y);

    // TODO: Strongly re-evaluate. This is a hack and a half. We should do this once at boot, but for that
    // we need to change how `FhApi.Gui.display_size` works.
    internal virtual void post_open_menu(EventArgs e) => FhApi.Gui.calc_aspect_helper();

    public sealed override void render_imgui() { }

    /// <summary>Retrieve the reference size that is used by the UI.</summary>
    /// <remarks>
    ///     On-screen coordinates used in the UI should first be expressed
    ///     within these bounds, then scaled by <see cref="display_scale"/>.
    /// </remarks>
    /// <returns>The reference size used by the UI.</returns>
    protected abstract Vector2 get_ref_size();

    /// <summary>Render the UI.</summary>
    protected internal abstract void render_ui();
}
