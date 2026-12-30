// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

/* [fkelava 26/04/26 15:26]
 * Unlike `call.g.cs`, which contains source-generated delegates with no guarantee of accuracy,
 * this file contains manually annotated calls with proper Fahrenheit types that are vetted for functionality.
 *
 * This file contains calls which are analogous between both games. Unlike the per-game `call.cs` files,
 * functions included here are expected to also provide a 'select' helper for automatic .
 */

using Fahrenheit.Atel;

namespace Fahrenheit;

/// <summary>
///     An accessor for game function calls available in both titles.
/// </summary>
public static unsafe partial class FhCall {

    /// <summary>
    ///     This delegate is assigned to functions for which Fahrenheit
    ///     has no meaningful information. This function requires manual attention.
    /// </summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_UnknownFn();

    // INTERNAL/RESTRICTED - BEGIN

    /* [fkelava 28/05/26 13:40]
     * Some calls are `restricted` - only meant to be overridden by the runtime.
     * We neither permit nor support any other mod tampering with them.
     *
     * Since the runtime (and only the runtime) has IVT into the core,
     * we provide for this by marking such calls' delegates `internal`.
     *
     * Attempting to actively prohibit call handles being constructed
     * over `restricted` calls is pointless; the user always has a means to
     * circumvent it. We simply refuse to support any such scenario.
     */

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void d_Sg_MemSetStr(byte* ptr, byte* ptr_str, uint param_3);
    internal static FhCallHandle<d_Sg_MemSetStr> Sg_MemSetStr
        => new( new FhCallLocation(0x43C580, 0x2EB810) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal unsafe delegate uint d_Phyre_PRendering_PRenderInterfaceWin32_flip(uint ptr_this);
    internal static FhCallHandle<d_Phyre_PRendering_PRenderInterfaceWin32_flip> Phyre_PRendering_PRenderInterfaceWin32_flip
        => new( new FhCallLocation(0x193760, 0x4BEF40) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public unsafe delegate void d_LocalizationManager_Initialize(LocalizationManager* ptr_this);
    public static FhCallHandle<d_LocalizationManager_Initialize> LocalizationManager_Initialize
        => new( new FhCallLocation(0x2DB090, 0xA02C0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate uint d_PhyFMVPlayerManager_GetInstance(); // PhyFMVPlayerManager* in reality, but we don't care (yet)
    internal static FhCallHandle<d_PhyFMVPlayerManager_GetInstance> PhyFMVPlayerManager_GetInstance
        => new( new FhCallLocation(0x2D73A0, 0x34B30) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal unsafe delegate void d_PhyFMVPlayerManager_pauseMovie(uint ptr_this); // PhyFMVPlayerManager* in reality, but we don't care (yet)
    internal static FhCallHandle<d_PhyFMVPlayerManager_pauseMovie> PhyFMVPlayerManager_pauseMovie
        => new( new FhCallLocation(0x2DA4B0, 0x39490) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void d_iVoiceSetPaused(uint pause);
    internal static FhCallHandle<d_iVoiceSetPaused> iVoiceSetPaused
        => new(new FhCallLocation(0x27A750, 0x95E00) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void d_iSfxPause(uint pause);
    internal static FhCallHandle<d_iSfxPause> iSfxPause
        => new( new FhCallLocation(0x27A380, 0x95A60) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int d_MagicFile_Load();
    public static FhCallHandle<d_MagicFile_Load> MagicFile_Load =>
        new( new FhCallLocation(0x5DA430, 0x4572A0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int d_MagicFile_Unload();
    public static FhCallHandle<d_MagicFile_Unload> MagicFile_Unload =>
        new( new FhCallLocation(0x5DA960, 0x457980) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int d_onMagicDLLLoaded(HMODULE arg1);
    public static FhCallHandle<d_onMagicDLLLoaded> onMagicDLLLoaded =>
        new( new FhCallLocation(0x5DB110, 0x457DC0) );

    // Opening seq.

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public delegate void d_PhyreScene_beginRenderOpeningScreen(byte* ptr_this);
    public static FhCallHandle<d_PhyreScene_beginRenderOpeningScreen> PhyreScene_beginRenderOpeningScreen =>
        new( new FhCallLocation(0x2579D0, 0x0677C0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public delegate byte d_PhyreScene_isOpeningScreenPlaying(byte* ptr_this);
    public static FhCallHandle<d_PhyreScene_isOpeningScreenPlaying> PhyreScene_isOpeningScreenPlaying =>
        new( new FhCallLocation(0x260400, 0x0709F0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate uint d_CreateIggyUi(byte* ptr_fname, float arg2, float arg3, float arg4, float arg5);
    public static FhCallHandle<d_CreateIggyUi> CreateIggyUi =>
        new( new FhCallLocation(0x2E93F0, 0x110050) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public delegate uint d_Phyre_PRendering_PRendererBase_setClearColor(byte* ptr_this, float arg2, float arg3, float arg4, float arg5);
    public static FhCallHandle<d_Phyre_PRendering_PRendererBase_setClearColor> Phyre_PRendering_PRendererBase_setClearColor =>
        new( new FhCallLocation(0x1BADA0, 0x486B90) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate PApplication* d_Phyre_PFramework_PApplication_GetApplication();
    public static FhCallHandle<d_Phyre_PFramework_PApplication_GetApplication> Phyre_PFramework_PApplication_GetApplication =>
        new( new FhCallLocation(0x223B90, 0x6B34F0) );

    // Seymour

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int d_FUN_0048e750_0034c250(int param_1);
    public static FhCallHandle<d_FUN_0048e750_0034c250> FUN_0048e750_0034c250 =>
        new( new FhCallLocation(0x48E750, 0x34C250) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate ushort d_AtelGetSaveDic();
    public static FhCallHandle<d_AtelGetSaveDic> AtelGetSaveDic =>
        new( new FhCallLocation(0x46C410, 0x326B00) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_MsSetSavePartyMember(uint param_1, uint param_2, uint param_3);
    public static FhCallHandle<d_MsSetSavePartyMember> MsSetSavePartyMember =>
        new( new FhCallLocation(0x386950, 0x20EAF0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int d_FUN_0048e730_0034c230(int param_1);
    public static FhCallHandle<d_FUN_0048e730_0034c230> FUN_0048e730_0034c230 =>
        new( new FhCallLocation(0x48E730, 0x34C230) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate uint d_MsGetSaveItemNum(uint param_1);
    public static FhCallHandle<d_MsGetSaveItemNum> MsGetSaveItemNum =>
        new( new FhCallLocation(0x3904B0, 0x220BA0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte d_AtelPushMember();
    public static FhCallHandle<d_AtelPushMember> AtelPushMember =>
        new( new FhCallLocation(0x46E310, 0x328D40) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte d_AtelPopMember();
    public static FhCallHandle<d_AtelPopMember> AtelPopMember =>
        new( new FhCallLocation(0x46DDB0, 0x328780) );

    // RT - Soft-reset

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_AtelJumpGameOver();
    public static FhCallHandle<d_AtelJumpGameOver> AtelJumpGameOver
        => new( new FhCallLocation(0x46DA10, 0x328340) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate uint d_MsBattleCheck();
    public static FhCallHandle<d_MsBattleCheck> MsBattleCheck
        => new( new FhCallLocation(0x380C90, 0x207230) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_graphicDestroyFmv();
    public static FhCallHandle<d_graphicDestroyFmv> graphicDestroyFmv
        => new( new FhCallLocation(0x23DF30, 0x4D170) );

    // RT - File cross-loader

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate int d_FUN_00207c40_00490dc0(byte* ptr_path, byte* arg2, byte* arg3);
    public static FhCallHandle<d_FUN_00207c40_00490dc0> FUN_00207c40_00490dc0 =>
        new( new FhCallLocation(0x207C40, 0x490DC0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_FUN_00607d50_00890fa0(byte* ptr_path);
    public static FhCallHandle<d_FUN_00607d50_00890fa0> FUN_00207d50_00490fa0 =>
        new( new FhCallLocation(0x207D50, 0x490FA0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal unsafe delegate PCluster* d_ClusterManager_getPClusterByName(uint ptr_this, byte* ptr_name);
    internal static FhCallHandle<d_ClusterManager_getPClusterByName> ClusterManager_getPClusterByName =>
        new( new FhCallLocation(0x29B4B0, 0x09E360) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate BigFileStream* d_BigFileStream_get();
    internal static FhCallHandle<d_BigFileStream_get> BigFileStream_get =>
        new( new FhCallLocation(0x21BDB0, 0x5428A0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal unsafe delegate void d_BigFileStream_ctor(BigFileStream* ptr_this);
    internal static FhCallHandle<d_BigFileStream_ctor> BigFileStream_ctor =>
        new( new FhCallLocation(0x21BDD0, 0x5428C0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal unsafe delegate void d_BigFileStream_setStreamPrefix(BigFileStream* ptr_this, byte* ptr_stream_prefix);
    internal static FhCallHandle<d_BigFileStream_setStreamPrefix> BigFileStream_setStreamPrefix =>
        new( new FhCallLocation(0x21C3A0, 0x542E90) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal unsafe delegate int d_BigFileStream_registerBigFile(BigFileStream* ptr_this, byte* ptr_vbf_name);
    internal static FhCallHandle<d_BigFileStream_registerBigFile> BigFileStream_registerBigFile =>
        new( new FhCallLocation(0x21C150, 0x542C40) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate byte* d_Phyre_PSerialization_PStreamFile_GetStreamPrefix();
    internal static FhCallHandle<d_Phyre_PSerialization_PStreamFile_GetStreamPrefix> Phyre_PSerialization_PStreamFile_GetStreamPrefix =>
        new( new FhCallLocation(0x207D30, 0x490EB0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void d_Phyre_PSerialization_PStreamFile_SetStreamPrefix(byte* ptr_stream_prefix);
    internal static FhCallHandle<d_Phyre_PSerialization_PStreamFile_SetStreamPrefix> Phyre_PSerialization_PStreamFile_SetStreamPrefix =>
        new( new FhCallLocation(0x207D40, 0x490F90) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal unsafe delegate VFile* d_BigFileStream_openFile(BigFileStream* ptr_this, byte* ptr_file_name);
    internal static FhCallHandle<d_BigFileStream_openFile> BigFileStream_openFile =>
        new( new FhCallLocation(0x21BF10, 0x542A00) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate void d_fiosUnifyFilename(byte* src, byte* dest, int size);
    internal static FhCallHandle<d_fiosUnifyFilename> fiosUnifyFilename =>
        new( new FhCallLocation(0x279820, 0x94F10) );

    // RT - Allocator fix

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void* d__VirtualAlloc_Commit_RW(void* ptr, uint size);
    internal static FhCallHandle<d__VirtualAlloc_Commit_RW> _VirtualAlloc_Commit_RW =>
       new( new FhCallLocation(0x5438B0, 0x4781C0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate bool d__VirtualFree_Decommit(void* ptr, uint size);
    internal static FhCallHandle<d__VirtualFree_Decommit> _VirtualFree_Decommit =>
        new( new FhCallLocation(0x5438E0, 0x4781F0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void* d__VirtualAlloc_Reserve_NA(uint size);
    internal static FhCallHandle<d__VirtualAlloc_Reserve_NA> _VirtualAlloc_Reserve_NA =>
        new( new FhCallLocation(0x5439A0, 0x4782B0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void* d__VirtualAlloc_ReserveCommit_TopDown_RW(uint size);
    internal static FhCallHandle<d__VirtualAlloc_ReserveCommit_TopDown_RW> _VirtualAlloc_ReserveCommit_TopDown_RW =>
        new( new FhCallLocation(0x2EBBC0, 0x1133C0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d__malloc_pool_init();
    internal static FhCallHandle<d__malloc_pool_init> _malloc_pool_init =>
        new( new FhCallLocation(0x2FB9B0, 0x122040) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_FUN_005428a0_008771a0();
    internal static FhCallHandle<d_FUN_005428a0_008771a0> FUN_005428a0_008771a0 =>
        new( new FhCallLocation(0x5428A0, 0x4771A0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate __ALLOC_DATA* d_FUN_00542a40_00477340(__ALLOC_DATA* ptr_this, uint size, uint p2, uint p3);
    internal static FhCallHandle<d_FUN_00542a40_00477340> FUN_00542a40_00477340 =>
        new( new FhCallLocation(0x542A40, 0x477340) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate void* d_FUN_00542b60_00477460(__ALLOC_DATA* ptr_this, uint arg2);
    internal static FhCallHandle<d_FUN_00542b60_00477460> FUN_00542b60_00477460 =>
        new( new FhCallLocation(0x542B60, 0x477460) );

    // Frame limiter

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public unsafe delegate VFXDynamicGeometry* d_ClassVFXRenderDataTable_GetDynamicGeometryByInstance(ClassVFXRenderDataTable* ptr_this, uint param_1, uint param_2);
    public static FhCallHandle<d_ClassVFXRenderDataTable_GetDynamicGeometryByInstance> ClassVFXRenderDataTable_GetDynamicGeometryByInstance
        => new( new FhCallLocation(0x29F620, 0xB30F0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_TkSetFadeOut(uint frame_count);
    public static FhCallHandle<d_TkSetFadeOut> TkSetFadeOut
        => new( new FhCallLocation(0x48EB50, 0x34C720) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_PhyreScene_updateTextureVideoCallback(uint param_1);
    public static FhCallHandle<d_PhyreScene_updateTextureVideoCallback> PhyreScene_updateTextureVideoCallback
        => new( new FhCallLocation(0x272070, 0x85FE0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_MsEffectProcess(uint param_1);
    public static FhCallHandle<d_MsEffectProcess> MsEffectProcess
        => new( new FhCallLocation(0x387E00, 0x216660) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate uint* d_Sg_GetDBuffDC(uint* out_sg_count);
    public static FhCallHandle<d_Sg_GetDBuffDC> Sg_GetDBuffDC
        => new( new FhCallLocation(0x420530, 0x204AE0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_yiCallFieldParticle();
    public static FhCallHandle<d_yiCallFieldParticle> yiCallFieldParticle
        => new( new FhCallLocation(0x5083E0, 0x3B9160) );

    // Unofficial name
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_rcefTaskRetSeqCont_Inner(uint* ptr_task);
    public static FhCallHandle<d_rcefTaskRetSeqCont_Inner> rcefTaskRetSeqCont_Inner
        => new( new FhCallLocation(0x52EDE0, 0x3E9210) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_rcefTaskRetSeqCont(uint* ptr_task);
    public static FhCallHandle<d_rcefTaskRetSeqCont> rcefTaskRetSeqCont
        => new( new FhCallLocation(0x52EE00, 0x3E9230) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_enableGameControlTextureAnimation(uint enable);
    public static FhCallHandle<d_enableGameControlTextureAnimation> enableGameControlTextureAnimation
        => new( new FhCallLocation(0x436710, 0x2E55C0) );

    // Unofficial name
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_Sg_Fade_Common(ushort frame_count, uint mode_in, uint mode_w);
    public static FhCallHandle<d_Sg_Fade_Common> Sg_Fade_Common
        => new( new FhCallLocation(0x42CDC0, 0x2D48B0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void d_Sg_Flash(ushort frame_count, byte arg2, byte arg3, byte arg4);
    public static FhCallHandle<d_Sg_Flash> Sg_Flash
        => new( new FhCallLocation(0x42CCA0, 0x2D4740) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public delegate void d_PhyFMVPlayerManager_UpdateTexture(uint ptr_this);
    public static FhCallHandle<d_PhyFMVPlayerManager_UpdateTexture> PhyFMVPlayerManager_UpdateTexture
        => new( new FhCallLocation(0x2D7680, 0x35600) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public unsafe delegate ulong d_Phyre_PVideo_PVideoPlaybackWin32_getCurrentTime(uint* ptr_this);
    public static FhCallHandle<d_Phyre_PVideo_PVideoPlaybackWin32_getCurrentTime> Phyre_PVideo_PVideoPlaybackWin32_getCurrentTime
        => new( new FhCallLocation(0x627BD0, 0x50F590) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public unsafe delegate ulong d_Phyre_PVideo_PVideoPlaybackWin32_getEndTime(uint* ptr_this);
    public static FhCallHandle<d_Phyre_PVideo_PVideoPlaybackWin32_getEndTime> Phyre_PVideo_PVideoPlaybackWin32_getEndTime
        => new( new FhCallLocation(0x627C40, 0x50F600) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public unsafe delegate void d_PhyreScene_UpdateTextureVideo(uint* ptr_this);
    public static FhCallHandle<d_PhyreScene_UpdateTextureVideo> PhyreScene_UpdateTextureVideo
        => new( new FhCallLocation(0x254960, 0x64C70) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_graphicTextureVideoPlay(uint arg1);
    public static FhCallHandle<d_graphicTextureVideoPlay> graphicTextureVideoPlay
        => new( new FhCallLocation(0x244280, 0x55460) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_graphicTextureVideoUpdate();
    public static FhCallHandle<d_graphicTextureVideoUpdate> graphicTextureVideoUpdate
        => new( new FhCallLocation(0x2442C0, 0x55490) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_pppFpStopStatus(uint arg1);
    public static FhCallHandle<d_pppFpStopStatus> pppFpStopStatus
        => new( new FhCallLocation(0x32A750, 0x410EF0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate sbyte d_Sg_GetKeepFps();
    public static FhCallHandle<d_Sg_GetKeepFps> Sg_GetKeepFps
        => new( new FhCallLocation(0x4205A0, 0x204B50) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate sbyte d_Sg_SetKeepFps(sbyte arg1);
    public static FhCallHandle<d_Sg_SetKeepFps> Sg_SetKeepFps
        => new( new FhCallLocation(0x421AE0, 0x206570) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_Phyre_PFramework_PWindowWin32Base_SetFlipVSyncInterval(uint param_1);
    public static FhCallHandle<d_Phyre_PFramework_PWindowWin32Base_SetFlipVSyncInterval> Phyre_PFramework_PWindowWin32Base_SetFlipVSyncInterval
        => new( new FhCallLocation(0x225090, 0x6B49C0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public unsafe delegate uint d_Phyre_PFramework_PApplication_frame(PApplication* ptr_this);
    public static FhCallHandle<d_Phyre_PFramework_PApplication_frame> Phyre_PFramework_PApplication_frame
        => new( new FhCallLocation(0x227940, 0x6B7250) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate uint d_rnd();
    public static FhCallHandle<d_rnd> rnd
        => new( new FhCallLocation(0x3989A0, 0x21E340) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_FUN_00421e80_00206900(float delta);
    public static FhCallHandle<d_FUN_00421e80_00206900> FUN_00421e80_00206900
        => new( new FhCallLocation(0x421E80, 0x206900) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte d_graphicIsVideoPlaying();
    public static FhCallHandle<d_graphicIsVideoPlaying> graphicIsVideoPlaying
        => new( new FhCallLocation(0x241CF0, 0x52CD0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_MsCameraMoveFrame(uint camera_id, uint arg2, uint arg3, uint frame_count, uint arg5);
    public static FhCallHandle<d_MsCameraMoveFrame> MsCameraMoveFrame
        => new( new FhCallLocation(0x3BDE50, 0x251D00) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_MsCameraMoveAcc(uint camera_id, uint mode_non_ref, uint mode_polar, uint arg4, uint arg5, uint arg6, uint arg7);
    public static FhCallHandle<d_MsCameraMoveAcc> MsCameraMoveAcc
        => new( new FhCallLocation(0x3BD860, 0x251700) );

    // RT - Input tracking

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate void d_AtelExec_Internal_871d10();
    internal static FhCallHandle<d_AtelExec_Internal_871d10> AtelExec_Internal_871d10 =>
        new( new FhCallLocation(0x471D70, 0x32CE30) );

    // RT - Platform bind

    /* [fkelava 25/4/24 17:51]
     * https://github.com/terrafx/terrafx.interop.windows/blob/55590efae0f77f4c8db465a80d18b4f5b679696c/sources/Interop/Windows/DirectX/um/d3d11/DirectX.cs#L25
     */
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate HRESULT d_D3D11_D3D11CreateDeviceAndSwapChain(
        IDXGIAdapter*         pAdapter,
        D3D_DRIVER_TYPE       DriverType,
        HMODULE               Software,
        uint                  Flags,
        D3D_FEATURE_LEVEL*    pFeatureLevels,
        uint                  FeatureLevels,
        uint                  SDKVersion,
        DXGI_SWAP_CHAIN_DESC* pSwapChainDesc,
        IDXGISwapChain**      ppSwapChain,
        ID3D11Device**        ppDevice,
        D3D_FEATURE_LEVEL*    pFeatureLevel,
        ID3D11DeviceContext** ppImmediateContext);
    internal static FhCallHandle<d_D3D11_D3D11CreateDeviceAndSwapChain> D3D11_D3D11CreateDeviceAndSwapChain =>
        new( new FhCallLocation("D3D11.dll", "D3D11CreateDeviceAndSwapChain") );

    // RT - Game UI

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void d_TODrawMessageWindow();
    public static FhCallHandle<d_TODrawMessageWindow> TODrawMessageWindow
        => new( new FhCallLocation(0x4ABD30, 0x391C20) );

    // RT - ImGui

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate nint d_DXGI_IDXGISwapChain_ResizeBuffers(
        IDXGISwapChain* pSwapChain,
        uint            BufferCount,
        uint            Width,
        uint            Height,
        DXGI_FORMAT     NewFormat,
        uint            SwapChainFlags);
    internal static FhCallHandle<d_DXGI_IDXGISwapChain_ResizeBuffers> DXGI_IDXGISwapChain_ResizeBuffers
        (IDXGISwapChain* ptr_swapchain)
        => new( new FhCallLocation(ptr_swapchain->lpVtbl[13]) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_FUN_002240E0_006B3A10(DIDEVICEINSTANCE* ptr_di);
    internal static FhCallHandle<d_FUN_002240E0_006B3A10> FUN_002240E0_006B3A10
        => new( new FhCallLocation(0x2240E0, 0x6B3A10) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_Phyre_PFramework_PInputWin32_Initialize();
    internal static FhCallHandle<d_Phyre_PFramework_PInputWin32_Initialize> Phyre_PFramework_PInputWin32_Initialize
        => new( new FhCallLocation(0x224350, 0x6B3C80) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate uint d_FUN_002244F0_006B3E20(Guid* pGuidProductFromDirectInput);
    internal static FhCallHandle<d_FUN_002244F0_006B3E20> FUN_002244F0_006B3E20
        => new( new FhCallLocation(0x2244F0, 0x6B3E20) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate void d_Phyre_PFramework_PInputDevicePadKeyboard_read(uint ptr_this);
    internal static FhCallHandle<d_Phyre_PFramework_PInputDevicePadKeyboard_read> Phyre_PFramework_PInputDevicePadKeyboard_read
        => new( new FhCallLocation(0x22D5C0, 0x6BCEA0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate void d_Phyre_PFramework_PInputDevicePadMouse_read(uint ptr_this);
    internal static FhCallHandle<d_Phyre_PFramework_PInputDevicePadMouse_read> Phyre_PFramework_PInputDevicePadMouse_read
        => new( new FhCallLocation(0x22D6F0, 0x6BCFD0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate void d_Phyre_PFramework_PInputDevicePadXInput_read(uint ptr_this);
    internal static FhCallHandle<d_Phyre_PFramework_PInputDevicePadXInput_read> Phyre_PFramework_PInputDevicePadXInput_read
        => new( new FhCallLocation(0x22DBA0, 0x6BD480) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate void d_Phyre_PFramework_PInputDevicePadDirectInput_read(uint ptr_this);
    internal static FhCallHandle<d_Phyre_PFramework_PInputDevicePadDirectInput_read> Phyre_PFramework_PInputDevicePadDirectInput_read
        => new( new FhCallLocation(0x22D9D0, 0x6BD2B0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate void d_Virtuos_InputManager_updateInput(uint ptr_this);
    internal static FhCallHandle<d_Virtuos_InputManager_updateInput> Virtuos_InputManager_updateInput
        => new( new FhCallLocation(0x232A30, 0x3D710) );

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate int d_Phyre_PFramework_PInput_Update();
    internal static FhCallHandle<d_Phyre_PFramework_PInput_Update> Phyre_PFramework_PInput_Update
        => new( new FhCallLocation(0x225770, 0x6B50A0) );

    // RT - Game loop

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_Sg_MainLoop(float delta);
    internal static FhCallHandle<d_Sg_MainLoop> Sg_MainLoop
        => new( new FhCallLocation(0x420AE0, 0x205130) );

    // RT - EFL

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate PStreamFile* d_Phyre_PSerialization_PStreamFile_ctor(
        PStreamFile* ptr_this,
        byte*        ptr_path,
        bool         read_only,
        uint         p3,  // unused
        uint         p4,  // unused
        bool         p5); // unused
    internal static FhCallHandle<d_Phyre_PSerialization_PStreamFile_ctor> Phyre_PSerialization_PStreamFile_ctor
        => new( new FhCallLocation(0x207BC0, 0x490D40) );

    // RT - VBF loader

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate bool d_Phyre_PSerialization_PStreamFileWin32_openFile(
        PStreamFile* ptr_this,
        byte*        ptr_path,
        bool         read_only,
        uint         p3,  // unused
        uint         p4,  // unused
        bool         p5); // unused
    internal static FhCallHandle<d_Phyre_PSerialization_PStreamFileWin32_openFile> Phyre_PSerialization_PStreamFileWin32_openFile
        => new( new FhCallLocation(0x207F40, 0x4911A0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate uint d_Phyre_PSerialization_PStreamFile_getFileSize(PStreamFile* ptr_this);
    internal static FhCallHandle<d_Phyre_PSerialization_PStreamFile_getFileSize> Phyre_PSerialization_PStreamFile_getFileSize
        => new( new FhCallLocation(0x207DC0, 0x491010) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate uint d_Phyre_PSerialization_PStreamFile_read(PStreamFile* ptr_this, void* buffer, uint size);
    internal static FhCallHandle<d_Phyre_PSerialization_PStreamFile_read> Phyre_PSerialization_PStreamFile_read
        => new( new FhCallLocation(0x208090, 0x4912F0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate uint d_Phyre_PSerialization_PStreamFile_closeFile(PStreamFile* ptr_this);
    internal static FhCallHandle<d_Phyre_PSerialization_PStreamFile_closeFile> Phyre_PSerialization_PStreamFile_closeFile
        => new( new FhCallLocation(0x207D80, 0x490FD0) );

    // RT - Phyre loader

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate PCluster* d_ClusterManager_loadPCluster(uint ptr_this, byte* ptr_file_name);
    internal static FhCallHandle<d_ClusterManager_loadPCluster> ClusterManager_loadPCluster
        => new( new FhCallLocation(0x29B940, 0x9E900) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int d_PApplication_FixupClusters(PCluster** ptr_clusters, int nb_clusters);
    internal static FhCallHandle<d_PApplication_FixupClusters> PApplication_FixupClusters
        => new( new FhCallLocation(0x223580, 0x6B2EE0) );

    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    internal delegate void d_ClusterManager_releasePCluster(uint ptr_this, PCluster* ptr_cluster);
    internal static FhCallHandle<d_ClusterManager_releasePCluster> ClusterManager_releasePCluster
        => new( new FhCallLocation(0x29BDB0, 0x9ED80) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate PNamespace* d_Phyre_PNamespace_GetGlobalNamespace();
    internal static FhCallHandle<d_Phyre_PNamespace_GetGlobalNamespace> Phyre_PNamespace_GetGlobalNamespace
        => new( new FhCallLocation(0x3E2F0, 0x53D0A0) );

    // RT - CD

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate nint d_CDfileSize_PC(int arg1);
    internal static FhCallHandle<d_CDfileSize_PC> CDfileSize_PC
        => new( new FhCallLocation(0x6428A0, 0x74E840) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate nint d_check_ex_file_size(int arg1, int arg2);
    internal static FhCallHandle<d_check_ex_file_size> check_ex_file_size
        => new( new FhCallLocation(0x36D660, 0x1397D0) );

    // Save PAL
    // RT - Save impl

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_SaveDataManager_debugSave_Internal_6f0650(int size, byte* ptr);
    internal static FhCallHandle<d_SaveDataManager_debugSave_Internal_6f0650> SaveDataManager_debugSave_Internal_6f0650
        => new( new FhCallLocation(0x2F0510, 0x11D5C0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_SaveDataToSave();
    internal static FhCallHandle<d_SaveDataToSave> SaveDataToSave
        => new( new FhCallLocation(0x2487A0, 0x88540) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_SaveDataToLoad();
    internal static FhCallHandle<d_SaveDataToLoad> SaveDataToLoad
        => new( new FhCallLocation(0x248760, 0x88510) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_TkRefreshHdd();
    internal static FhCallHandle<d_TkRefreshHdd> TkRefreshHdd
        => new( new FhCallLocation(0x4724A0, 0x32D950) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int d_fix_mappic(ushort arg1);
    internal static FhCallHandle<d_fix_mappic> fix_mappic
        => new( new FhCallLocation(0x2EF6F0, 0x11CA70) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int d_isNeedShowJapanLogo();
    internal static FhCallHandle<d_isNeedShowJapanLogo> isNeedShowJapanLogo
        => new( new FhCallLocation(0x387390, 0x20F4D0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate byte* d_AtelGetSaveDicName(ushort arg1, uint arg2);
    public static FhCallHandle<d_AtelGetSaveDicName> AtelGetSaveDicName
        => new( new FhCallLocation(0x46C430, 0x326B20) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_SaveDataGetLoc(int arg1, byte* arg2);
    internal static FhCallHandle<d_SaveDataGetLoc> SaveDataGetLoc
        => new( new FhCallLocation(0x2412D0, 0x87D20) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate nint d_SaveDataWriteCrc(byte* arg1);
    internal static FhCallHandle<d_SaveDataWriteCrc> SaveDataWriteCrc
        => new( new FhCallLocation(0x248F20, 0x88A30) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int d_SaveDataCheckCrc();
    internal static FhCallHandle<d_SaveDataCheckCrc> SaveDataCheckCrc
        => new( new FhCallLocation(0x247D70, 0x87B80) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d__SetUpDefaultSaveFolder();
    internal static FhCallHandle<d__SetUpDefaultSaveFolder> _SetUpDefaultSaveFolder
        => new( new FhCallLocation(0x2F0330, 0x11D3C0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate bool d_isNeedRenamePlayer(byte arg1);
    internal static FhCallHandle<d_isNeedRenamePlayer> isNeedRenamePlayer
        => new( new FhCallLocation(0x387370, 0x20F4B0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void d_SaveDataSaveLoadSucceed(SaveSystemState arg1);
    internal static FhCallHandle<d_SaveDataSaveLoadSucceed> SaveDataSaveLoadSucceed
        => new( new FhCallLocation(0x248540, 0x88300) );

    // INTERNAL/RESTRICTED - END

    // PUBLIC/UNRESTRICTED - BEGIN

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_MsCheckRange(int value, int min, int max);
    public static FhCallHandle<d_MsCheckRange> MsCheckRange
        => new( new FhCallLocation(0x39A0C0, 0x224CA0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_brnd(int rng_idx);
    public static FhCallHandle<d_brnd> brnd
        => new( new FhCallLocation(0x3988F0, 0x21E270) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_CT_Init(AtelBasicWorker* work, int* storage, AtelStack* stack);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_CT_Exec(AtelBasicWorker* work, int* storage);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_CT_RetI(AtelBasicWorker* work, int* storage, AtelStack* stack);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate float d_CT_RetF(AtelBasicWorker* work, int* storage, AtelStack* stack);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_SndSepPlay(uint sound_id, uint pan, uint volume);
    public static FhCallHandle<d_SndSepPlay> SndSepPlay
        => new( new FhCallLocation(0x486E50, 0x3446D0) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_SndSepPlaySimple(uint sound_id);
    public static FhCallHandle<d_SndSepPlaySimple> SndSepPlaySimple
        => new( new FhCallLocation(0x486E80, 0x344710) );

    // `printf` and similar calls for use by the debug mod

    /* [fkelava 17/7/25 02:33]
     * For vararg functions the delegate signature should have an argument count >=
     * the argument count of the invocation with the most varargs in the executable.
     *
     * For now we assume sixteen. If you crash with a buffer/stack overrun, increase it.
     */

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d__Printf(byte* fmt,
        nint va0,  nint va1,  nint va2,  nint va3,
        nint va4,  nint va5,  nint va6,  nint va7,
        nint va8,  nint va9,  nint va10, nint va11,
        nint va12, nint va13, nint va14, nint va15);

    public static FhCallHandle<d__Printf> dbgPrintf =>
        new( new FhCallLocation(0x22F500, 0x9AE50) );
    public static FhCallHandle<d__Printf> scePrintf =>
        new( new FhCallLocation(0x22FBF0, 0x9B530) );
    public static FhCallHandle<d__Printf> AtelPs2DebugString =>
        new( new FhCallLocation(0x473C70, 0x30E960) );
    public static FhCallHandle<d__Printf> AtelPs2DebugString2 =>
        new( new FhCallLocation(0x473C80, 0x30E970) );
    public static FhCallHandle<d__Printf> rcPrint =>
        new( new FhCallLocation(0x527550, 0x3D9610) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_Phyre_PhyrePrintf(int sev, byte* fmt,
        nint va0,  nint va1,  nint va2,  nint va3,
        nint va4,  nint va5,  nint va6,  nint va7,
        nint va8,  nint va9,  nint va10, nint va11,
        nint va12, nint va13, nint va14, nint va15);

    public static FhCallHandle<d_Phyre_PhyrePrintf> Phyre_PhyrePrintf =>
        new ( new FhCallLocation(0x352F0, 0x48CB70) );

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void d_FUN_000354f0_0048cd70(int sev, byte* buf);
    public static FhCallHandle<d_FUN_000354f0_0048cd70> FUN_000354f0_0048cd70 =>
        new( new FhCallLocation(0x354F0, 0x48CD70) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_FUN_0046a130_00324820();
    public static FhCallHandle<d_FUN_0046a130_00324820> FUN_0046a130_00324820 =>
        new( new FhCallLocation(0x46A130, 0x324820) );

    // PUBLIC/UNRESTRICTED - END

}
