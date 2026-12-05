// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.Numerics;

namespace Fahrenheit.Tools.ModManager;

internal static unsafe partial class ModManager {
    private static bool _initialized_dockspace;

    public static void render() {
        // ImGui.ShowDemoWindow();

        ImGuiWindowFlags main_window_flags =
                ImGuiWindowFlags.MenuBar
              | ImGuiWindowFlags.NoDecoration
              | ImGuiWindowFlags.NoMove
              | ImGuiWindowFlags.NoBringToFrontOnFocus;

        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 0f);

        ImGui.SetNextWindowPos(new(0, 0));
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

        float buttons_height = buttons_size.Y + ImGui.GetStyle().ItemSpacing.Y * 2f + ImGui.GetStyle().SeparatorSize * 2f;

        Vector2 dockspace_size = ImGui.GetContentRegionAvail();
        dockspace_size.Y -= buttons_height;

        uint dockspace_id = ImGui.GetID("ManagerDockspace");
        ImGui.DockSpace(dockspace_id, dockspace_size, ImGuiDockNodeFlags.NoUndocking);

        if (!_initialized_dockspace) {
            _initialized_dockspace = true;

            ImGuiP.DockBuilderRemoveNode(dockspace_id);

            ImGuiP.DockBuilderAddNode(dockspace_id, ImGuiDockNodeFlags.NoUndocking);

            ImGuiP.DockBuilderSetNodeSize(dockspace_id, ImGui.GetWindowSize());

            uint main = dockspace_id;

            uint logger = ImGuiP.DockBuilderSplitNode(main, ImGuiDir.Down, 0.25f, null, &main);

            ImGuiP.DockBuilderDockWindow("Mods", main);
            ImGuiP.DockBuilderDockWindow("Log", logger);
        }

        _render_menu_bar();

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

        if (ImGui.Button("Final Fantasy X", button_size)) {
            play(FhGameId.FFX);
        }

        ImGui.SameLine();

        if (ImGui.Button("Final Fantasy X-2", button_size)) {
            play(FhGameId.FFX2);
        }

        ImGui.SameLine();

        if (ImGui.Button("Final Fantasy X-2 LAST MISSION", button_size)) {
            play(FhGameId.FFX2LM);
        }

        ImGui.Separator();

        ImGui.End();

        // Additional windows
        render_config();
    }
}
