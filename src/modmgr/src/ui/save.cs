// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.Diagnostics.CodeAnalysis;

namespace Fahrenheit.Tools.ModManager;

internal static partial class ModManager {
    private const string SAVE_TRANSFER_TARGET_1 = "default";
    private const string SAVE_TRANSFER_TARGET_2 = "extra";

    private static bool _save_transfer_queued;

    private static int _save_transfer_count_x;
    private static int _save_transfer_count_x2;
    private static int _save_transfer_count_lm;

    private static string _save_transfer_path = string.Empty;

    private static bool try_get_saves_path([NotNullWhen(true)] out string? saves_path) {
        saves_path = null;

        if (OperatingSystem.IsLinux() && Config.path_proton_prefix == string.Empty) {
            return false;
        }

        string documents = OperatingSystem.IsLinux()
            ? Path.Join(
                Config.path_proton_prefix,
                "pfx",
                "drive_c",
                "users",
                "steamuser",
                "Documents"
            )
            : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        saves_path = Path.Join(
            documents,
            "Square Enix",
            "FINAL FANTASY X&X-2 HD Remaster"
        );

        return Directory.Exists(saves_path);
    }

    private static int count_saves(string path, string prefix) {
        int count = 0;

        for (int i = 1; i < 200; i++) {
            string filepath = Path.Join(path, $"{prefix}{i:D03}");

            if (File.Exists(filepath)) {
                count += 1;
            }
        }

        return count;
    }

    private static bool check_for_saves() {
        if (!try_get_saves_path(out string? saves_path)) {
            return false;
        }

        _save_transfer_path = saves_path;

        string saves_x  = Path.Join(saves_path, "FINAL FANTASY X");
        string saves_x2 = Path.Join(saves_path, "FINAL FANTASY X-2");
        string saves_lm = Path.Join(saves_path, "FINAL FANTASY X-2 LAST MISSION");

        _save_transfer_count_x  = count_saves(saves_x,  "ffx_");
        _save_transfer_count_x2 = count_saves(saves_x2, "ffx2_");
        _save_transfer_count_lm = count_saves(saves_lm, "ffx2_");

        return _save_transfer_count_x  != 0
            || _save_transfer_count_x2 != 0
            || _save_transfer_count_lm != 0;
    }

    private static void show_save_transfer() {
        if (!check_for_saves()) {
            if (OperatingSystem.IsLinux()) {
                Log.error("Could not transfer saves: proton prefix path may be not set or invalid");
            }

            if (Config.first_launch) {
                //Config.first_launch = false;
                save_config();

                return;
            }
        }

        _save_transfer_queued = true;
    }

    private static void render_save_transfer_line(FhGameId game) {
        int count = game switch {
            FhGameId.FFX    => _save_transfer_count_x,
            FhGameId.FFX2   => _save_transfer_count_x2,
            FhGameId.FFX2LM => _save_transfer_count_lm,

            _ => throw new NotImplementedException(),
        };

        string text = game switch {
            FhGameId.FFX    => $"FINAL FANTASY X: {count}",
            FhGameId.FFX2   => $"FINAL FANTASY X-2: {count}",
            FhGameId.FFX2LM => $"FINAL FANTASY X-2 LAST MISSION: {count}",

            _ => throw new NotImplementedException(),
        };

        Vector2 spacing = ImGui.GetStyle().ItemInnerSpacing;

        ImGui.SetCursorPosY(ImGui.GetCursorPosY() + spacing.Y);

        ImGui.Text(text);

        float right = ImGui.GetCursorPosX() + ImGui.GetContentRegionAvail().X;

        string button_text = "Transfer";
        float  text_width  = ImGui.CalcTextSize(button_text).X;

        Vector2 button_size = new() {
            X = text_width + ImGui.GetStyle().ItemInnerSpacing.X * 2f,
            Y = ImGui.GetTextLineHeight() + spacing.Y * 2f,
        };

        ImGui.SameLine(right - button_size.X);

        ImGui.SetCursorPosY(ImGui.GetCursorPosY() - spacing.Y);

        if (count == 0) {
            ImGui.BeginDisabled();
            ImGui.Button($"{button_text}##{game}", button_size);
            ImGui.EndDisabled();
        }
        else if (ImGui.Button($"{button_text}##{game}", button_size)) {
            transfer_saves(game);
        }
    }

