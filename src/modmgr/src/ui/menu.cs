// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

internal static unsafe partial class ModManager {
    private static bool   _about_popup_queued;
    private static string _about_popup_version = FileVersionInfo.GetVersionInfo(
        Path.Join(FhEnvironment.Finder.Binaries.FullName, "fh.dll")
    ).FileVersion ?? "Unknown";

    private static void render_menu_bar() {
        if (!ImGui.BeginMenuBar()) return;

        render_menu_mods();
        render_menu_play();
        render_menu_manager();

        ImGui.EndMenuBar();
    }

    private static void render_menu_mods() {
        if (!ImGui.BeginMenu("Mods")) return;

        if (ImGui.MenuItem("Install Mod")) {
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
                    filters.Length,
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    allowMany: true
                );
            }
        }

        if (ImGui.BeginMenu("Import Legacy EFL Mod")) {
            if (ImGui.MenuItem("From ZIP")) {
                //TODO: Localize this filter name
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
                        filters.Length,
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        allowMany: false
                    );
                }
            }

            if (ImGui.MenuItem("From Folder")) {
                SDL.ShowOpenFolderDialog(
                    cb_import_efl,
                    null,
                    Program.sdl_window,
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    allowMany: false
                );
            }

            ImGui.EndMenu();
        }

        ImGui.Separator();

        if (ImGui.MenuItem("Refresh Installed Mods")) {
            populate_installed_mods();
        }

        if (ImGui.MenuItem("Transfer Saves from Vanilla")) {
            show_save_transfer();
        }

        ImGui.EndMenu();
    }

    private static void render_menu_play() {
        if (!ImGui.BeginMenu("Play")) return;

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

    private static void render_menu_manager() {
        if (!ImGui.BeginMenu("Manager")) return;

        if (ImGui.MenuItem("Settings")) {
            show_config();
        }

        if (ImGui.MenuItem("Perform Checks")) {
            show_checks();
        }

        if (ImGui.MenuItem("About")) {
            _about_popup_queued = true;
        }

        ImGui.EndMenu();
    }

    private static void cb_install_mods(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            Log.error(SDL.GetErrorS());
            return;
        }

        bool need_refresh = false;

        while (*filelist != null) {
            string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

            try {
                if (filepath.EndsWith(".manifest.json")) {
                    filepath = Path.GetDirectoryName(filepath)!;
                }
            }
            catch (Exception e) {
                Log.error($"Failed to install mod: {e.Message}");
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
            Log.error(SDL.GetErrorS());
            return;
        }

        while (*filelist != null) {
            string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

            import_efl(filepath);

            filelist += 1;
        }
    }

    private static bool save_loadorder() {
        try {
            string loadorder = Path.Join(FhEnvironment.Finder.Mods.FullName, "loadorder");

            using FileStream   loadorder_fs = File.Open(loadorder, FileMode.Create);
            using StreamWriter writer       = new(loadorder_fs);

            LinkedListNode<ModData>? mod = installed_mods.Last;

            while (mod != null) {
                if (mod.Value.enabled) {
                    writer.WriteLine(mod.Value.manifest.Id);
                }

                mod = mod.Previous;
            }
        }
        catch (Exception e) {
            Log.error($"Could not save loadorder: {e.Message}");

            return false;
        }

        return true;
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
            StartDetached    = true,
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
            StartDetached    = true,
            WorkingDirectory = FhEnvironment.Finder.Binaries.FullName,
            FileName         = Config.path_proton_exe,
        };

        info.Environment.Add("STEAM_COMPAT_DATA_PATH",           Config.path_proton_prefix);
        info.Environment.Add("STEAM_COMPAT_CLIENT_INSTALL_PATH", Config.path_proton_install);
        info.Environment.Add("WINEDLLOVERRIDES", "dbghelp=n,b");

        info.ArgumentList.Add("run");
        info.ArgumentList.Add("fhstage0.exe");

        // To pass arguments to programs ran through Proton, we pass them in
        // as a single argument after the program path.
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
        if (!save_loadorder()) {
            return;
        }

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

    private static void render_about() {
        if (_about_popup_queued) {
            _about_popup_queued = false;
            ImGui.OpenPopup("About");
        }

        ImGui.SetNextWindowPos(ImGui.GetMainViewport().GetCenter(), new Vector2(0.5f));
        ImGui.SetNextWindowSize(new Vector2(315f, 145f));
        if (!ImGui.BeginPopupModal("About", ImGuiWindowFlags.NoResize)) {
            return;
        }

        ImGui.Text($"Fahrenheit v{_about_popup_version}");
        ImGui.Text( "© 2023-2026 The Fahrenheit contributors");

        ImGui.Dummy(new Vector2(0f, 8f));

        Vector2 button_size = ImGui.GetContentRegionAvail();
        if (ImGui.Button("Close", button_size)) {
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }
}
