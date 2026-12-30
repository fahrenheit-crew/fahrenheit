// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Gui;

public struct Color {
    private byte alpha, red, green, blue;

    // Normalized channel values in range 0..1.
    public float a => alpha / 255f;
    public float r => red   / 255f;
    public float g => green / 255f;
    public float b => blue  / 255f;

    public byte a8 => alpha;
    public byte r8 => red;
    public byte g8 => green;
    public byte b8 => blue;

    /// <summary>
    /// Create a new instance of a color using bytes. Alpha set to 100% (no opacity).
    /// </summary>
    /// <param name="r">Red</param>
    /// <param name="g">Green</param>
    /// <param name="b">Blue</param>
    public static Color from_rgb(byte r, byte g, byte b) {
        return new Color {
            alpha = 255,
            red = r,
            green = g,
            blue = b
        };
    }

    /// <summary>
    /// Create a new instances of a color using bytes.
    /// </summary>
    /// <param name="a">Alpha</param>
    /// <param name="r">Red</param>
    /// <param name="g">Green</param>
    /// <param name="b">Blue</param>
    public static Color from_argb(byte a, byte r, byte g, byte b) {
        return new Color {
            alpha = a,
            red = r,
            green = g,
            blue = b
        };
    }

    /// <summary>
    /// Create a new instance of color using normalized floats (0.0-1.0). If any
    /// value is outside of the 0-1 range (or NaN), the default color is returned,
    /// which is {A,R,G,B} = 0. Alpha set to 100% (no opacity).
    /// </summary>
    /// <remarks>
    ///     Use float literals (<c>from_rgb(1f, 0f, 0f)</c>).
    /// </remarks>
    /// <param name="r">Red, 0.0-1.0</param>
    /// <param name="g">Green, 0.0-1.0</param>
    /// <param name="b">Blue, 0.0-1.0</param>
    public static Color from_rgb(float r, float g, float b) {
        // Values outside of 0-1 (inclusive) do not produce color. Instead default value is returned.
        // Written as negated "in range" checks so NaN is rejected too.
        // TODO: Should we allow to return null values?
        if (!(r >= 0f && r <= 1f)) return new Color();
        if (!(g >= 0f && g <= 1f)) return new Color();
        if (!(b >= 0f && b <= 1f)) return new Color();

        return new Color {
            alpha = 255,
            red   = unit_to_byte(r),
            green = unit_to_byte(g),
            blue  = unit_to_byte(b),
        };
    }

    /// <summary>
    /// Create a new instance of color using normalized floats (0.0-1.0). If any
    /// value is outside of the 0-1 range
    /// (or NaN), the default color is returned, which is {A,R,G,B} = 0.
    /// </summary>
    /// <remarks>
    ///     Use float literals (<c>from_argb(1f, 1f, 0f, 0f)</c>).
    /// </remarks>
    /// <param name="a">Alpha, 0.0-1.0</param>
    /// <param name="r">Red, 0.0-1.0</param>
    /// <param name="g">Green, 0.0-1.0</param>
    /// <param name="b">Blue, 0.0-1.0</param>
    public static Color from_argb(float a, float r, float g, float b) {
        if (!(a >= 0f && a <= 1f)) return new Color();
        if (!(r >= 0f && r <= 1f)) return new Color();
        if (!(g >= 0f && g <= 1f)) return new Color();
        if (!(b >= 0f && b <= 1f)) return new Color();

        return new Color {
            alpha = unit_to_byte(a),
            red   = unit_to_byte(r),
            green = unit_to_byte(g),
            blue  = unit_to_byte(b),
        };
    }

    /// <summary>Converts a value in range 0.0-1.0 to a byte (0-255), rounding to nearest.</summary>
    private static byte unit_to_byte(float value) {
        return (byte) MathF.Round(value * 255f);
    }

    /// <summary>
    /// Create a new instance of color using single vector of normalized values (0.0-1.0). If any
    /// value is outside of that range, the default color is returned, which is {A,R,G,B} = 0.
    /// Alpha set to 100% (no opacity).
    /// </summary>
    /// <param name="vector">Vector to create a color using X = R, Y = G, Z = B, each 0.0-1.0</param>
    public static Color from_vec3(Vector3 vector) {
        return from_rgb(vector.X, vector.Y, vector.Z);
    }

    /// <summary>
    /// Create a new instance of color using single vector of normalized values (0.0-1.0). If any
    /// value is outside of that range, the default color is returned, which is {A,R,G,B} = 0.
    /// </summary>
    /// <param name="vector">Vector to create a color using W = A, X = R, Y = G, Z = B, each 0.0-1.0</param>
    public static Color from_vec4(Vector4 vector) {
        return from_argb(vector.W, vector.X, vector.Y, vector.Z);
    }

