// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.Numerics;

using LogLine = (Fahrenheit.FhLogLevel level, string message);

namespace Fahrenheit.Tools.ModManager;

internal static partial class ModManager {
    public static List<LogLine> log = [];

    private static class Log {
        public static void add(FhLogLevel level, string message) {
            log.Insert(0, (level, $"[{level}] {message}"));
        }

        public static void info(string message) {
            add(FhLogLevel.Info, message);
        }

        public static void warn(string message) {
            add(FhLogLevel.Warning, message);
        }

        public static void error(string message) {
            add(FhLogLevel.Error, message);
        }

        public static void fatal(string message) {
            add(FhLogLevel.Fatal, message);
        }

        public static void debug(string message) {
            add(FhLogLevel.Debug, message);
        }
    }

    public static void render_log() {
        foreach (LogLine line in log) {
            Vector4 color = line.level switch {
                FhLogLevel.Debug   => new(0.57f, 0.41f, 0.51f, 1f),
                FhLogLevel.Warning => new(0.86f, 0.83f, 0.10f, 1f),
                FhLogLevel.Error   => new(0.88f, 0.20f, 0.12f, 1f),
                FhLogLevel.Fatal   => new(0.63f, 0.07f, 0.00f, 1f),
                FhLogLevel.Trace   => ImGui.GetStyle().Colors[(int)ImGuiCol.Text] with { Z = 0.9f },
                _                  => ImGui.GetStyle().Colors[(int)ImGuiCol.Text],
            };

            ImGui.PushTextWrapPos(0f);
            ImGui.TextColored(color, line.message);
            ImGui.PopTextWrapPos();
        }
    }
}
