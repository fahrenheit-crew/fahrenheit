// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Gui;

public partial class FhGui {

    /// <summary>The helper used to scale Rects to the game's forced 16:9 aspect ratio.</summary>
    /// <remarks>The global aspect helper assumes a reference size of 1920 x 1080 pixels.</remarks>
    public Rect aspect_helper { get; internal set; }

    /// <summary>
    ///     Recalculates the global aspect helper.
    /// </summary>
    internal void calc_aspect_helper() {
        Rect temp = new();

        Vector2 window_size   = FhApi.Gui.display_size;
        float   window_aspect = window_size.X / window_size.Y;
        float   target_aspect = 16f / 9f;

        if (float.Abs(window_aspect - target_aspect) > 0.0001f) {
            temp.size = window_aspect > target_aspect
                ? window_size with { X = window_size.Y * target_aspect }
                : window_size with { Y = window_size.X / target_aspect };

            temp.pos  = (window_size - temp.size) / 2f;
        }
        else {
            temp.size = window_size;
            temp.pos  = Vector2.Zero;
        }

        /* [fkelava 14/12/26 23:17]
         * For the moment, the global aspect helper is fixed on a 1080p resolution.
         *
         * This simplification is unique to this call site only.
         */

        temp.size /= new Vector2(1920f, 1080f);

        aspect_helper = temp;
    }

}
