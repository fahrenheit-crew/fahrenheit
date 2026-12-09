// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Start;

/* [fkelava 08/12/26 21:49]
 * Fahrenheit is a .NET modding system for native applications, so it requires the .NET runtime.
 *
 * While .NET application can be precompiled, this is not practical for plugin frameworks like ours.
 * So the user _must_ install the runtime. However, we're aware that users don't read the manual.
 *
 * It would be best to clearly warn them that they're missing .NET to avoid frivolous bug reports.
 *
 * Our single file apps such as the mod manager can do this. But being console apps, that error
 * is not _visually_ surfaced when the app is double-clicked. On Windows this can be curtailed by
 * giving the app an <OutputType> of `WinExe`, but on Linux there is no analogue.
 *
 * We make a tiny NAOT stub which launches the mod manager and surfaces the error cross-platform.
 */

internal class Program {

    /// <summary>
    ///     Starts the mod manager, and surfaces a missing .NET runtime error if it fails.
    /// </summary>
    unsafe static int Main(string[] args) {
        /* [fkelava 09/12/26 01:34]
         * Purely for debugging purposes, you are permitted to pass
         * a root folder as the first (and only) command-line argument.
         *
         * It is presumed `bin/fhmodmgr.exe` is reachable from it.
         */
        string target_name = OperatingSystem.IsWindows()
            ? "fhmodmgr.exe"
            : "fhmodmgr";

        string target;
        string target_dir;

        target = args.Length != 0
            ? Path.Join(args[0], "bin", target_name)
            : Path.Join(         "bin", target_name);

        target_dir = args.Length != 0
            ? Path.Join(args[0], "bin")
            : Path.Join(         "bin");

        using Process proc = new() {
            StartInfo = new() {
                RedirectStandardOutput = true,
                RedirectStandardError  = true,
                StartDetached          = true,
                FileName               = target,
                WorkingDirectory       = target_dir
            }
        };

        if (!proc.Start())
            return 1;

        (string stdout, string stderr) = proc.ReadAllText();
        proc.WaitForExit();

        int  exit_code = proc.ExitCode;
        uint exit_u32  = unchecked((uint) exit_code);

        /* [fkelava 08/12/26 20:15]
         * See https://github.com/dotnet/runtime/blob/aa1b3540f9f0afa5aef7724b464c93f965bcb214/src/native/corehost/error_codes.h.
         */
        if (exit_u32 >= 0x8000_8081 && exit_u32 <= 0x8000_80A7) {
            _ = SDL.ShowSimpleMessageBox(SDLMessageBoxFlags.Error, "Error", stderr, null);
        }

        return exit_code;
    }

}
