// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

public static partial class ModManagerUtil {
    [GeneratedRegex("^[A-Za-z0-9._][A-Za-z0-9._-]*$")]
    internal static partial Regex regex_valid_filename { get; }

    public static bool is_valid_filename(string filename) {
        try {
            return regex_valid_filename.IsMatch(filename);
        }
        catch (Exception e) {
            try {
                ModManager.Log.error($"Could not verify filename '{filename}': {e.Message}");
            }
            catch {
                ModManager.Log.error("Could not verify filename");
            }

            return false;
        }
    }

    /// <summary>Calculate the size of a folder on disk.</summary>
    /// <param name="dir">The directory to calculate the size of.</param>
    /// <remarks>
    ///     This method may throw various exceptions from: <ul>
    ///         <li><see cref="FileInfo.Length"/></li>
    ///         <li><see cref="DirectoryInfo.GetFiles()"/></li>
    ///         <li><see cref="DirectoryInfo.GetDirectories()"/></li>
    ///     </ul>
    /// </remarks>
    public static long get_folder_size(DirectoryInfo dir) {
        long size = 0;

        foreach (FileInfo file in dir.GetFiles()) {
            size += file.Length;
        }

        foreach (DirectoryInfo subdir in dir.GetDirectories()) {
            size += get_folder_size(subdir);
        }

        return size;
    }

    /// <summary>Copy this directory to another one.</summary>
    /// <param name="source">The directory to copy.</param>
    /// <param name="destination">The directory to copy to.</param>
    /// <remarks>
    ///     This method may throw various exceptions from: <ul>
    ///         <li><see cref="Directory.CreateDirectory(string)"/></li>
    ///         <li><see cref="DirectoryInfo.GetFiles()"/></li>
    ///         <li><see cref="DirectoryInfo.GetDirectories()"/></li>
    ///     </ul>
    /// </remarks>
    public static void copy(this DirectoryInfo source, DirectoryInfo destination) {
        Directory.CreateDirectory(destination.FullName);

        foreach (FileInfo file in source.GetFiles()) {
            file.CopyTo(Path.Join(destination.FullName, file.Name), true);
        }

        foreach (DirectoryInfo sub_dir in source.GetDirectories()) {
            DirectoryInfo sub_dest = new(Path.Join(destination.FullName, sub_dir.Name));
            sub_dir.copy(sub_dest);
        }
    }

    public static void try_delete(this DirectoryInfo directory, bool recursive = false) {
        try {
            directory.Delete(recursive);
        }
        catch {
            // Ignored
        }
    }
}
