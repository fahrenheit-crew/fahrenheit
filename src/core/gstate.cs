// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit;

[Flags]
public enum FhGameId {
    NULL   = 0,
    FFX    = 1,
    FFX2   = 2,
    FFX2LM = 4,
}

/// <summary>
///     Contains runtime constants applicable to any executing game.
/// </summary>
public static class FhGlobal {

    static FhGlobal() {
        game_id = _init_game_id();
    }

    public static readonly FhGameId game_id;

    /// <summary>
    ///     Determines the game Fahrenheit was loaded into for the session.
    /// </summary>
    private static FhGameId _init_game_id() {
        FhGameId rv = FhGameId.NULL;

        if (OperatingSystem.IsLinux())
            return rv;

        if      (FhPInvoke.GetModuleHandle("FFX.exe")   != 0) rv = FhGameId.FFX;
        else if (FhPInvoke.GetModuleHandle("FFX-2.exe") != 0) rv = FhGameId.FFX2;

        if (rv is FhGameId.FFX2) {
            Span<string> args = Environment.GetCommandLineArgs();
            if (args.Contains("FFX2_LASTMISSION")) rv = FhGameId.FFX2LM;
        }

        return rv;
    }

}
