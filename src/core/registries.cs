// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit;

public static class FhRegistries {
    public static readonly FhCommonRegistries  Common = new();
    public static readonly FFX.FhXRegistries   FFX    = new();
    public static readonly FFX2.FhX2Registries FFX2   = new();
}

public class FhCommonRegistries {
    public readonly FhSaveUiRegistry     SaveUi     = new();
    public readonly FhSettingsUiRegistry SettingsUi = new();
}

public class FhSaveUiRegistry : FhModuleRegistry<FhSaveUi> {
    protected override string get_name()      => "Save UI Registry";
    protected override string get_elem_name() => "Save UI";
}

public class FhSettingsUiRegistry : FhModuleRegistry<FhSettingsUi> {
    protected override string get_name()      => "Settings UI Registry";
    protected override string get_elem_name() => "Settings UI";
}
