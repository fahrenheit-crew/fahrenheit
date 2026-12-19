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

    internal const string modorder_name = "modorder";
    internal static string modorder_fn => Path.Join(FhEnvironment.Finder.Config.FullName, modorder_name);

    internal static bool modorder_save_warned;

    internal static void init() {
        FhApi.Gui.init();

        load_config();
        populate_installed_mods();

        if (Config.first_launch) {
            show_first_launch();
        }
    }

    internal static void save_mod_order() {
        try {
            using FileStream   fs     = File.Open(modorder_fn, FileMode.Create, FileAccess.Write, FileShare.Read);
            using StreamWriter writer = new(fs);

            foreach (ModData mod in installed_mods) {
                writer.WriteLine(mod.manifest.Id);
            }

            modorder_save_warned = false;
        }
        catch (Exception e) {
            if (!modorder_save_warned) {
                Log.error($"Unable to save mod order: {e.Message}");
                modorder_save_warned = true;
            }
        }
    }

    internal static void populate_installed_mods() {
        installed_mods.Clear();

        Log.info("Searching for installed mods...");

        string[] modorder = [];

        // Load mods defined in the saved modorder file
        try {
            modorder = File.ReadAllLines(modorder_fn);

            foreach (string mod_id in modorder) {
                try {
                    try_add_mod(mod_id);
                }
                catch {
                    // Assume the mod has been removed, and do nothing
                }
            }
        }
        catch {
            // Failed to load the modorder file, assume all mods are new
        }

        // Load new mods not in the modorder file, putting them at the bottom
        try {
            foreach (DirectoryInfo mod_dir in FhEnvironment.Finder.Mods.EnumerateDirectories()) {
                if (!modorder.Contains(mod_dir.Name)) {
                    try_add_mod(mod_dir.Name);
                }
            }
        }
        catch (Exception e) {
            Log.error($"Could not find mods: {e.Message}");
        }

        Log.info($"Found {installed_mods.Count} mods");

        // In case any new mods were discovered, we should save the mod order
        save_mod_order();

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
        catch {
            // Failed to read the loadorder file, assume one doesn't exist
        }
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
            temp?.try_delete(true);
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
            mod_dir.copy(dest_dir);

            Log.info($"Installed mod: {manifest.Id}");
        }
        catch (Exception e) {
            Log.error($"Failed to install mod: {e.Message}");
            temp?.try_delete(true);

            return false;
        }

        temp?.try_delete(true);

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
            temp?.try_delete(true);
        }

        DirectoryInfo mod;

        try {
            mod = new(path);
        }
        catch (Exception e) {
            Log.error($"Failed to import EFL mod: {e.Message}");
            return;
        }

        bool has_valid_directory = false;

        foreach (string dir in valid_directories) {
            if (Directory.Exists(Path.Join(mod.FullName, dir))) {
                has_valid_directory = true;
                break;
            }
        }

        if (!has_valid_directory) {
            Log.error($"No valid directory found when importing EFL mod. ({string.Join(", ", valid_directories)})");
            temp?.try_delete();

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

    internal static void try_add_mod(string mod_name) {
        (FhManifest? manifest, ModLoadResult result) load_result = try_load_mod(mod_name);

        if (load_result.result != ModLoadResult.OK) {
            Log.error($"  Failed to load mod {mod_name}: {load_result.result.ToString()}");
            return;
        }

        string mod_path = Path.Join(FhEnvironment.Finder.Mods.FullName, mod_name);

        DirectoryInfo mod_dir;
        long mod_size;

        try {
            mod_dir  = new(mod_path);
            mod_size = ModManagerUtil.get_folder_size(mod_dir);
        }
        catch (Exception e) {
            Log.error($"  Failed to load mod {mod_name}: {e.Message}");
            return;
        }

        ModData mod = new() {
            manifest     = load_result.manifest!,
            path         = mod_dir.FullName,
            enabled      = false,
            size_on_disk = mod_size,
        };

        installed_mods.AddLast(mod);
    }
}
