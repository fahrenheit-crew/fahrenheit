// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit;

public sealed class FhAudio {

    private unsafe static FmodManager* _pal_get_audio_mgr() => *(FmodManager**)
        (FhEnvironment.BaseAddr + FhUtil.select(0x8E9010, 0x9D10B0, 0x9D10B0));

    /// <summary>Play a game sound with a given ID.</summary>
    /// <remarks>
    ///     The sound bank containing the desired sound must be loaded,
    ///     otherwise this functions will silently fail.
    /// </remarks>
    /// <param name="sound_id">The ID of the sound to play.</param>
    /// <param name="volume">
    ///     The volume to play the sound at, between <c>0</c> and <c>1</c>.
    ///     Defaults to <c>1</c>.
    /// </param>
    /// <param name="pan">
    ///     The panning from left to right to play the sound at, between <c>0</c> and <c>1</c>.
    ///     Defaults to <c>0.5</c>, playing from both the left and right equally.
    /// </param>
    public int play_sound(uint sound_id, float volume = 1.0f, float pan = 0.5f) {
        //TODO: Ensure the sound bank for the sound is loaded

        volume = float.Clamp(volume, 0.0f, 1.0f);
        pan    = float.Clamp(pan,    0.0f, 1.0f);

        uint int_volume = uint.CreateSaturating(volume * 127);
        uint int_pan    = uint.CreateSaturating(pan    * 127);

        return FhCall.SndSepPlay.fnptr!(sound_id, int_pan, int_volume);
    }
}

internal enum FmodCommandType {
    MUS_CROSS_PLAY        = 0x17,
    VOL_DIRECT            = 0x23,
    MUS_START             = 0x27,
    SFX_START             = 0x33,
    SFX_SET_VOL_TRANSLATE = 0x3C,
    SET_VOL_FROM_CFG_1    = 0x42,
    SET_VOL_FROM_CFG_2    = 0x42,
    SET_VOL_FROM_CFG_3    = 0x42,
    SET_VOL_FROM_CFG_4    = 0x42,
}

[ExtendedLayout(ExtendedLayoutKind.CStruct)] // 0x50
internal struct FmodManager {
    public uint     vftable;
    public uint     _0x04;
    public FfxFmod* ptr_ffx_fmod;
    public uint     ptr_thread; // "FmodManager" thread
    public HANDLE   h_mutex_0x10;
    public HANDLE   h_mutex_0x14;
    public HANDLE   h_event_0x18;
    public HANDLE   h_event_0x1C;
    public uint     _0x20;
    public uint     _0x24;
    public uint     _0x28;
    public uint     _0x2C;
    public uint     _0x30;
    public uint     _0x34;
    public uint     _0x38;
    public uint     _0x3C;
    public uint     _0x40;
    public uint     _0x44;
    public uint     _0x48;
    public uint     _0x4C;
}

[ExtendedLayout(ExtendedLayoutKind.CStruct)] // 0x28
internal struct FfxFmod {
    public uint       _0x00;
    public uint       ptr_event_system;
    public uint       ptr_system;
    public FmodMusic* ptr_music;
    public FmodVoice* ptr_voice;
    public FmodSfx*   ptr_sfx;
    public float      _0x18;
    public float      _0x1C;
    public float      _0x20;
    public float      _0x24;
}

[ExtendedLayout(ExtendedLayoutKind.CStruct)] // 0x90
internal struct FmodVoice {
    public uint _0x00;
    public uint _0x04;
    public uint _0x08;
    public uint _0x0C;
    public uint _0x10;
    public uint _0x14;
    public uint _0x18;
    public uint _0x1C;
    public uint _0x20;
    public uint _0x24;
    public uint _0x28;
    public uint _0x2C;
    public uint _0x30;
    public uint _0x34;
    public uint _0x38;
    public uint _0x3C;
    public uint _0x40;
    public uint _0x44;
    public uint _0x48;
    public uint _0x4C;
    public uint _0x50;
    public uint _0x54;
    public uint _0x58;
    public uint _0x5C;
    public uint _0x60;
    public uint _0x64;
    public uint _0x68;
    public uint _0x6C;
    public uint _0x70;
    public uint _0x74;
    public uint _0x78;
    public uint _0x7C;
    public uint _0x80;
    public uint _0x84;
    public uint _0x88;
    public uint _0x8C;
}

[ExtendedLayout(ExtendedLayoutKind.CStruct)] // 0x34
internal struct FmodMusic {
    public uint ptr_event_group_arr;
    public uint ptr_event_group_orig;
    public uint ptr_event_proj_arr;
    public uint ptr_event_proj_orig;
    public uint _0x10;
    public uint _0x14;
    public uint last_seq;
    public uint _0x1C;
    public uint start_signal;
    public uint _0x24;
    public uint _0x28;
    public uint music_ver;
    public uint _0x30;
}

[ExtendedLayout(ExtendedLayoutKind.CStruct)] // 0xD4
internal struct FmodSfx {
    public uint                _0x00;
    public uint                _0x04;
    public uint                _0x08;
    public uint                _0x0C;
    public uint                _0x10;
    public uint                _0x14;
    public uint                _0x18;
    public PFreeList<PMapPair> PFreeList_PMapPair_0x1C;
    public uint                _0x34;
    public uint                _0x38;
    public uint                _0x3C;
    public uint                _0x40;
    public uint                _0x44;
    public uint                _0x48;
    public PFreeList<PMapPair> PFreeList_PMapPair_0x4C;
    public uint                _0x64;
    public uint                _0x68;
    public uint                _0x6C;
    public uint                _0x70;
    public uint                _0x74;
    public uint                _0x78;
    public PFreeList<PMapPair> PFreeList_PMapPair_0x7C;
    public uint                _0x94;
    public uint                _0x98;
    public uint                _0x9C;
    public uint                _0xA0;
    public uint                _0xA4;
    public uint                _0xA8;
    public PFreeList<PMapPair> PFreeList_PMapPair_0xAC;
    public uint                _0xC4;
    public uint                _0xC8;
    public HANDLE              h_mutex;
    public float               _0xD0;
}
