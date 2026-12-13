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
        ERROR  = 0,
        SE     = 1,
        SE_OUT = 2,
        FH_IN  = 3,
        FH     = 4,
        FH_OUT = 5,
        END    = 6,
    }

    private const uint COLOR_BLACK = 0xFF00_0000;
    private const uint COLOR_TRANS = 0x0000_0000;

    private const float TIME_FADE  = 0.5F;
    private const float TIME_STAGE = 4F;

    // Textures
    private static readonly FhTexture  _tex_se = new("/FFX_Data/GameData/PS3Data/map/titl/titl02/2d/tex/D3D11/0_0_512_448_0.dds.phyre", FhTextureType.GAME_PHYRE_2D);
    private static          FhTexture? _tex_fh;
    private static          FhTexture? _tex_fh_sub;

    // Transition state
    private static readonly FadeHelper  _transition = new(COLOR_TRANS, COLOR_TRANS, TIME_STAGE, _seq_advance);
    private static          BootUiStage _stage      = BootUiStage.ERROR;

    public FhBootUiModule() { }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        string path_x  = Path.Join(mod_context.Paths.ResourcesDir.FullName, "fh_x_boot_512.png");
        string path_x2 = Path.Join(mod_context.Paths.ResourcesDir.FullName, "fh_x2_boot_512.png");

        string path_s  = Path.Join(mod_context.Paths.ResourcesDir.FullName, "fh_x_text.png");
        string path_s2 = Path.Join(mod_context.Paths.ResourcesDir.FullName, "fh_x2_text.png");

        _tex_fh     = new(FhUtil.select(path_x, path_x2, path_x2), FhTextureType.DISK);
        _tex_fh_sub = new(FhUtil.select(path_s, path_s2, path_s2), FhTextureType.DISK);

        return FhCall.PhyreScene_beginRenderOpeningScreen.hook(this, h_open_begin)
            && FhCall.PhyreScene_isOpeningScreenPlaying  .hook(this, h_open_active);
    }

    /// <summary>
    ///     Begins the game's "opening" sequence.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private void h_open_begin(byte* ptr_this) {
        bool success = FhApi.Resources.load_texture(_tex_se)
                    && FhApi.Resources.load_texture(_tex_fh!)
                    && FhApi.Resources.load_texture(_tex_fh_sub!);

        if (!success) {
            _logger.Warning("Failed to load opening sequence textures. Aborting.");

            FhCall.PhyreScene_beginRenderOpeningScreen.chain_from(h_open_begin).fnptr!(ptr_this);
            return;
        }

        PApplication* ptr_pa = FhCall.Phyre_PFramework_PApplication_GetApplication.fnptr!();
        FhCall.Phyre_PRendering_PRendererBase_setClearColor.fnptr!((byte*) ptr_pa + 0x124, 0, 0, 0, 1);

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
            if (   !FhApi.Resources.unload_texture(_tex_se)
                || !FhApi.Resources.unload_texture(_tex_fh!)
                || !FhApi.Resources.unload_texture(_tex_fh_sub!)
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
        if (!_tex_se.try_use(out ImTextureRef tex_se, out FhTextureMetadata? tex_se_data))
            return;

        ImGuiViewportPtr ptr_viewport = ImGui.GetMainViewport();
        ImDrawListPtr    ptr_draw     = ImGui.GetBackgroundDrawList();

        Vector2 se_pos         = new(676f, 719f);
        Vector2 se_size        = new(697f,  97f);
        Vector2 se_scaled_size = new(654f,  68f);

        UV suv = new Rect { pos = ptr_viewport.WorkSize / 2f }
            .expand(se_scaled_size, Alignment2D.CENTER)
            .as_uv ();

        UV tuv = new Rect {
            pos  = se_pos,
            size = se_size,
        }.as_uv(tex_se_data.size);

        ptr_draw.AddImage(tex_se, suv.p0, suv.p1, tuv.p0, tuv.p1);
    }

    /// <summary>
    ///     Displays the Fahrenheit logo.
    /// </summary>
    public static void ui_logo_fh() {
        if (!_tex_fh!    .try_use(out ImTextureRef logo, out FhTextureMetadata? data_logo)
        ||  !_tex_fh_sub!.try_use(out ImTextureRef sub,  out FhTextureMetadata? data_sub))
            return;

        ImGuiViewportPtr ptr_viewport = ImGui.GetMainViewport();
        ImDrawListPtr    ptr_draw     = ImGui.GetBackgroundDrawList();

        Vector2 logo_size = new(ptr_viewport.WorkSize.Y * 0.6F);
        Vector2 logo_pos  = ptr_viewport.GetCenter();

        logo_pos.Y -= (0.1F * ptr_viewport.WorkSize.Y);

        // In X-2 only, a slight rightward shift is required for logo only.
        if (FhGlobal.game_id is not FhGameId.FFX) {
            logo_pos.X += (0.1F * logo_size.X);
        }

        UV tuv_logo = new(Vector2.Zero, Vector2.One);
        UV suv_logo = new Rect { pos = logo_pos }
            .expand(logo_size, Alignment2D.CENTER)
            .as_uv ();

        if (FhGlobal.game_id is not FhGameId.FFX) {
            logo_pos.X = ptr_viewport.GetCenter().X;
        }

        UV tuv_sub = new(Vector2.Zero, Vector2.One);
        UV suv_sub = new Rect { pos = logo_pos with { Y = logo_pos.Y + logo_size.Y / 2 } }
            .expand(data_sub.size, Alignment2D.CENTER)
            .as_uv ();

        uint col_logo = FhGlobal.game_id is FhGameId.FFX ? 0xD0FF_FFFF : 0xFFFF_FFFF;

        ptr_draw.AddImage(logo, suv_logo.p0, suv_logo.p1, tuv_logo.p0, tuv_logo.p1, col_logo);
        ptr_draw.AddImage(sub,  suv_sub .p0, suv_sub .p1, tuv_sub .p0, tuv_sub .p1);
    }

    /// <summary>
    ///     Render a full-screen fade as provided by <see cref="_transition"/>.
    /// </summary>
    private static void ui_fade(float delta_time) {
        if (_transition.is_done) return;

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();
        draw.AddRectFilled(Vector2.Zero, FhApi.Gui.display_size, _transition.get_color());

        _transition.tick(delta_time);
    }

    /// <summary>
    ///     Advances the opening sequence.
    /// </summary>
    private static void _seq_advance() {
        switch (++_stage) {
            case BootUiStage.SE_OUT: _transition.restart(COLOR_TRANS, COLOR_BLACK, TIME_FADE,  _seq_advance); return;
            case BootUiStage.FH_IN:  _transition.restart(COLOR_BLACK, COLOR_TRANS, TIME_FADE,  _seq_advance); return;
            case BootUiStage.FH:     _transition.restart(COLOR_TRANS, COLOR_TRANS, TIME_STAGE, _seq_advance); return;
            case BootUiStage.FH_OUT: _transition.restart(COLOR_TRANS, COLOR_BLACK, TIME_FADE,  _seq_advance); return;
            case BootUiStage.END:    return;
        }
    }

    public override void render_imgui() {
        if (_stage is BootUiStage.ERROR or BootUiStage.END)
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

        if      (_stage >= BootUiStage.FH_IN) ui_logo_fh();
        else if (_stage >= BootUiStage.SE)    ui_logo_se();

        ui_fade(dt);
    }

}
