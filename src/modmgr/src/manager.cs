// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.IO;
using System.IO.Compression;
using System.Text.Json;

namespace Fahrenheit.Tools.ModManager;

internal enum ModLoadResult {
    OK = 0,

    MISSING_MANIFEST = 1,
    INVALID_MANIFEST = 2,
    FAILED_TO_OPEN   = 3,
}

internal static partial class ModManager {
    internal static Gui.FhGui Gui = new();

    internal static LinkedList<ModData> installed_mods = [];

    internal static void init() {
        Gui.init();

        load_config();
        populate_installed_mods();
    }

    internal static void populate_installed_mods() {
        installed_mods = [];

        Log.info("Searching for installed mods...");

        foreach (DirectoryInfo mod_dir in FhEnvironment.Finder.Mods.EnumerateDirectories()) {
            string mod_name = mod_dir.Name;

            Log.info($"Trying to load mod {mod_name}...");

            (FhManifest? manifest, ModLoadResult result) load_result = try_load_mod(mod_name);

            if (load_result.result == ModLoadResult.OK) {
                ModData mod = new() {
                    manifest = load_result.manifest!,
                    enabled = false,
                    size_on_disk = ModManagerUtil.get_folder_size(mod_dir),
                };

                installed_mods.AddLast(mod);

                (FhLogLevel level, string message) log_line = log[0];
                log_line.message += " Loaded mod!";
                log[0] = log_line;
            } else {
                Log.error($"  Failed to load mod: {load_result.result.ToString()}");
            }
        }
    }

    internal static void install_mod(string path) {
        if (File.Exists(path)) {
            try {
                ZipArchive file = ZipFile.OpenRead(path);

                file.ExtractToDirectory("./tmp_mod");

                DirectoryInfo mod_dir = new("./tmp_mod");

                // We automatically handle zipping up the mod's entire folder
                // instead of only the contained files
                if (mod_dir.GetFiles().Length == 0) {
                    mod_dir = mod_dir.GetDirectories()[0];
                }

                path = mod_dir.FullName;
            }
            catch (Exception e) {
                Log.error($"Failed to install mod: {e.Message}");
                return;
            }
        }

        try {
            DirectoryInfo mod_dir = new(path);

            string? manifest_fn = null;

            foreach (FileInfo file in mod_dir.EnumerateFiles()) {
                if (file.Name.EndsWith(".manifest.json")) {
                    manifest_fn = file.FullName;
                }
            }

            // string manifest_fn = Path.Join(mod_dir.FullName, $"{mod_dir.Name}.manifest.json");
            if (manifest_fn == null) {
                throw new Exception("No manifest found");
            }

            using FileStream manifest_fs = File.OpenRead(manifest_fn);

            FhManifest? manifest = JsonSerializer.Deserialize<FhManifest>(manifest_fs, FhUtil.InternalJsonOpts);

            if (manifest is null) {
                throw new Exception("Invalid manifest");
            }

            DirectoryInfo dest_dir = new(Path.Join(FhEnvironment.Finder.Mods.FullName, manifest.Id));
            mod_dir.Copy(dest_dir);
        }
        catch (Exception e) {
            Log.error($"Failed to install mod: {e.Message}");
        }

        try {
            DirectoryInfo tmp_dir = new("./tmp_mod");
            tmp_dir.Delete(true);
        }
        catch { }

        populate_installed_mods();
    }

    internal static (FhManifest? manifest, ModLoadResult result) try_load_mod(string mod_name) {
        string manifest_fn = Path.Join(FhEnvironment.Finder.Mods.FullName, mod_name, $"{mod_name}.manifest.json");

        if (!File.Exists(manifest_fn)) {
            return (null, ModLoadResult.MISSING_MANIFEST);
        }

        try {
            using FileStream manifest_fs = File.OpenRead(manifest_fn);

            FhManifest? manifest = JsonSerializer.Deserialize<FhManifest>(manifest_fs, FhUtil.InternalJsonOpts);

            if (manifest is null) {
                return (null, ModLoadResult.INVALID_MANIFEST);
            }

            return (manifest, ModLoadResult.OK);
        }
        catch (Exception e) {
            Log.error(e.Message);
            return (null, ModLoadResult.FAILED_TO_OPEN);
        }
    }
}
