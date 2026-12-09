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
    internal static readonly Gui.FhGui Gui = new();

    internal static readonly LinkedList<ModData> installed_mods = [];

    internal static void init() {
        Gui.init();

        load_config();
        populate_installed_mods();
    }

    internal static void populate_installed_mods() {
        installed_mods.Clear();

        Log.info("Searching for installed mods...");

        //TODO: Fix issue wherein the mod order is not kept between sessions

        foreach (DirectoryInfo mod_dir in FhEnvironment.Finder.Mods.EnumerateDirectories()) {
            string mod_name = mod_dir.Name;

            Log.info($"Trying to load mod {mod_name}...");

            (FhManifest? manifest, ModLoadResult result) load_result = try_load_mod(mod_name);

            if (load_result.result == ModLoadResult.OK) {
                ModData mod = new() {
                    manifest = load_result.manifest!,
                    path = mod_dir.FullName,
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

        try {
            string loadorder_path = Path.Join(FhEnvironment.Finder.Mods.FullName, "loadorder");
            string[] loadorder = File.ReadAllLines(loadorder_path);

            LinkedListNode<ModData>? mod = installed_mods.First;

            while (mod != null) {
                if (loadorder.Contains(mod.Value.manifest.Id)) {
                    mod.ValueRef.enabled = true;
                }

                mod = mod.Next;
            }
        }
        catch { }
    }

    internal static bool install_mod(string path) {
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

                try {
                    DirectoryInfo tmp_dir = new("./tmp_mod");
                    tmp_dir.Delete(true);
                }
                catch { }

                return false;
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

            Log.info($"Installed mod: {manifest.Id}");
        }
        catch (Exception e) {
            Log.error($"Failed to install mod: {e.Message}");

            try {
                DirectoryInfo tmp_dir = new("./tmp_mod");
                tmp_dir.Delete(true);
            }
            catch { }

            return false;
        }

        try {
            DirectoryInfo tmp_dir = new("./tmp_mod");
            tmp_dir.Delete(true);
        }
        catch { }

        return true;
    }

    internal static void import_efl(string path) {
        ReadOnlySpan<string> valid_directories = [
            "ffx_data",
            "ffx_ps2",
            "ffx-2_data",
            "metamenu",
            "version_config",
        ];

        if (File.Exists(path)) {
            try {
                ZipArchive file = ZipFile.OpenRead(path);

                file.ExtractToDirectory("./tmp_mod");

                DirectoryInfo mod_dir = new("./tmp_mod");

                bool zip_has_valid_directory = false;

                foreach (string dir in valid_directories) {
                    if (Directory.Exists(Path.Join(mod_dir.FullName, dir))) {
                        zip_has_valid_directory = true;
                        break;
                    }
                }

                if (!zip_has_valid_directory) {
                    // We automatically handle zipping up the mod's entire folder
                    if (mod_dir.GetDirectories().Length == 1) {
                        mod_dir = mod_dir.GetDirectories()[0];
                    }

                    // We also automatically handle there being a 'mods' folder for ffgriever's EFL
                    foreach (DirectoryInfo subdir in mod_dir.EnumerateDirectories()) {
                        if (subdir.Name == "mods") {
                            mod_dir = subdir;
                        }
                    }
                }

                path = mod_dir.FullName;
            }
            catch (Exception e) {
                Log.error($"Failed to import EFL mod: {e.Message}");

                try {
                    DirectoryInfo tmp_dir = new("./tmp_mod");
                    tmp_dir.Delete(true);
                }
                catch { }

                return;
            }
        }

        DirectoryInfo mod = new(path);

        bool has_valid_directory = false;

        foreach (string dir in valid_directories) {
            if (Directory.Exists(Path.Join(mod.FullName, dir))) {
                has_valid_directory = true;
                break;
            }
        }

        if (!has_valid_directory) {
            Log.error($"No valid directory found when importing EFL mod. ({string.Join(", ", valid_directories)})");

            try {
                DirectoryInfo tmp_dir = new("./tmp_mod");
                tmp_dir.Delete(true);
            }
            catch { }

            return;
        }

        Console.WriteLine("Showing 'Import EFL Mod' popup!");

        show_import_efl(path);
    }

    internal static void import_modpack(string path) {
        Log.info($"Importing modpack: {Path.GetFileNameWithoutExtension(path)}");

        try {
            ZipArchive file = ZipFile.OpenRead(path);

            DirectoryInfo pack = new("./tmp_pack");

            file.ExtractToDirectory(pack.FullName);

            // We automatically handle manual zips of the 'mods' folder
            // instead of manager-exported packs
            if (pack.GetDirectories().Length == 1 && pack.GetDirectories()[0].GetFiles().Length == 0) {
                pack = pack.GetDirectories()[0];
            }

            foreach (DirectoryInfo mod in pack.EnumerateDirectories()) {
                install_mod(mod.FullName);
            }

            pack.Delete(true);
        }
        catch (Exception e) {
            Log.error($"Failed to import modpack: {e.Message}");
            return;
        }

        populate_installed_mods();
    }

    internal static void export_modpack(string pack_path) {
        List<string> mod_paths = [];

        foreach (ModData data in installed_mods) {
            if (data.enabled) {
                mod_paths.Add(data.path);
            }
        }

        try {
            ZipArchive pack = ZipFile.Open(pack_path, ZipArchiveMode.Update);

            foreach (string mod in mod_paths) {
                pack.CreateEntryFromFile(mod, Path.GetDirectoryName(mod)!);
            }
        }
        catch (Exception e) {
            Log.error($"Failed to export modpack: {e.Message}");
            return;
        }

        Log.info($"Exported modpack to {pack_path}");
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