    private static void render_save_transfer() {
        if (_save_transfer_queued) {
            _save_transfer_queued = false;
            ImGui.OpenPopup("Save Transfer");
        }

        ImGui.SetNextWindowPos(ImGui.GetMainViewport().GetCenter(), new Vector2(0.5f));
        ImGui.SetNextWindowSize(new Vector2(420f, 332f));

        if (!ImGui.BeginPopupModal("Save Transfer", ImGuiWindowFlags.NoResize)) {
            return;
        }

        Vector2 button_size = new() {
            X = ImGui.GetContentRegionAvail().X,
            Y = ImGui.GetTextLineHeightWithSpacing(),
        };

        if (   _save_transfer_count_x == 0
            && _save_transfer_count_x2 == 0
            && _save_transfer_count_lm == 0
        ) {
            ImGui.Text("No saves found to transfer.");

            if (ImGui.Button("Close", button_size)) {
                if (Config.first_launch) {
                    Config.first_launch = false;
                    save_config();
                }

                ImGui.CloseCurrentPopup();
            }

            ImGui.EndPopup();
            return;
        }

        ImGui.Text("Found save files:");

        ImGui.Indent();
        render_save_transfer_line(FhGameId.FFX);
        render_save_transfer_line(FhGameId.FFX2);
        render_save_transfer_line(FhGameId.FFX2LM);
        ImGui.Unindent();

        ImGui.Separator();

        ImGui.Text("Transferred save files will be copied to:");

        ImGui.Indent();
        ImGui.Text("The 'default' set for saves 001–100 and the autosave.");
        ImGui.Text("The 'extra' set for saves 101–199.");
        ImGui.Unindent();

        Vector4 warning_yellow = new(0.86f, 0.83f, 0.10f, 1f);

        ImGui.TextColored(warning_yellow, "Transferring may overwrite existing saves in those sets.");

        ImGui.Separator();

        if (ImGui.Button("Close", button_size)) {
            if (Config.first_launch) {
                Config.first_launch = false;
                save_config();
            }

            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private static void transfer_saves(FhGameId game) {
        string game_name = game switch {
            FhGameId.FFX    => "FINAL FANTASY X",
            FhGameId.FFX2   => "FINAL FANTASY X-2",
            FhGameId.FFX2LM => "FINAL FANTASY X-2 LAST MISSION",

            _ => throw new NotImplementedException(),
        };

        string save_prefix = game switch {
            FhGameId.FFX    => "ffx_",
            FhGameId.FFX2   or FhGameId.FFX2LM => "ffx2_",

            _ => throw new NotImplementedException(),
        };

        string path_vanilla      = Path.Join(_save_transfer_path, game_name);
        string path_fahrenheit_1 = Path.Join(FhEnvironment.Finder.Saves.FullName, "0", SAVE_TRANSFER_TARGET_1, game_name);
        string path_fahrenheit_2 = Path.Join(FhEnvironment.Finder.Saves.FullName, "0", SAVE_TRANSFER_TARGET_2, game_name);

        try {
            Directory.CreateDirectory(path_fahrenheit_1);
        }
        catch (Exception e) {
            Log.error($"Failed to transfer saves: {e.Message}");
            return;
        }

        for (int i = 0; i < 101; i++) {
            string filename = $"{save_prefix}{i:D03}";
            string filepath = Path.Join(path_vanilla, filename);

            try {
                string dest = Path.Join(path_fahrenheit_1, filename);
                File.Copy(filepath, dest, true);
            }
            catch {
                /* Ignored */
            }
        }

        for (int i = 100; i < 200; i++) {
            string filename = $"{save_prefix}{i:D03}";
            string filepath = Path.Join(path_vanilla, filename);

            try {
                // Only create the extra set if necessary
                if (File.Exists(filepath)) {
                    Directory.CreateDirectory(path_fahrenheit_2);
                }
            }
            catch (Exception e) {
                Log.error($"Failed to transfer saves: {e.Message}");
                return;
            }

            try {
                string dest = Path.Join(path_fahrenheit_2, filename);
                File.Copy(filepath, dest, true);
            }
            catch {
                /* Ignored */
            }
        }

        Log.info($"Saves transferred for {game_name}");
    }
}
