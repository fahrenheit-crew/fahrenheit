// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

internal static unsafe partial class ModManager {
    private static bool _initialized_dockspace;

    private static bool _efl_import_queue_popup;
    private static bool _efl_import_was_open;
    private static bool _efl_import_is_temp_dir;

    private static string _efl_import_path    = string.Empty;
    private static string _efl_import_id      = string.Empty;
    private static string _efl_import_name    = string.Empty;
    private static string _efl_import_desc    = string.Empty;
    private static string _efl_import_authors = string.Empty;
    private static string _efl_import_version = string.Empty;
    private static string _efl_import_link    = string.Empty;
    private static bool   _efl_import_separate_saves;

    private static bool _first_launch_queued;

    public static void render() {
        ImGuiWindowFlags main_window_flags =
              ImGuiWindowFlags.MenuBar
            | ImGuiWindowFlags.NoDecoration
            | ImGuiWindowFlags.NoMove
            | ImGuiWindowFlags.NoBringToFrontOnFocus;

        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding,   0f);

        ImGui.SetNextWindowPos (Vector2.Zero);
        ImGui.SetNextWindowSize(ImGui.GetMainViewport().WorkSize);

        if (!ImGui.Begin("###Main Window", main_window_flags)) {
            ImGui.PopStyleVar(2);
            ImGui.End();
            return;
        }
        ImGui.PopStyleVar(2);

        ImGuiIOPtr io = ImGui.GetIO();

        if (!io.ConfigFlags.HasFlag(ImGuiConfigFlags.DockingEnable))
            throw new NotImplementedException("Cannot render manager without DockingEnable.");

        Vector2 buttons_size = ImGui.GetContentRegionAvail();
        buttons_size.Y = ImGui.GetFontSize() + ImGui.GetStyle().ItemInnerSpacing.Y * 2f;

        float buttons_height = buttons_size.Y + ImGui.GetStyle().ItemSpacing.Y * 3f + ImGui.GetStyle().SeparatorSize * 2f;

        Vector2 dockspace_size = ImGui.GetContentRegionAvail();
        dockspace_size.Y -= buttons_height;

        uint dockspace_id = ImGui.GetID("ManagerDockspace");
        ImGui.DockSpace(dockspace_id, dockspace_size, ImGuiDockNodeFlags.NoUndocking);

        if (!_initialized_dockspace) {
            _initialized_dockspace = true;

            ImGuiP.DockBuilderRemoveNode (dockspace_id);
            ImGuiP.DockBuilderAddNode    (dockspace_id, ImGuiDockNodeFlags.NoUndocking);
            ImGuiP.DockBuilderSetNodeSize(dockspace_id, ImGui.GetWindowSize());

            uint main = dockspace_id;

            uint logger = ImGuiP.DockBuilderSplitNode(main, ImGuiDir.Down, 0.25f, null, &main);

            ImGuiP.DockBuilderDockWindow("Mods", main);
            ImGuiP.DockBuilderDockWindow("Log", logger);
        }

        render_menu_bar();

        render_modlist();

        ImGui.Begin("Log", ImGuiWindowFlags.NoTitleBar);
        ImGui.Indent();
        render_log();
        ImGui.Unindent();
        ImGui.End();

        ImGui.Separator();

        Vector2 button_size = buttons_size;
        button_size.X -= ImGui.GetStyle().ItemSpacing.X * 2f;
        button_size.X /= 3f;

        bool shorthand_names = ImGui.GetWindowWidth() < 750f;
        string ffx    = shorthand_names ? "FFX"      : "Final Fantasy X";
        string ffx2   = shorthand_names ? "FFX-2"    : "Final Fantasy X-2";
        string ffx2lm = shorthand_names ? "FFX-2 LM" : "Final Fantasy X-2 LAST MISSION";

        if (ImGui.Button($"{ffx}###FFX", button_size)) {
            play(FhGameId.FFX);
        }

        ImGui.SameLine();

        if (ImGui.Button($"{ffx2}###FFX2", button_size)) {
            play(FhGameId.FFX2);
        }

        ImGui.SameLine();

        if (ImGui.Button($"{ffx2lm}###FFX2LM", button_size)) {
            play(FhGameId.FFX2LM);
        }

        ImGui.Separator();

        ImGui.End();

