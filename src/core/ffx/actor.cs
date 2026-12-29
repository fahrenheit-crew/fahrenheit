// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.FFX;

[Flags]
public enum ActorFlags : uint {
    KEEP_FPS = 1 << 20,
}

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 0x880)]
public unsafe struct Actor {
    [FieldOffset(0x0)]   public ushort     chr_id;
    [FieldOffset(0x2)]   public ushort     chr_enabled;
    [FieldOffset(0x4)]   public byte*      chr_name;
    [FieldOffset(0xC)]   public Vector4    chr_pos_vec;
    [FieldOffset(0x1C)]  public Vector4    chr_pos_vec_bkup;
    [FieldOffset(0x5C)]  public Vector4    chr_scale_vec;
    [FieldOffset(0x6C)]  public Vector4    chr_offset_vec;
    [FieldOffset(0x154)] public float      chr_speed;
    [FieldOffset(0x158)] public float      chr_rotation_rad;
    [FieldOffset(0x168)] public float      chr_direction;
    [FieldOffset(0x170)] public float      chr_run_anim_spd_threshold;
    [FieldOffset(0x182)] public byte       chr_grav_mode;
    [FieldOffset(0x185)] public byte       chr_field_mode;
    [FieldOffset(0x186)] public byte       chr_motion_type;
    [FieldOffset(0x194)] public ActorFlags chr_flags;
    [FieldOffset(0x330)] public LVec3f     chr_shade_r_vec;
    [FieldOffset(0x33C)] public LVec3f     chr_shade_g_vec;
    [FieldOffset(0x348)] public LVec3f     chr_shade_b_vec;
    [FieldOffset(0x354)] public LVec3f     chr_transparency_vec;
    [FieldOffset(0x414)] public float      chr_neck_mot_target_pct;
    [FieldOffset(0x418)] public float      chr_neck_mot_actual_pct;
    [FieldOffset(0x41C)] public float      chr_neck_facing_target_pct;
    [FieldOffset(0x420)] public float      chr_neck_speed;
    [FieldOffset(0x424)] public float      chr_neck_rot_limit_l; // in deg
    [FieldOffset(0x428)] public float      chr_neck_rot_limit_h; // in deg
    [FieldOffset(0x42C)] public Matrix4x4  chr_neck_matrix_0; // battle only during targeting
    [FieldOffset(0x46C)] public Matrix4x4  chr_neck_matrix_1; // battle only during targeting
    [FieldOffset(0x1D0)] public Matrix4x4  __0x1D0;
    [FieldOffset(0x210)] public Matrix4x4  __0x210;
    [FieldOffset(0x250)] public Matrix4x4  __0x250;
    // ? character sub-positions (limbs et al.)
    [FieldOffset(0x524)] public Vector4 optpos_origin;
    [FieldOffset(0x534)] public Vector4 optpos_top;
    [FieldOffset(0x544)] public Vector4 optpos_eye;
    [FieldOffset(0x554)] public Vector4 optpos_chest;
    [FieldOffset(0x564)] public Vector4 optpos_hand_l;
    [FieldOffset(0x574)] public Vector4 optpos_hand_r;
    [FieldOffset(0x584)] public Vector4 optpos_waist;
    [FieldOffset(0x594)] public Vector4 optpos_foot_l;
    [FieldOffset(0x5A4)] public Vector4 optpos_foot_r;
    [FieldOffset(0x5B4)] public Vector4 optpos_ctrl_neck;
    [FieldOffset(0x5C4)] public Vector4 optpos_ctrl_waist;
    [FieldOffset(0x5D4)] public Vector4 optpos_ctrl_eye_r;
    [FieldOffset(0x5E4)] public Vector4 optpos_ctrl_eye_l;
    [FieldOffset(0x5F4)] public Vector4 optpos_ctrl_mouth;
    [FieldOffset(0x604)] public Vector4 optpos_weapon;
    [FieldOffset(0x614)] public Vector4 optpos_armor;
    [FieldOffset(0x624)] public Vector4 optpos_hit_phys;
    [FieldOffset(0x634)] public Vector4 optpos_hit_magic;
    [FieldOffset(0x644)] public Vector4 optpos_0x12; // 末端
    [FieldOffset(0x654)] public Vector4 optpos_shoulder_r;
    [FieldOffset(0x664)] public Vector4 optpos_shoulder_l;
    [FieldOffset(0x674)] public Vector4 optpos_ctrl_eye_r_blink;
    [FieldOffset(0x684)] public Vector4 optpos_ctrl_eye_l_blink;
    [FieldOffset(0x694)] public Vector4 optpos_bottom;


    [FieldOffset(0x824)] public uint chr_var1; // TODO: Figure out a better name. Comes from CSR.
}
