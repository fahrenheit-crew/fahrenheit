// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.Diagnostics;
using System.IO;

namespace Fahrenheit.Tools.ModManager;

internal static unsafe partial class ModManager {
    private static void _render_menu_bar() {
        if (!ImGui.BeginMenuBar()) return;

        if (ImGui.BeginMenu("Mods")) {
            if (ImGui.MenuItem("Install External Mod")) {
                //TODO: Localize these filter names
                fixed (byte* zip_name         = "Mod archive (*.zip)"u8)
                fixed (byte* zip_pattern      = "zip"u8)
                fixed (byte* manifest_name    = "Mod manifest (*.manifest.json)"u8)
                fixed (byte* manifest_pattern = "manifest.json"u8) {
                    Span<SDLDialogFileFilter> filters = [
                        new() {
                            Name    = zip_name,
                            Pattern = zip_pattern,
                        },
                        new() {
                            Name    = manifest_name,
                            Pattern = manifest_pattern,
                        },
                    ];

                    SDL.ShowOpenFileDialog(
                        cb_install_mods,
                        null,
                        Program.sdl_window,
                        ref filters[0],
                        2,
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        true
                    );
                }
            }

            if (ImGui.MenuItem("Import EFL Mod")) {
                if (ImGui.IsKeyDown(ImGuiKey.ModShift)) {
                    SDL.ShowOpenFolderDialog(
                        cb_import_efl,
                        null,
                        Program.sdl_window,
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        true
                    );

                }
                else {
                    fixed (byte* zip_name    = "Mod archive (*.zip)"u8)
                    fixed (byte* zip_pattern = "zip"u8) {
                        Span<SDLDialogFileFilter> filters = [
                            new() {
                                Name    = zip_name,
                                Pattern = zip_pattern,
                            },
                        ];

                        SDL.ShowOpenFileDialog(
                            cb_import_efl,
                            null,
                            Program.sdl_window,
                            ref filters[0],
                            1,
                            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                            false
                        );
                    }
                }
            }

            ImGui.Separator();

            if (ImGui.MenuItem("Import Mod Pack")) {
                fixed (byte* pack_name    = "Fahrenheit Mod Pack (*.fhpack)"u8)
                fixed (byte* pack_pattern = "fhpack"u8) {
                    Span<SDLDialogFileFilter> filters = [
                        new() {
                            Name    = pack_name,
                            Pattern = pack_pattern,
                        },
                    ];

                    SDL.ShowOpenFileDialog(
                        cb_import_pack,
                        null,
                        Program.sdl_window,
                        ref filters[0],
                        1,
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        false
                    );
                }
            }

            bool has_enabled_mods = false;

            foreach (ModData mod in installed_mods) {
                has_enabled_mods |= mod.enabled;
            }

            if (!has_enabled_mods) {
                ImGui.BeginDisabled();
                ImGui.MenuItem("Export Mod Pack From Selected Mods");
                ImGui.EndDisabled();
            }
            else if (ImGui.MenuItem("Export Mod Pack From Selected Mods")) {
                fixed (byte* pack_name    = "Fahrenheit Mod Pack (*.fhpack)"u8)
                fixed (byte* pack_pattern = "fhpack"u8) {
                    Span<SDLDialogFileFilter> filters = [
                        new() {
                            Name    = pack_name,
                            Pattern = pack_pattern,
                        },
                    ];

                    SDL.ShowSaveFileDialog(
                        cb_export_pack,
                        null,
                        Program.sdl_window,
                        ref filters[0],
                        1,
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                    );
                }
            }

            ImGui.EndMenu();
        }

        if (ImGui.BeginMenu("Play")) {
            if (ImGui.MenuItem("Final Fantasy X"))
                play(FhGameId.FFX);

            if (ImGui.MenuItem("Final Fantasy X-2"))
                play(FhGameId.FFX2);

            if (ImGui.MenuItem("Final Fantasy X-2 Last Mission"))
                play(FhGameId.FFX2LM);

            if (Config.show_advanced_options) {
                ImGui.Separator();

                if (ImGui.MenuItem("Final Fantasy X (Debug)"))
                    play(FhGameId.FFX, debug: true);

                if (ImGui.MenuItem("Final Fantasy X-2 (Debug)"))
                    play(FhGameId.FFX2, debug: true);

                if (ImGui.MenuItem("Final Fantasy X-2 Last Mission (Debug)"))
                    play(FhGameId.FFX2LM, debug: true);
            }

            ImGui.EndMenu();
        }

        if (ImGui.BeginMenu("Manager")) {
            ImGui.MenuItem("About");

            if (ImGui.MenuItem("Settings") && !_show_config_window) {
                show_config();
            }

            ImGui.EndMenu();
        }

        ImGui.EndMenuBar();
    }