        // Additional windows
        render_about();
        render_config();
        render_import_efl();
        render_save_transfer();
        render_checks();
        render_first_launch();
    }

    public static void show_import_efl(string path, bool is_temp) {
        _efl_import_path        = path;
        _efl_import_is_temp_dir = is_temp;

        _efl_import_id      = string.Empty;
        _efl_import_name    = string.Empty;
        _efl_import_desc    = string.Empty;
        _efl_import_authors = string.Empty;
        _efl_import_version = string.Empty;
        _efl_import_link    = string.Empty;

        _efl_import_separate_saves = false;

        _efl_import_queue_popup = true;
    }

    public static void render_import_efl() {
        if (_efl_import_queue_popup) {
            _efl_import_queue_popup = false;
            _efl_import_was_open    = true;

            ImGui.OpenPopup("Import EFL Mod");
        }

        ImGui.SetNextWindowSize(new(350f, 338f));
        ImGui.SetNextWindowPos(ImGui.GetMainViewport().GetCenter(), new Vector2(0.5f));
        if (!ImGui.BeginPopupModal("Import EFL Mod", ImGuiWindowFlags.NoResize)) {
            if (!_efl_import_was_open)
                return;

            if (_efl_import_is_temp_dir) {
                DirectoryInfo temp = new(_efl_import_path);
                temp.try_delete(true);
            }

            _efl_import_was_open = false;

            return;
        }

        Vector4 color_error = new(0.88f, 0.20f, 0.12f, 1f);

        bool bad_id = !ModManagerUtil.is_valid_filename(_efl_import_id);

        if (bad_id) {
            ImGui.PushStyleColor(ImGuiCol.Text, color_error);
        }

        ImGui.InputText("ID", ref _efl_import_id, 50);

        if (bad_id) {
            ImGui.PopStyleColor();
        }

        ImGui.InputText("Name",        ref _efl_import_name,    100);
        ImGui.InputText("Description", ref _efl_import_desc,    200);
        ImGui.InputText("Author",      ref _efl_import_authors, 100);
        ImGui.InputText("Version",     ref _efl_import_version,  50);
        ImGui.InputText("Link",        ref _efl_import_link,    200);

        ImGui.Checkbox("Separate Saves", ref _efl_import_separate_saves);

        Vector2 button_size = ImGui.GetContentRegionAvail();
        button_size.Y = 0f;

        if (bad_id) {
            ImGui.BeginDisabled();
            ImGui.Button("Import", button_size);
            ImGui.EndDisabled();
        }
        else if (ImGui.Button("Import", button_size)) {
            try {
                DirectoryInfo mod = new(Path.Join(FhEnvironment.Finder.Mods.FullName, _efl_import_id));
                mod.Create();

                JsonWriterOptions json_opts = new() {
                    Indented   = true,
                    IndentSize = 4,
                };

                using (FileStream     manifest_fs     = new(Path.Join(mod.FullName, $"{_efl_import_id}.manifest.json"), FileMode.CreateNew))
                using (Utf8JsonWriter manifest_writer = new(manifest_fs, json_opts)) {
                    FhManifest manifest = new(
                        _efl_import_id,
                        _efl_import_name,
                        _efl_import_desc,
                        _efl_import_authors,
                        _efl_import_version,
                        _efl_import_link,
                        Dependencies: [ ],
                        _efl_import_separate_saves
                            ? FhManifestFlags.SEPARATE_SAVES
                            : FhManifestFlags.NONE
                    );

                    JsonSerializer.Serialize(manifest_writer, manifest, FhUtil.InternalJsonOpts);
                }


                ReadOnlySpan<string> efl_directories = [
                    "ffx_data",
                    "ffx_ps2",
                    "ffx-2_data",
                    "metamenu",
                    "version_config",
                ];

                foreach (string dir in efl_directories) {
                    DirectoryInfo source_dir = new(Path.Join(_efl_import_path, dir));

                    if (!Directory.Exists(source_dir.FullName))
                        continue;

                    DirectoryInfo target_dir = new(Path.Join(mod.FullName, "efl", "x", dir));
                    source_dir.copy(target_dir);
                }

                if (_efl_import_is_temp_dir) {
                    DirectoryInfo temp = new(_efl_import_path);
                    temp.try_delete(true);
                }

                Log.info($"Imported EFL mod: {_efl_import_id}");

                populate_installed_mods();
            }
            catch (Exception e) {
                Log.error($"Failed to import EFL mod: {e.Message}");
            }

            ImGui.CloseCurrentPopup();
        }

        if (ImGui.Button("Close", button_size)) {
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    public static void show_first_launch() {
        _first_launch_queued = true;

        bool has_all_paths = Config.path_game != string.Empty;

        if (OperatingSystem.IsLinux()) {
            has_all_paths &= Config.path_proton_exe    != string.Empty;
            has_all_paths &= Config.path_proton_prefix != string.Empty;
        }

        if (has_all_paths) {
            _first_launch_queued = false;
            show_checks();
        }
    }

    public static void render_first_launch() {
        if (_first_launch_queued) {
            _first_launch_queued = false;
            ImGui.OpenPopup("First Launch Configuration");
        }

        Vector2 window_size = new(529f, 108f);


        // We also ask for the proton executable and prefix paths on Linux, so we adjust the
        // window size and render those settings.
        if (OperatingSystem.IsLinux()) {
            window_size.Y += 66f;
        }

        ImGui.SetNextWindowPos(ImGui.GetMainViewport().GetCenter(), new Vector2(0.5f));
        ImGui.SetNextWindowSize(window_size);

        if (!ImGui.BeginPopupModal("First Launch Configuration", ImGuiWindowFlags.NoResize)) {
            return;
        }

        // Unfortunately `PathInternal.MaxShortPath` is internal, so we must hardcode 260
        render_config_path("Path to Game", ref config_backup.path_game, 260, locate_game);

        if (OperatingSystem.IsLinux()) {
            render_config_path("Path to Proton Executable", ref config_backup.path_proton_exe,    4096, locate_proton_exe);
            render_config_path("Path to Proton Prefix",     ref config_backup.path_proton_prefix, 4096, locate_proton_prefix);
        }

        bool has_all_paths = config_backup.path_game != string.Empty;

        if (OperatingSystem.IsLinux()) {
            has_all_paths &= config_backup.path_proton_exe    != string.Empty;
            has_all_paths &= config_backup.path_proton_prefix != string.Empty;
        }

        Vector2 button_size = new() {
            X = ImGui.GetContentRegionAvail().X,
            Y = ImGui.GetTextLineHeightWithSpacing(),
        };

        if (!has_all_paths) {
            ImGui.BeginDisabled();
            ImGui.Button("Continue", button_size);
            ImGui.EndDisabled();
        }
        else if (ImGui.Button("Continue", button_size)) {
            Config = config_backup;
            save_config();
            show_checks();

            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }
}
