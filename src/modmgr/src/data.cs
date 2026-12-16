// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Tools.ModManager;

/// <summary>Describes a mod, including non-manifest data.</summary>
internal struct ModData {
    public FhManifest manifest;
    public string     path;
    public bool       enabled;
    public long       size_on_disk;

    public string get_size_string() {
        const long KILOBYTE = 1024;
        const long MEGABYTE = 1024 * KILOBYTE;
        const long GIGABYTE = 1024 * MEGABYTE;

        return size_on_disk switch {
            > GIGABYTE => $"{size_on_disk / (float)GIGABYTE:F1} GB",
            > MEGABYTE => $"{size_on_disk / (float)MEGABYTE:F1} MB",
            > KILOBYTE => $"{size_on_disk / (float)KILOBYTE:F1} KB",
            _          => $"{size_on_disk} B",
        };
    }
}
