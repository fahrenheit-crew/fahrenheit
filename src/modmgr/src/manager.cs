// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

internal enum ModLoadResult {
    OK = 0,

    MANIFEST_MISSING = 1,
    MANIFEST_INVALID = 2,
    FAILED_TO_OPEN   = 3,
}

internal static partial class ModManager {
    internal static readonly LinkedList<ModData> installed_mods = [];

    internal static void init() {
        FhApi.Gui.init();

        load_config();
        populate_installed_mods();

        if (Config.first_launch) {
            show_first_launch();
        }
    }

    internal static void populate_installed_mods() {
        installed_mods.Clear();

        Log.info("Searching for installed mods...");

        //TODO: Fix issue wherein the mod order is not kept between sessions

        foreach (DirectoryInfo mod_dir in FhEnvironment.Finder.Mods.EnumerateDirectories()) {
            string mod_name = mod_dir.Name;

            (FhManifest? manifest, ModLoadResult result) load_result = try_load_mod(mod_name);

            if (load_result.result == ModLoadResult.OK) {
                ModData mod = new() {
                    manifest     = load_result.manifest!,
                    path         = mod_dir.FullName,
                    enabled      = false,
                    size_on_disk = ModManagerUtil.get_folder_size(mod_dir),
                };

                installed_mods.AddLast(mod);
            } else {
                Log.error($"  Failed to load mod: {load_result.result.ToString()}");
            }
        }

        Log.info($"Found {installed_mods.Count} mods");

        try {
            string   loadorder_path = Path.Join(FhEnvironment.Finder.Mods.FullName, "loadorder");
            string[] loadorder      = File.ReadAllLines(loadorder_path);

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
        DirectoryInfo? temp = null;

        // First, try unzipping a file. If this fails, we were given
        // a directory instead, and can proceed as normal.
        try {
            ZipArchive file = ZipFile.OpenRead(path);

            temp = Directory.CreateTempSubdirectory();

            file.ExtractToDirectory(temp.FullName);

            DirectoryInfo zip_dir = new(temp.FullName);

            // We automatically handle zipping up the mod's entire folder
            // instead of only the contained files
            if (zip_dir.GetFiles().Length == 0) {
                zip_dir = zip_dir.GetDirectories()[0];
            }

            path = zip_dir.FullName;
        }
        catch {
            temp?.TryDelete(true);
        }

        // Now we can load the mod from the supplied directory.
        // If it was unzipped, the directory will be a temporary one.
        try {
            DirectoryInfo mod_dir = new(path);

            string? manifest_fn = null;

            foreach (FileInfo file in mod_dir.EnumerateFiles("*.manifest.json")) {
                manifest_fn = file.FullName;
                break;
            }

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
            temp?.TryDelete(true);

            return false;
        }

        temp?.TryDelete(true);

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

        DirectoryInfo? temp = null;

        try {
            ZipArchive file = ZipFile.OpenRead(path);

            temp = Directory.CreateTempSubdirectory();

            file.ExtractToDirectory(temp.FullName);

            DirectoryInfo zip_dir = new(temp.FullName);

            bool zip_has_valid_directory = false;

            foreach (string dir in valid_directories) {
                if (Directory.Exists(Path.Join(zip_dir.FullName, dir))) {
                    zip_has_valid_directory = true;
                    break;
                }
            }

            if (!zip_has_valid_directory) {
                // We automatically handle zipping up the mod's entire folder
                if (zip_dir.GetDirectories().Length == 1) {
                    zip_dir = zip_dir.GetDirectories()[0];
                }

                // We also automatically handle there being a 'mods' folder for ffgriever's EFL
                foreach (DirectoryInfo subdir in zip_dir.EnumerateDirectories()) {
                    if (subdir.Name == "mods") {
                        zip_dir = subdir;
                    }
                }
            }

            path = zip_dir.FullName;
        }
        catch {
            temp?.TryDelete(true);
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
            temp?.TryDelete();

            return;
        }

        show_import_efl(path, temp != null);
    }

    internal static (FhManifest? manifest, ModLoadResult result) try_load_mod(string mod_name) {
        string manifest_fn = Path.Join(FhEnvironment.Finder.Mods.FullName, mod_name, $"{mod_name}.manifest.json");

        try {
            using FileStream manifest_fs = File.OpenRead(manifest_fn);

            FhManifest? manifest = JsonSerializer.Deserialize<FhManifest>(manifest_fs, FhUtil.InternalJsonOpts);

            if (manifest is null) {
                return (null, ModLoadResult.MANIFEST_INVALID);
            }

            return (manifest, ModLoadResult.OK);
        }
        catch (FileNotFoundException) {
            return (null, ModLoadResult.MANIFEST_MISSING);
        }
        catch (Exception e) {
            Log.error(e.Message);
            return (null, ModLoadResult.FAILED_TO_OPEN);
        }
    }
}