    private static void cb_install_mods(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            string error = Marshal.PtrToStringUTF8((nint)SDL.GetError())!;
            Log.error(error);
            return;
        }

        bool need_refresh = false;

        while (*filelist != null) {
            string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

            if (filepath.EndsWith(".manifest.json")) {
                filepath = new FileInfo(filepath).Directory!.FullName;
            }

            need_refresh |= install_mod(filepath);

            filelist += 1;
        }

        if (need_refresh) {
            populate_installed_mods();
        }
    }

    private static void cb_import_efl(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            string error = Marshal.PtrToStringUTF8((nint)SDL.GetError())!;
            Log.error(error);
            return;
        }

        while (*filelist != null) {
            string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

            import_efl(filepath);

            filelist += 1;
        }
    }

    private static void cb_import_pack(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            string error = Marshal.PtrToStringUTF8((nint)SDL.GetError())!;
            Log.error(error);
            return;
        }

        if (*filelist == null) {
            return;
        }

        string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

        import_modpack(filepath);
    }

    private static void cb_export_pack(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            string error = Marshal.PtrToStringUTF8((nint)SDL.GetError())!;
            Log.error(error);
            return;
        }

        if (*filelist == null) {
            return;
        }

        string pack = Marshal.PtrToStringUTF8((nint)(*filelist))!;

        export_modpack(pack);
    }

    private static List<string> get_args_for_play(FhGameId game, bool debug) {
        List<string> args = [ ];

        string exe = game switch {
            FhGameId.FFX    => $"{Config.path_game}/FFX.exe",
            FhGameId.FFX2   or
            FhGameId.FFX2LM => $"{Config.path_game}/FFX-2.exe",
            _ => throw new ArgumentOutOfRangeException(nameof(game)),
        };

        args.Add(exe);

        if (debug) {
            args.Add("--extdbg");
            args.Add("--wait");
        }

        if (game == FhGameId.FFX2LM) {
            args.Add("--");
            args.Add("FFX2_LASTMISSION");
        }

        return args;
    }

    [SupportedOSPlatform("windows")]
    private static void play_windows(FhGameId game, bool debug) {
        ProcessStartInfo info = new() {
            WorkingDirectory = FhEnvironment.Finder.Binaries.FullName,
            FileName         = "fhstage0.exe",
        };

        foreach (string arg in get_args_for_play(game, debug)) {
            info.ArgumentList.Add(arg);
        }

        Log.info($"Starting {game}...");

        try {
            Process.Start(info);
        }
        catch (Exception e) {
            Log.error($"Game launch failed: {e.Message}");
        }
    }

    [SupportedOSPlatform("linux")]
    private static void play_linux(FhGameId game, bool debug) {
        ProcessStartInfo info = new() {
            WorkingDirectory = FhEnvironment.Finder.Binaries.FullName,
            FileName         = Config.path_proton_exe,
            Environment = {
                { "STEAM_COMPAT_DATA_PATH",           Config.path_proton_prefix },
                { "STEAM_COMPAT_CLIENT_INSTALL_PATH", Config.path_proton_install },
                { "WINEDLLOVERRIDES", "dbghelp=n,b" },
            },
        };

        info.ArgumentList.Add("run");
        info.ArgumentList.Add("fhstage0.exe");

        string fh_args = string.Join(' ', get_args_for_play(game, debug));

        info.ArgumentList.Add(fh_args);

        Log.info($"Starting {game}...");

        try {
            Process.Start(info);
        }
        catch (Exception e) {
            Log.error($"Game launch failed: {e.Message}");
        }
    }

    private static void play(FhGameId game, bool debug = false) {
        if (OperatingSystem.IsWindows()) {
            play_windows(game, debug);
            return;
        }

        if (OperatingSystem.IsLinux()) {
            play_linux(game, debug);
            return;
        }

        Log.error("No launch method found for current operating system.");
    }
}
