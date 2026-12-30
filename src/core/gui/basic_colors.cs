// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Gui;

/// <summary>
/// The 16 basic colors: CSS 1-2.0, HTML 3.2-4 and the Windows VGA palette share these names and values.
/// </summary>
/// <remarks>
///     Source: https://en.wikipedia.org/wiki/Web_colors#Basic_colors
///     Note: These are the values the web standards took from the Windows 16-color palette.
/// </remarks>
public static class BasicColors {
    public static readonly Color Transparent = Color.from_argb( 0, 255,  255, 255);
    public static readonly Color Black       = Color.from_rgb(  0,   0,   0);
    public static readonly Color Silver      = Color.from_rgb(192, 192, 192);
    public static readonly Color Gray        = Color.from_rgb(128, 128, 128);
    public static readonly Color White       = Color.from_rgb(255, 255, 255);
    public static readonly Color Maroon      = Color.from_rgb(128,   0,   0);
    public static readonly Color Red         = Color.from_rgb(255,   0,   0);
    public static readonly Color Purple      = Color.from_rgb(128,   0, 128);
    public static readonly Color Fuchsia     = Color.from_rgb(255,   0, 255);
    public static readonly Color Green       = Color.from_rgb(  0, 128,   0);
    public static readonly Color Lime        = Color.from_rgb(  0, 255,   0);
    public static readonly Color Olive       = Color.from_rgb(128, 128,   0);
    public static readonly Color Yellow      = Color.from_rgb(255, 255,   0);
    public static readonly Color Navy        = Color.from_rgb(  0,   0, 128);
    public static readonly Color Blue        = Color.from_rgb(  0,   0, 255);
    public static readonly Color Teal        = Color.from_rgb(  0, 128, 128);
    public static readonly Color Aqua        = Color.from_rgb(  0, 255, 255);

    /// <summary>All 16 colors with their names, in standard order.</summary>
    public static readonly (string name, Color color)[] All = [
        ("transparent", Transparent),
        ("black",   Black),
        ("silver",  Silver),
        ("gray",    Gray),
        ("white",   White),
        ("maroon",  Maroon),
        ("red",     Red),
        ("purple",  Purple),
        ("fuchsia", Fuchsia),
        ("green",   Green),
        ("lime",    Lime),
        ("olive",   Olive),
        ("yellow",  Yellow),
        ("navy",    Navy),
        ("blue",    Blue),
        ("teal",    Teal),
        ("aqua",    Aqua),
    ];
}
