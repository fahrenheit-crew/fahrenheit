// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

internal record struct ModManagerConfig {
    public bool first_launch = true;

    public bool   show_advanced_options = false;
    public string path_game             = string.Empty;

    // Linux only
    public string path_proton_exe    = string.Empty;
    public string path_proton_prefix = string.Empty;

    public string path_proton_install =>
        Path.GetFullPath(Path.Combine(path_proton_exe, "..", "..", ".."));

    public ModManagerConfig() { }
}

internal static unsafe partial class ModManager {
    internal static ModManagerConfig Config        = new();
    internal static ModManagerConfig config_backup = new();

    internal const string config_name = "fhmodmgr.config.json";
    internal static string config_fn => Path.Join(FhEnvironment.Finder.Config.FullName, config_name);

    private static bool _config_popup_queued;

    internal static void save_config() {
        try {
            using FileStream config_fs = File.Open(config_fn, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read);
            config_fs.Write(JsonSerializer.SerializeToUtf8Bytes(Config, FhUtil.InternalJsonOpts));
        }
        catch (Exception e) {
            Log.error($"Unable to save settings: {e.Message}");
        }
    }

    internal static void load_config() {
        try {
            using FileStream config_fs = File.Open(config_fn, FileMode.Open, FileAccess.Read, FileShare.Read);
            Config = JsonSerializer.Deserialize<ModManagerConfig>(config_fs, FhUtil.InternalJsonOpts);
        }
        catch (Exception e) {
            Log.warn($"Unable to load settings; falling back to defaults: {e.Message}");
        }
    }

    internal static void show_config() {
        config_backup = Config;

        _config_popup_queued = true;
    }

    internal static void render_config_path(string label, ref string path, int max_length, Action locator) {
        ImGui.SetNextItemWidth(250f);
        ImGui.InputText($"###input-{label}", ref path, (nuint)max_length);

        ImGui.SameLine();
        if (ImGui.Button($"Locate##{label}")) {
            locator();
        }

        ImGui.SameLine();
        ImGui.Text(label);
    }

    internal static void render_config() {
        if (_config_popup_queued) {
            _config_popup_queued = false;
            ImGui.OpenPopup("Settings");
        }

        Vector2 window_size = new(523f, 148f);

        // We also ask for the proton executable and prefix paths on Linux, so we adjust the
        // window size and render those settings.
        if (OperatingSystem.IsLinux()) {
            window_size.Y += 68f;
        }

        ImGui.SetNextWindowPos(ImGui.GetMainViewport().GetCenter(), new Vector2(0.5f));
        ImGui.SetNextWindowSize(window_size);

        if (!ImGui.BeginPopupModal("Settings", ImGuiWindowFlags.NoResize)) {
            return;
        }

        ImGui.Checkbox("Show Advanced Options", ref config_backup.show_advanced_options);

        // Unfortunately `PathInternal.MaxShortPath` is internal, so we must hardcode 260
        render_config_path("Path to Game", ref config_backup.path_game, 260, locate_game);

        if (OperatingSystem.IsLinux()) {
            render_config_path("Path to Proton Executable", ref config_backup.path_proton_exe,    4096, locate_proton_exe);
            render_config_path("Path to Proton Prefix",     ref config_backup.path_proton_prefix, 4096, locate_proton_prefix);
        }

        ImGui.Separator();

        Vector2 button_size = ImGui.GetContentRegionAvail();
        button_size.X -= ImGui.GetStyle().ItemSpacing.X * 2f;
        button_size.X /= 3f;

        if (ImGui.Button("Reset to Defaults", button_size)) {
            config_backup = new() {
                first_launch = false,
            };
        }

        ImGui.SameLine();

        if (Config == config_backup) {
            ImGui.BeginDisabled();
            ImGui.Button("Apply", button_size);
            ImGui.EndDisabled();
        } else if (ImGui.Button("Apply", button_size)) {
            Config = config_backup;
            save_config();
        }

        ImGui.SameLine();

        if (ImGui.Button("Cancel", button_size)) {
            config_backup = Config;
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private static void locate_game() {
        fixed (byte* exe_name    = "Game Executable (*.exe)"u8)
        fixed (byte* exe_pattern = "exe"u8) {
            Span<SDLDialogFileFilter> filters = [
                new() {
                    Name    = exe_name,
                    Pattern = exe_pattern,
                },
            ];

            string location = Directory.Exists(config_backup.path_game)
                ? config_backup.path_game
                : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            SDL.ShowOpenFileDialog(
                cb_locate_game,
                null,
                Program.sdl_window,
                ref filters[0],
                filters.Length,
                location,
                false
            );
        }
    }

    private static void cb_locate_game(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            Log.error(SDL.GetErrorS());
            return;
        }

        if (*filelist == null) {
            return;
        }

        string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

        config_backup.path_game = Path.GetDirectoryName(filepath)!;
    }

    private static void locate_proton_exe() {
        string? proton_dir = Path.GetDirectoryName(config_backup.path_proton_exe);

        string location = Directory.Exists(proton_dir)
            ? proton_dir
            : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        SDL.ShowOpenFileDialog(
            cb_locate_proton_exe,
            null,
            Program.sdl_window,
            null,
            0,
            location,
            false
        );
    }

    private static void cb_locate_proton_exe(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            Log.error(SDL.GetErrorS());
            return;
        }

        if (*filelist == null) {
            return;
        }

        string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

        config_backup.path_proton_exe = filepath;
    }

    private static void locate_proton_prefix() {
        string location = Directory.Exists(config_backup.path_proton_prefix)
            ? config_backup.path_proton_prefix
            : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        SDL.ShowOpenFolderDialog(
            cb_locate_proton_prefix,
            null,
            Program.sdl_window,
            location,
            false
        );
    }

    private static void cb_locate_proton_prefix(
        void*  userdata,
        byte** filelist,
        int    filter
    ) {
        if (filelist == null) {
            Log.error(SDL.GetErrorS());
            return;
        }

        if (*filelist == null) {
            return;
        }

        string filepath = Marshal.PtrToStringUTF8((nint)(*filelist))!;

        config_backup.path_proton_prefix = Path.GetDirectoryName(filepath)!;
    }
}
