// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit;

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
public struct LocalizationManager {
    public FhRegionId master_version;
    public FhLangId   lang_text;
    public FhLangId   lang_voice;
    public uint       _0x0C;
    public uint       _0x10;
    public uint       ptr_lockit_0x14;
    public uint       ptr_lockit_0x18;
}
