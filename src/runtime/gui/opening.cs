// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime.Gui;

/// <summary>
///     Implements Fahrenheit's replacement opening sequence.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public sealed unsafe class FhBootUiModule : FhModule {

    private enum BootUiStage {
        END   = 0,
        SE    = 1,
        FH    = 2,
        ERROR = 3,
    }

    // Textures
    private static readonly FhTexture  _tex_se = new("/FFX_Data/GameData/PS3Data/map/titl/titl02/2d/tex/D3D11/0_0_512_448_0.dds.phyre", FhTextureType.GAME_PHYRE_2D);
    private static          FhTexture? _tex_fh_x;
    private static          FhTexture? _tex_fh_x2;

    // Internal timing
    private const  float _time_total      = 8F;
    private static float _time_current    = _time_total;
    private static float _time_transition = _time_total / 2;

    private static          bool       _transition_active = false;
    private static readonly FadeHelper _transition        = new(0, 0, 0.5F);

    // Transition state
    private static BootUiStage _stage = BootUiStage.END;

    public FhBootUiModule() { }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        string path_x  = Path.Join(mod_context.Paths.ResourcesDir.FullName, "fh_x_boot_512.png");
        string path_x2 = Path.Join(mod_context.Paths.ResourcesDir.FullName, "fh_x2_boot_512.png");

        _tex_fh_x  = new(path_x,  FhTextureType.DISK);
        _tex_fh_x2 = new(path_x2, FhTextureType.DISK);

        return FhCall.PhyreScene_beginRenderOpeningScreen.hook(this, h_open_begin)
            && FhCall.PhyreScene_isOpeningScreenPlaying  .hook(this, h_open_active);
    }

    /// <summary>
    ///     Begins the game's "opening" sequence.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private void h_open_begin(byte* ptr_this) {
        PApplication* ptr_pa = FhCall.Phyre_PFramework_PApplication_GetApplication.fnptr!();
        FhCall.Phyre_PRendering_PRendererBase_setClearColor.fnptr!((byte*) ptr_pa + 0x124, 0, 0, 0, 1);

        bool success = FhApi.Resources.load_texture(_tex_se)
                    && FhApi.Resources.load_texture(_tex_fh_x!)
                    && FhApi.Resources.load_texture(_tex_fh_x2!);

        if (!success) {
            _logger.Warning("Failed to load opening sequence textures. Aborting.");

            FhCall.PhyreScene_beginRenderOpeningScreen.chain_from(h_open_begin).fnptr!(ptr_this);
            _stage = BootUiStage.ERROR;

            return;
        }

        /* [fkelava 06/11/26 17:09]
         * There is no opening screen Iggy UI anymore. We have to force the corresponding
         * pointer to null or the game will take an access violation.
         */

        *(uint*) (ptr_this + FhUtil.select(0x10DC8, 0xFFF0, 0xFFF0)) = 0;
        _stage = BootUiStage.SE;
    }

    /// <summary>
    ///     Determines whether the opening sequence is still ongoing.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private byte h_open_active(byte* ptr_this) {
        if (_stage == BootUiStage.ERROR) {
            return FhCall.PhyreScene_isOpeningScreenPlaying.chain_from(h_open_active).fnptr!(ptr_this);
        }

        if (_stage == BootUiStage.END) {
            if (!FhApi.Resources.unload_texture(_tex_se)    ||
                !FhApi.Resources.unload_texture(_tex_fh_x!) ||
                !FhApi.Resources.unload_texture(_tex_fh_x2!)
            ) {
                _logger.Warning("Failed to unload opening sequence textures.");
            }

            return 0;
        }

        return 1;
    }

    /// <summary>
    ///     Displays the Square Enix logo.
    /// </summary>
    public static void ui_logo_se() {
        if (!_tex_se.try_use(out ImTextureRef tex_sqex, out FhTextureMetadata? tex_sqex_data))
            return;

        ImGuiViewportPtr ptr_viewport = ImGui.GetMainViewport();
        ImDrawListPtr    ptr_draw     = ImGui.GetBackgroundDrawList();

        Vector2 logo_sqex_pos         = new(676f, 719f);
        Vector2 logo_sqex_size        = new(697f,  97f);
        Vector2 logo_sqex_scaled_size = new(654f,  68f);

        Rect screen    = new() { pos = ptr_viewport.WorkSize / 2f };
        UV   screen_uv = screen
            .expand(logo_sqex_scaled_size, Alignment2D.CENTER)
            .as_uv ();

        UV tex_uv = new Rect {
            pos  = logo_sqex_pos,
            size = logo_sqex_size,
        }.as_uv(tex_sqex_data.size);

        ptr_draw.AddImage(
            tex_sqex,
            screen_uv.p0,
            screen_uv.p1,
            tex_uv.p0,
            tex_uv.p1
        );
    }

    /// <summary>
    ///     Displays the Fahrenheit logo.
    /// </summary>
    public static void ui_logo_fh() {
        if (!_tex_fh_x !.try_use(out ImTextureRef tex_x,  out FhTextureMetadata? data_x)
        ||  !_tex_fh_x2!.try_use(out ImTextureRef tex_x2, out FhTextureMetadata? data_x2))
            return;

        ImTextureRef      tex  = FhUtil.select(tex_x,  tex_x2,  tex_x2);
        FhTextureMetadata data = FhUtil.select(data_x, data_x2, data_x2);

        ImGuiViewportPtr ptr_viewport = ImGui.GetMainViewport();
        ImDrawListPtr    ptr_draw     = ImGui.GetBackgroundDrawList();

        Rect screen    = new() { pos = ptr_viewport.WorkSize / 2f };
        UV   screen_uv = screen
            .expand(data.size, Alignment2D.CENTER)
            .as_uv ();

        UV tex_uv = new Rect {
            pos  = Vector2.Zero,
            size = data.size,
        }.as_uv(data.size, false);

        ptr_draw.AddImage(
            tex,
            screen_uv.p0,
            screen_uv.p1,
            tex_uv.p0,
            tex_uv.p1
        );
    }

    /// <summary>
    ///     Render a full-screen fade as provided by <see cref="_transition"/>.
    /// </summary>
    private static  void ui_fade(float delta_time) {
        if (_transition.is_done) return;

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();
        draw.AddRectFilled(Vector2.Zero, FhApi.Gui.display_size, _transition.get_color());

        _transition.tick(delta_time);
    }

    public override void render_imgui() {
        if (_stage == BootUiStage.END)
            return;

        ImGuiIOPtr io = ImGui.GetIO();
        float      dt = io.DeltaTime;

        /* [fkelava 12/12/26 21:05]
         * When the game boots, due to a pervasive bug in the Remasters that causes
         * up to 20-second hangs while enumerating input devices, the delta time might
         * be excessively large. We have to ignore it if so.
         */

        if (dt > 1F)
            return;

        BootUiStage stage_next = _stage switch {
            BootUiStage.SE => BootUiStage.FH,
            BootUiStage.FH => BootUiStage.END,
            _              => throw new UnreachableException()
        };

        if      (_stage == BootUiStage.SE) ui_logo_se();
        else if (_stage == BootUiStage.FH) ui_logo_fh();

        if ((_time_current = float.Max(_time_transition, _time_current - dt)) > _time_transition)
            return;

        if (!_transition_active) {
            _transition_active = true;
            _transition.restart(0x0000_0000, 0xFF00_0000, 0.5F, () => {
                _stage = stage_next;
                _transition.restart(0xFF00_0000, 0x0000_0000);
            });
        }

        if (!_transition.is_done && _stage is not BootUiStage.END) {
            ui_fade(dt);
            return;
        }

        _time_transition   = 0F;
        _transition_active = false;
    }

}
