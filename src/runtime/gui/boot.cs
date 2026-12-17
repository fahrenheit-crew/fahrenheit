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
        SE_IN  = 1,
        SE     = 2,
        SE_OUT = 3,
        FH_IN  = 4,
        FH     = 5,
        FH_OUT = 6,
        END    = 7,
    }

    private const uint COLOR_BLACK = 0xFF000000;
    private const uint COLOR_TRANS = 0x00000000;

    private const float T_FADE  = 0.5F;
    private const float T_STAGE = 4F;

    // Textures
    private static readonly FhTexture  _tex_se = new("/FFX_Data/GameData/PS3Data/map/titl/titl02/2d/tex/D3D11/0_0_512_448_0.dds.phyre", FhTextureType.GAME_PHYRE_2D);
    private static          FhTexture? _tex_fh;
    private static          FhTexture? _tex_fh_sub;

    // Transition state
    private static readonly FadeHelper  _fade  = new(COLOR_BLACK, COLOR_TRANS, T_FADE, _ui_advance);
    private static          BootUiStage _stage = BootUiStage.ERROR;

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
        if (   !FhApi.Resources.load_texture(_tex_se)
            || !FhApi.Resources.load_texture(_tex_fh!)
            || !FhApi.Resources.load_texture(_tex_fh_sub!)
        ) {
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
        _ui_advance();
    }

    /// <summary>
    ///     Determines whether the opening sequence is still ongoing.
    /// </summary>
    [UnmanagedCallConv(CallConvs = [ typeof(CallConvThiscall) ] )]
    private byte h_open_active(byte* ptr_this) {
        if (_stage == BootUiStage.ERROR)
            return FhCall.PhyreScene_isOpeningScreenPlaying.chain_from(h_open_active).fnptr!(ptr_this);

        if (_stage != BootUiStage.END)
            return 1;

        if (   !FhApi.Resources.unload_texture(_tex_se)
            || !FhApi.Resources.unload_texture(_tex_fh!)
            || !FhApi.Resources.unload_texture(_tex_fh_sub!)
        ) {
            _logger.Warning("Failed to unload opening sequence textures.");
        }

        return 0;
    }

    /// <summary>
    ///     Displays the Square Enix logo.
    /// </summary>
    private static void _ui_logo_se() {
        if (!_tex_se.try_use(out ImTextureRef se, out FhTextureMetadata? se_data))
            return;

        ImDrawListPtr ptr_draw = ImGui.GetBackgroundDrawList();

        UV suv = new Rect {
            pos  = Vector2.Zero,
            size = new(1920F, 1080F)
        }.scale_to_aspect().as_uv();

        UV tuv = new Rect {
            pos  = Vector2.Zero,
            size = new(2048F, 1536F)
        }.as_uv(se_data.size);

        ptr_draw.AddImage(se, suv.p0, suv.p1, tuv.p0, tuv.p1);
    }

    /// <summary>
    ///     Displays the Fahrenheit logo.
    /// </summary>
    private static void _ui_logo_fh() {
        if (!_tex_fh    !.try_use(out ImTextureRef logo, out FhTextureMetadata? data_fh)
        ||  !_tex_fh_sub!.try_use(out ImTextureRef sub,  out FhTextureMetadata? data_sub))
            return;

        ImGuiViewportPtr ptr_viewport = ImGui.GetMainViewport();
        ImDrawListPtr    ptr_draw     = ImGui.GetBackgroundDrawList();

        Vector2 pos_fh   = ptr_viewport.GetCenter();
        Vector2 size_fh  = data_fh .size * 1.25F * FhApi.Gui.aspect_helper.size;
        Vector2 size_sub = data_sub.size         * FhApi.Gui.aspect_helper.size;

        pos_fh.Y -= FhGlobal.game_id is FhGameId.FFX
            ? 0.05F * ptr_viewport.WorkSize.Y
            : 0.08F * ptr_viewport.WorkSize.Y;

        UV tuv    = new(Vector2.Zero, Vector2.One);
        UV suv_fh = new Rect {
            pos = pos_fh
        }.expand(size_fh, Alignment2D.CENTER).as_uv();

        float offset_sub = FhGlobal.game_id is FhGameId.FFX
            ? 0.03F * ptr_viewport.WorkSize.Y
            : 0.01F * ptr_viewport.WorkSize.Y;

        UV suv_sub = new Rect {
            pos = pos_fh with {
                Y = (pos_fh.Y + size_fh.Y / 2) - offset_sub
            }
        }.expand(size_sub, Alignment2D.CENTER).as_uv();

        /* [fkelava 15/12/26 13:57]
         * The airship in the X-2 project logo is slightly decentered; we correct that.
         */

        if (FhGlobal.game_id is not FhGameId.FFX) {
            Vector2 offset = new() { X = 0.1f * size_fh.X };
            suv_fh         = suv_fh.move(offset);
        }

        uint col_logo = FhGlobal.game_id is FhGameId.FFX
            ? 0xD0FFFFFF
            : 0xFFFFFFFF;

        ptr_draw.AddImage(logo, suv_fh .p0, suv_fh .p1, tuv.p0, tuv.p1, col_logo);
        ptr_draw.AddImage(sub,  suv_sub.p0, suv_sub.p1, tuv.p0, tuv.p1);
    }

    /// <summary>
    ///     Render a full-screen fade as provided by <see cref="_fade"/>.
    /// </summary>
    private static void _ui_fade(float delta_time) {
        if (_fade.is_done) return;

        ImDrawListPtr draw = ImGui.GetBackgroundDrawList();
        draw.AddRectFilled(Vector2.Zero, FhApi.Gui.display_size, _fade.get_color());

        _fade.tick(delta_time);
    }

    /// <summary>
    ///     Advances the opening sequence.
    /// </summary>
    private static void _ui_advance() {
        switch (++_stage) {
            case BootUiStage.SE_IN:  _fade.restart(COLOR_BLACK, COLOR_TRANS, T_FADE,  _ui_advance); return;
            case BootUiStage.SE:     _fade.restart(COLOR_TRANS, COLOR_TRANS, T_STAGE, _ui_advance); return;
            case BootUiStage.SE_OUT: _fade.restart(COLOR_TRANS, COLOR_BLACK, T_FADE,  _ui_advance); return;
            case BootUiStage.FH_IN:  _fade.restart(COLOR_BLACK, COLOR_TRANS, T_FADE,  _ui_advance); return;
            case BootUiStage.FH:     _fade.restart(COLOR_TRANS, COLOR_TRANS, T_STAGE, _ui_advance); return;
            case BootUiStage.FH_OUT: _fade.restart(COLOR_TRANS, COLOR_BLACK, T_FADE,  _ui_advance); return;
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

        // TODO: This is a hack and a half.
        FhApi.Gui.calc_aspect_helper();

        if      (_stage >= BootUiStage.FH_IN) _ui_logo_fh();
        else if (_stage >= BootUiStage.SE_IN) _ui_logo_se();

        _ui_fade(dt);
    }

}