    /// <summary>
    /// Create a new instance of a color using single packed value in 0xAABBGGRR
    /// layout (red in the lowest byte), the layout ImGui and the rest of the GUI code use.
    /// </summary>
    /// <param name="value">Packed value to convert (ABGR).</param>
    public static Color from_hex(uint value) {
        byte a = (byte)((value >> 24) & 0xFF);
        byte b = (byte)((value >> 16) & 0xFF);
        byte g = (byte)((value >>  8) & 0xFF);
        byte r = (byte)((value >>  0) & 0xFF);

        return from_argb(a, r, g, b);
    }

    /// <summary>
    /// Creates a Color from AHSL (alpha, hue, saturation, lightness) values.
    /// </summary>
    /// <remarks>
    ///     Input saturation, lightness, and alpha values outside 0 through 1 are clamped.
    ///     Source of the formula: https://www.w3.org/TR/css-color-4/#hsl-to-rgb
    /// </remarks>
    /// <param name="a">The alpha component, in the range from 0 to 1.</param>
    /// <param name="h">The hue in degrees, normalized to 0 through 360.</param>
    /// <param name="s">The saturation, clamped to the range from 0 to 1.</param>
    /// <param name="l">The lightness, clamped to the range from 0 to 1.</param>
    /// <returns>A Color containing the alpha, red, green and blue components as bytes (0-255).</returns>
    public static Color from_ahsl(float a, float h, float s, float l) {
        // Normalize inputs
        h = ((h % 360f) + 360f) % 360f;
        s = Math.Clamp(s, 0f, 1f);
        l = Math.Clamp(l, 0f, 1f);
        a = Math.Clamp(a, 0f, 1f);

        float amplitude = s * MathF.Min(l, 1f - l);

        float F(float n) {
            float k = (n + h / 30f) % 12f;
            return l - amplitude * MathF.Max(-1f, MathF.Min(MathF.Min(k - 3f, 9f - k), 1f));
        }

        // A, R, G, B. F() and a are in 0..1, so scale to bytes (clamped in case of float error).
        return new Color {
            alpha = (byte) Math.Clamp(MathF.Round(a * 255f), 0f, 255f),
            red   = (byte) Math.Clamp(MathF.Round(F(0f) * 255f), 0f, 255f),
            green = (byte) Math.Clamp(MathF.Round(F(8f) * 255f), 0f, 255f),
            blue  = (byte) Math.Clamp(MathF.Round(F(4f) * 255f), 0f, 255f),
        };
    }


    /// <summary>
    /// Creates a Color from a vector representing AHSL color values.
    /// </summary>
    /// <remarks>Input saturation, lightness, and alpha values outside 0 through 1 are clamped.</remarks>
    /// <param name="vector">
    ///     W = alpha (0 to 1), X = hue in degrees (normalized to 0 through 360),
    ///     Y = saturation (0 to 1), Z = lightness (0 to 1).
    /// </param>
    /// <returns>A Color containing the alpha, red, green and blue components as bytes (0-255).</returns>
    public static Color from_ahsl(Vector4 vector) {
        return from_ahsl(vector.W, vector.X, vector.Y, vector.Z);
    }

    /// <summary>
    /// Returns the color as a vector of normalized values: X = R, Y = G, Z = B, each 0.0-1.0.
    /// </summary>
    public Vector3 as_rgb() {
        return new Vector3(r, g, b);
    }

    /// <summary>
    /// Returns the color as a vector of normalized values: X = R, Y = G, Z = B, W = A, each 0.0-1.0.
    /// </summary>
    public Vector4 as_rgba() {
        return new Vector4(r, g, b, a);
    }

    /// <summary>
    /// Packs the color as 0xAABBGGRR (red in the lowest byte), the layout ImGui and the
    /// rest of the GUI code use.
    /// </summary>
    public uint as_hex() {
        return (uint) ((alpha << 24) | (blue << 16) | (green << 8) | red);
    }

    public Color add(Color color) {
        // TODO: Define what adding color is expected. Possible options:
        // - Per-Channel additions (r1+r2, g1+g2, b1+b2)
        // - Mixing or Blending, lerping between two colors.
        // - Alpha compositing (layering one color over another)
        throw new NotImplementedException();
    }

    public Color multiply(Color color) {
        return new Color {
            alpha = (byte) (alpha * color.alpha / 255),
            red = (byte) (red * color.red / 255),
            green = (byte) (green * color.green / 255),
            blue = (byte) (blue * color.blue / 255),
        };
    }

    public Color mix(Color color, float t) {
        return new Color {
            alpha = MixByte(alpha, color.alpha, t),
            red = MixByte(red, color.red, t),
            green = MixByte(green, color.green, t),
            blue = MixByte(blue, color.blue, t),
        };
    }

    private static byte MixByte(byte a, byte b, float t) {
        return (byte) MathF.Round(a + (b - a) * Math.Clamp(t, 0f, 1f));
    }

    public Color invert() {
        return new Color {
            alpha = alpha,
            red = (byte) (255 - red),
            green = (byte) (255 - green),
            blue = (byte) (255 - blue),
        };
    }
}
