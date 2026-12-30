// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Gui;

// PERF: Test these things:
// - Instead of storing values as properties, maybe use array for better cpu caching
// - Calculate cost of the conversion from RGB to HSL in order to determine, if it is better
//   to have cached values.
// - ReadOnly strcut?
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
        return (byte)MathF.Round(value * 255f);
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
    ///     If any input is NaN (or the hue is infinite or too large to reduce to a single turn, around
    ///     1e8 degrees), the default color is returned, which is {A,R,G,B} = 0.
    ///     Source of the formula: https://www.w3.org/TR/css-color-4/#hsl-to-rgb
    /// </remarks>
    /// <param name="a">The alpha component, in the range from 0 to 1.</param>
    /// <param name="h">The hue in degrees, normalized to 0 through 360.</param>
    /// <param name="s">The saturation, clamped to the range from 0 to 1.</param>
    /// <param name="l">The lightness, clamped to the range from 0 to 1.</param>
    /// <returns>A Color containing the alpha, red, green and blue components as bytes (0-255).</returns>
    public static Color from_ahsl(float a, float h, float s, float l) {
        if (float.IsNaN(a) || float.IsNaN(h) || float.IsNaN(s) || float.IsNaN(l)) return new Color();

        // Normalize the hue to 0..360. Hues that are already in range (the common case, and always
        // the case for mix_hsl) skip this. No float % here: it compiles to a slow fmod call.
        if (h < 0f || h >= 360f) {
            h -= 360f * MathF.Floor(h / 360f);

            // The division is off by at most one turn, fix that. Result may be exactly 360, which is fine.
            if (h < 0f) h += 360f;
            else if (h > 360f) h -= 360f;

            // Infinite hues become NaN above. Hues so large that float cannot hold a fraction of a turn
            // (around 1e8 degrees and up) are still out of range here. Neither has a meaningful value.
            if (!(h >= 0f && h <= 360f)) return new Color();
        }

        s = Math.Clamp(s, 0f, 1f);
        l = Math.Clamp(l, 0f, 1f);
        a = Math.Clamp(a, 0f, 1f);

        float amplitude = s * MathF.Min(l, 1f - l);

        float F(float n) {
            // h is 0..360 here, so k is 0..24 and one subtraction is the same as k % 12.
            float k = n + h / 30f;
            if (k >= 12f) k -= 12f;
            return l - amplitude * MathF.Max(-1f, MathF.Min(MathF.Min(k - 3f, 9f - k), 1f));
        }

        // A, R, G, B. F() and a are in 0..1, so scale to bytes (clamped in case of float error).
        return new Color {
            alpha = (byte)Math.Clamp(MathF.Round(a     * 255f), 0f, 255f),
            red   = (byte)Math.Clamp(MathF.Round(F(0f) * 255f), 0f, 255f),
            green = (byte)Math.Clamp(MathF.Round(F(8f) * 255f), 0f, 255f),
            blue  = (byte)Math.Clamp(MathF.Round(F(4f) * 255f), 0f, 255f),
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
        return (uint)((alpha << 24) | (blue << 16) | (green << 8) | red);
    }

    /// <summary>
    /// Per-channel additions of colors (a1+a2, r1+r2, g1+g2, b1+b2). Values clamped between 0 and 255.
    /// </summary>
    /// <param name="color">Color to add.</param>
    public Color add(Color color) {
        return new Color {
            alpha = (byte)Math.Clamp(a8 + color.a8, 0, 255),
            red   = (byte)Math.Clamp(r8 + color.r8, 0, 255),
            green = (byte)Math.Clamp(g8 + color.g8, 0, 255),
            blue  = (byte)Math.Clamp(b8 + color.b8, 0, 255),
        };
    }

    public Color multiply(Color color) {
        return new Color {
            alpha = unit_to_byte(a * color.a),
            red   = unit_to_byte(r * color.r),
            green = unit_to_byte(g * color.g),
            blue  = unit_to_byte(b * color.b),
        };
    }

    public Color mix(Color color, float t) {
        // Edge case when t is NaN. Return self.
        if (float.IsNaN(t)) return this;

        return new Color {
            alpha = MixByte(alpha, color.alpha, t),
            red   = MixByte(red,   color.red,   t),
            green = MixByte(green, color.green, t),
            blue  = MixByte(blue,  color.blue,  t),
        };
    }

    /// <summary>
    /// Interpolates value from a to b using step t.
    /// </summary>
    private static byte MixByte(byte a, byte b, float t) {
        return (byte)MathF.Round(a + (b - a) * Math.Clamp(t, 0f, 1f));
    }

    // CSS Color 4, hsl(): the hue is powerless when saturation <= 0.001 (reference range 0-100, so 0.00001 in 0-1).
    private const float EPSILON = 0.00001f;

    /// <summary>
    /// Mixes two colors in HSL space, following CSS Color Module Level 4 interpolation.
    /// </summary>
    /// <remarks>
    /// Sources:
    /// - https://www.w3.org/TR/css-color-4/#rgb-to-hsl,
    /// - https://www.w3.org/TR/css-color-4/#interpolation-alpha,
    /// - https://www.w3.org/TR/css-color-4/#hue-shorter
    /// </remarks>
    /// <param name="color">Color to mix towards.</param>
    /// <param name="t">0.0 returns this color, 1.0 returns <paramref name="color"/>. Clamped to 0-1.</param>
    public Color mix_hsl(Color color, float t) {
        // Edge case when t is NaN. Return self.
        if (float.IsNaN(t)) return this;

        // When t is outside 0..1, return proper color immediately.
        if (t <= 0f) return this;
        if (t >= 1f) return color;

        t = Math.Clamp(t, 0f, 1f);

        (float h1, float s1, float l1) = to_hsl();
        (float h2, float s2, float l2) = color.to_hsl();
        float a1 = a;
        float a2 = color.a;

        // Deal with the fact, that is some cases hue might be missing.
        // If it is missing, use hue from either of colors. If both are missing,
        // ignore hue completely.
        bool h1_missing = s1 <= EPSILON;
        bool h2_missing = s2 <= EPSILON;
        if      (h1_missing && !h2_missing) h1 = h2;
        else if (h2_missing && !h1_missing) h2 = h1;
        else if (h1_missing && h2_missing)  h1 = h2 = 0f;

        // Premultiply saturation and lightness (not hue).
        s1 *= a1; l1 *= a1;
        s2 *= a2; l2 *= a2;

        // Hue fix-up for the "shorter" arc: make sure h2 - h1 is in [-180, 180].
        float delta = h2 - h1;
        if      (delta >  180f) h1 += 360f;
        else if (delta < -180f) h2 += 360f;

        float ra = a1 + (a2 - a1) * t;
        float rh = h1 + (h2 - h1) * t;
        float rs = s1 + (s2 - s1) * t;
        float rl = l1 + (l2 - l1) * t;

        // Undo premultiplication. If the interpolated alpha is zero the premultiplied values
        // are used as they are.
        if (ra != 0f) {
            rs /= ra;
            rl /= ra;
        }

        return from_ahsl(ra, rh, rs, rl);
    }

    /// <summary>Converts this color to HSL: hue in degrees (0-360), saturation and lightness 0-1.</summary>
    /// <remarks>Source: https://www.w3.org/TR/css-color-4/#rgb-to-hsl</remarks>
    private (float h, float s, float l) to_hsl() {
        float rf = r, gf = g, bf = b;

        float max = MathF.Max(rf, MathF.Max(gf, bf));
        float min = MathF.Min(rf, MathF.Min(gf, bf));
        float d   = max - min;

        float l = (max + min) / 2f;
        float s = d == 0f ? 0f : d / (1f - MathF.Abs(2f * l - 1f));

        float h;
        if      (d == 0f)   h = 0f;
        // Red is the maximum, so (g - b) / d is already within -1..1: no % 6 needed.
        else if (max == rf) h = 60f * ((gf - bf) / d);
        else if (max == gf) h = 60f * (((bf - rf) / d) + 2f);
        else                h = 60f * (((rf - gf) / d) + 4f);

        if (h < 0f) h += 360f;
        return (h, s, l);
    }

    /// <summary>Inverts a colors using RGB color space</sumamry>
    public Color invert() {
        return new Color {
            alpha = alpha,
            red   = (byte)(255 - red),
            green = (byte)(255 - green),
            blue  = (byte)(255 - blue),
        };
    }
}
