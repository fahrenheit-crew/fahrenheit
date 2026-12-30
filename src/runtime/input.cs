// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime;

/// <summary>
///     Controls the polling of various input devices.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public sealed class FhInputControlModule : FhModule {

    public FhInputControlModule() { }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        return FhCall.Phyre_PFramework_PInputDevicePadKeyboard_read   .hook(this, h_input_kb)
            && FhCall.Phyre_PFramework_PInputDevicePadMouse_read      .hook(this, h_input_m)
            && FhCall.Phyre_PFramework_PInputDevicePadXInput_read     .hook(this, h_input_gx)
            && FhCall.Phyre_PFramework_PInputDevicePadDirectInput_read.hook(this, h_input_gd);
    }

    /// <summary>
    ///     Allows interception of raw input from the game, redirecting it to ImGui if appropriate.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private void h_input_kb(uint ptr_this) {
        ImGuiIOPtr io = ImGui.GetIO();
        if (FhApi.Input.lock_get() || io.WantCaptureKeyboard)
            return;

        FhCall.Phyre_PFramework_PInputDevicePadKeyboard_read.chain_from(h_input_kb).fnptr!(ptr_this);
    }

    /// <summary>
    ///     Allows interception of raw input from the game, redirecting it to ImGui if appropriate.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private void h_input_m(uint ptr_this) {
        ImGuiIOPtr io = ImGui.GetIO();
        if (FhApi.Input.lock_get() || io.WantCaptureMouse)
            return;

        FhCall.Phyre_PFramework_PInputDevicePadMouse_read.chain_from(h_input_m).fnptr!(ptr_this);
    }

    /// <summary>
    ///     Allows interception of raw input from the game, redirecting it to ImGui if appropriate.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private void h_input_gx(uint ptr_this) {
        ImGuiIOPtr io = ImGui.GetIO();
        if (FhApi.Input.lock_get() || io.WantCaptureKeyboard)
            return;

        FhCall.Phyre_PFramework_PInputDevicePadXInput_read.chain_from(h_input_gx).fnptr!(ptr_this);
    }

    /// <summary>
    ///     Allows interception of raw input from the game, redirecting it to ImGui if appropriate.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private void h_input_gd(uint ptr_this) {
        ImGuiIOPtr io = ImGui.GetIO();
        if (FhApi.Input.lock_get() || io.WantCaptureKeyboard)
            return;

        FhCall.Phyre_PFramework_PInputDevicePadDirectInput_read.chain_from(h_input_gd).fnptr!(ptr_this);
    }
}
