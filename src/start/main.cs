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

internal static partial class PInvoke {
    [LibraryImport("user32", StringMarshalling = StringMarshalling.Utf16)]
    public static unsafe partial int MessageBoxW(void* hWnd, string lpText, string lpCaption, uint uType);
}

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

        string target_prefix = args.Length != 0
            ? args[0]
            : Directory.GetCurrentDirectory();

        string target     = Path.Join(target_prefix, "bin", target_name);
        string target_dir = Path.Join(target_prefix, "bin");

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

        /* [fkelava 08/12/26 20:15]
         * Normally we would only monitor for exit codes 0x8000_8081 through 0x8000_80A7, since those are what the .NET host
         * returns when it can't find an applicable .NET Runtime or otherwise fails. But on Linux, exit codes are normally
         * constrained to 0-255, so it gets truncated. We end up just checking for a non-zero return instead.
         *
         * See https://github.com/dotnet/runtime/blob/aa1b3540f9f0afa5aef7724b464c93f965bcb214/src/native/corehost/error_codes.h.
         */
        if (proc.ExitCode != 0) {
            if (OperatingSystem.IsWindows()) {
                _ = PInvoke.MessageBoxW(null, stderr, "Error", 0x10);
                return proc.ExitCode;
            }

            _ = SDL.ShowSimpleMessageBox(SDLMessageBoxFlags.Error, "Error", stderr, null);
        }

        return proc.ExitCode;
    }
}
