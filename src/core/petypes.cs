// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

/* [fkelava 23/03/26 00:41]
 * The game's remasters all utilize the cross-platform Phyre game engine.
 * All modern assets have been pre-processed into platform-specific ``*.phyre`` files.
 *
 * We would like to use game assets in mods and ImGui, but it is strictly prohibited to distribute
 * them with mods. To avoid the need for this, these types enable us to load them at runtime through the game.
 *
 * Phyre types are self-describing. That is to say, Phyre classes have 'class descriptors', which
 * provide their names and layouts. Their constructors, destructors, and vftables remain in the
 * executable's RTTI metadata, and that information was used to construct these types.
 *
 * Once the basic set of types was reversed sufficiently, the 'global' Phyre namespace was queried for all of its class
 * descriptors, and the information they yielded was used to reconstruct the rest of the type graph. See `petypes.g.cs`.
 *
 * Sources within the executable are annotated for every attribute, and all are relative to FFX.exe.
 */

namespace Fahrenheit;

/* [fkelava 19/03/26 03:01]
 * .ctor                  -> +3A170
 * RTTI inheritance graph -> +793EE8
 */

/// <summary>Describes a unique member of a Phyre class.</summary>
/// <remarks>
///     A <see cref="PClassMember"/> can be a field, function or method. Thus, it has no <see cref="PType"/>.
///     For fields, derived types <see cref="PClassData"/> and/or <see cref="PClassDataMember"/> carry type information.
/// </remarks>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PClassMember {
    public PSimpleDoubleListElement<PClassMember> base_PSimpleDoubleListElement;
    public PClassDescriptor*                      m_classDescriptor; // name: +70EA88 -> +3A362
    public nint                                   ptr_name;          // null-terminated ANSI/UTF-8 string
    public uint                                   m_flags;           // name: +70EA80 -> +3A316

    public override unsafe string ToString() {
        return $"{(*m_classDescriptor).base_PType}::{Marshal.PtrToStringAnsi(ptr_name)}";
    }
}

/* [fkelava 17/03/26 04:13]
 * ctors of this class are all inlined; name inferred from RTTI inheritance graph of PClassDataMember
 *
 * RTTI inheritance graph -> +793E88
 */

/// <summary>
///     Describes a unique member of a Phyre class which has a concrete <see cref="PType"/>.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PClassData {
    public PClassMember base_PClassMember;
    public PType*       m_type; // name: +70F994 -> +465A6

    public override unsafe string ToString() {
        return $"{*m_type} {base_PClassMember}";
    }
}

/* [fkelava 19/03/26 03:01]
 * .ctor                  -> +175410
 * RTTI inheritance graph -> +793E3C
 */

/// <summary>
///     Describes a unique field of a Phyre class which has a concrete <see cref="PType"/>, offset,
///     and may have <see cref="PAnnotation"/>s associated with it.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PClassDataMember {
    public nint         vftable;
    public PClassData   base_PClassData;   // 0x4
    public PAnnotatable base_PAnnotatable; // 0x1C
    public nint         m_offset;          // name: +70F99C -> +465F2
    public nint         __0x28;

    public override string ToString() {
        return $"{base_PClassData} at offset 0x{m_offset:X}";
    }
}

/* [fkelava 17/03/26 04:13]
 * ctors of this class are all inlined; name inferred from RTTI metadata of instantiations:
 *
 * +824D90 - Phyre::PNamedSemanticDescriptorForType<PAnnotationSemantic>
 * +1758A0 - Phyre::PTypeDispenser::GetType<Phyre::PAnnotationSemantic>
 *
 * size inferred from +5758D3 - PNamedSemanticDescriptor::.ctor()
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PAnnotationSemantic {
    public nint __0x00;
    public nint __0x04;
}

/* [fkelava 19/03/26 03:01]
 * .ctor                  -> +1759B0
 * RTTI inheritance graph -> +79459C
 */

/// <summary>
///     Annotations are arbitrary tags attached to Phyre types.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PAnnotation {
    public nint                                  vftable;
    public PSimpleDoubleListElement<PAnnotation> base_PSimpleDoubleListElement;
    public PAnnotationSemantic*                  __0x0C;
    public PType*                                __0x10_type;
    public nint                                  __0x14;
}

/* [fkelava 17/03/26 04:13]
 * ctors of this class are all inlined; name inferred from RTTI inheritance graph of PClassDescriptor
 *
 * RTTI inheritance graph -> +7928DC
 */

/// <summary>
///     Indicates that a Phyre type can have <see cref="PAnnotation"/>s, arbitrary tags, associated with it.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PAnnotatable {
    public PSimpleDoubleListElement<PAnnotation> __0x00;
}

/* [fkelava 25/03/26 14:49]
 * ctors of this class are all inlined; name inferred from RTTI inheritance graph of PType
 *
 * RTTI inheritance graph -> +792758
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PHashEntryConstKey {
    public nint __0x00;
    public nint __0x04;
}

/* [fkelava 25/03/26 14:49]
 * ctors of this class are all inlined; name inferred from RTTI inheritance graph of PType
 *
 * RTTI inheritance graph -> +7926C4
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PHashEntryConst {
    public PRedBlackTreeNode<PUnknown> base_PRedBlackTreeNode;
    public PHashEntryConstKey          base_PHashEntryConstKey;
}

/* [fkelava 25/03/26 14:49]
 * ctors of this class are all inlined; name inferred from RTTI inheritance graph of PType
 *
 * RTTI inheritance graph -> +792720
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PRedBlackTreeNode<T> where T : unmanaged {

    /* [fkelava 25/03/26 16:36]
     * https://www.eecs.umich.edu/courses/eecs380/ALG/red_black.html
     * These must be a 'left', 'right', and 'parent' pointer,
     * but which is which is unknown.
     */

    public PRedBlackTreeNode<T>* __0x00;
    public PRedBlackTreeNode<T>* __0x04;
    public PRedBlackTreeNode<T>* __0x08;
}

/* [fkelava 13/03/26 21:49]
 * See Phyre::TypeDispenser::GetType<Phyre::PType>
 * (+375D0)
 *
 * RTTI inheritance graph -> +79265C
 */

/// <summary>Describes a unique type in the Phyre type system- its name, size, alignment, and more.</summary>
/// <remarks>
///     Classes have a derived <see cref="PClassDescriptor"/> instead, providing information about their members, layout, and inheritance chain.
/// </remarks>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PType {
    public nint            vftable;
    public PHashEntryConst base_PHashEntryConst;
    public nint            type_name; // null-terminated ANSI/UTF-8 string
    public nint            type_size;
    public nint            type_alignment;
    public nint            fnptr_fixup_get;
    public nint            fnptr_fixup_resolve;

    public override string ToString() {
        return $"{Marshal.PtrToStringAnsi(type_name)} (sz 0x{type_size:X}, align 0x{type_alignment:X})";
    }
}

/* [fkelava 25/03/26 22:29]
 * .ctor -> +1763A0
 *
 * We can't model this as PInstanceList<T> containing PFreeList<T> and T*,
 * because at the time we get instance lists from a cluster we have no idea what the
 * type parameter is. Instead, use FhPInstanceListIterator<T>.
 */

/// <summary>
///     Stores instances of derived asset types contained in a <see cref="PCluster"/>.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PInstanceList {
    public PSimpleDoubleListElement<PInstanceList> base_PSimpleDoubleListElement;
    public PFreeList<PUnknown>                     __0x08_free_list;
    public PSimpleDoubleListElement<PUnknown>      __0x20;
    public PCluster*                               ptr_cluster;          // 0x28
    public PClassDescriptor*                       ptr_class_descriptor; // 0x2C
    public nint                                    __0x30;
    public nint                                    __0x34;
    public nint                                    __0x38;
    public nint                                    __0x3C;
    public nint                                    __0x40;
    public nint                                    __0x44;
    public nint                                    __0x48;

    public override unsafe string ToString() {
        return $"{nameof(PInstanceList)}<{(*ptr_class_descriptor).base_PType}>";
    }
}

/* [fkelava 17/03/26 04:13]
 * .ctor                  -> +3B0A0, +3B190
 * RTTI inheritance graph -> +792834
 */

/// <summary>Describes a Phyre class- its layout, members, and inheritance chain.</summary>
/// <remarks>
///     Basic type information such as name, size and alignment is provided by the base class <see cref="PType"/>.
/// </remarks>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PClassDescriptor {

    /* [fkelava 25/03/26 17:25]
     * Plenty of things remain unclear.
     *
     * - What are the 'default', 'validation' and 'write mask' buffers?
     * - 'Offset to base' is ambiguous; which base? Most classes have multiple inheritance.
     * - How and when does 'offset to base' vary from 'offset to base in allocated block'?
     * - Why are there two function and two field doubly-linked lists?
     */

    public PType                                      base_PType;
    public PSimpleDoubleListElement<PClassDescriptor> base_PSimpleDoubleListElement;
    public PAnnotatable                               base_PAnnotatable;
    public PNamespace*                                ptr_namespace;
    public PClassDescriptor*                          m_parent;                      // 0x40 - name: +70FB5C -> +47F02
    public PSimpleDoubleListElement<PClassDataMember> __0x44;                        // seems to be used for field members?
    public PSimpleDoubleListElement<PClassMember>     __0x4C;                        // seems to be used for function members?
    public PSimpleDoubleListElement<PClassMember>     __0x54;                        // seems to be used for function members?
    public PSimpleDoubleListElement<PClassDataMember> __0x5C;                        // seems to be used for field members?
    public nint                                       ptr_buffer_default;            // 0x64 - name: +3D600 (Phyre::PClassDescriptor::setDefaultBuffer)
    public nint                                       ptr_buffer_validation;         // 0x68 - name: +3D6A0 (Phyre::PClassDescriptor::setValidationBuffer)
    public nint                                       ptr_buffer_write_mask;         // 0x6C - name: +3D6B0 (Phyre::PClassDescriptor::setWriteMaskBuffer)
    public nint                                       __0x70;
    public nint                                       __0x74;
    public nint                                       __0x78;
    public nint                                       __0x7C;
    public nint                                       __0x80;
    public nint                                       m_offsetToParent;               // 0x84 - name: +70FB68 -> +47F50
    public nint                                       m_offsetToBase;                 // 0x88 - name: +70FB7C -> +47F9F
    public nint                                       m_offsetToBaseInAllocatedBlock; // 0x8C - name: +70FB8C -> +47FEE
    public nint                                       __0x90_flags;                   // 0x90

    public override string ToString() {
        return $"{nameof(PClassDescriptor)}<{base_PType}>";
    }
}

/* [fkelava 26/04/26 14:52]
 * PClassDescriptor<PClassDescriptorDynamic> -> +891330
 */

/// <inheritdoc cref="PClassDescriptor"/>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PClassDescriptorDynamic {
    public PClassDescriptor base_PClassDescriptor;     // 0x0
    public ushort           __0x94;
    public ushort           m_currentMemberCount;      // 0x96
    public nint             m_actualSize;              // 0x98 - name: +70FBC4, +4808C
    public PArray<byte>     m_defaultBufferStorage;    // 0x9C
    public PArray<byte>     m_validationBufferStorage; // 0xA4
    public PArray<byte>     m_writeMaskBufferStorage;  // 0xAC
    public PString          m_nameAsString;            // 0xB4
}

/* [fkelava 17/03/26 04:13]
 * ctors of this class are all inlined; name inferred from RTTI metadata of numerous derivations
 *
 * +80A160, 80B180, 80B620, 80E448, 8312F8 - Phyre::PSimpleDoubleListElement<>
 */

/// <summary>An element of a doubly-linked list of <typeparamref name="T"/>.</summary>
/// <remarks>
///     Unlike typical implementations, the absence of an element is not denoted by <c>null</c>,
///     but by the next and/or previous pointer being equal to the head pointer.
/// </remarks>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal readonly struct PSimpleDoubleListElement<T> where T : unmanaged {
    public readonly PSimpleDoubleListElement<T>* ptr_next;
    public readonly PSimpleDoubleListElement<T>* ptr_prev;

    public unsafe readonly PSimpleDoubleListElement<T>* next(PSimpleDoubleListElement<T>* head) {
        if (ptr_next == head) return null;
        return ptr_next;
    }

    public unsafe readonly PSimpleDoubleListElement<T>* prev(PSimpleDoubleListElement<T>* head) {
        if (ptr_prev == head) return null;
        return ptr_prev;
    }
}

/* [fkelava 11/03/26 20:00]
 * .ctor -> +9C550
 * .dtor -> +9C680
 */

/// <summary>
///     A free list of <typeparamref name="T"/>.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PFreeList<T> where T : unmanaged {
    public T*   __0x00_head;      // inferred from various iterator methods
    public nint __0x04_size;
    public nint __0x08_block_size;
    public nint __0x0C_alignment;
    public nint __0x10_name;      // null-terminated ANSI/UTF-8 string
    public nint __0x14;

    public override string ToString() {
        return $"{nameof(PFreeList<>)}<{Marshal.PtrToStringAnsi(__0x10_name)}>";
    }
}

/* [fkelava 11/03/26 20:00]
 * .ctor -> +3DE70
 */

/// <summary>
///     A namespace is a group of <see cref="PClassDescriptor"/>s. It can contain nested namespaces as well.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PNamespace {
    public PSimpleDoubleListElement<PNamespace>       base_PSimpleDoubleListElement;
    public PSimpleDoubleListElement<PClassDescriptor> __0x08_class_descriptors;
    public nint                                       m_index;              // name: +24FE9
    public PSimpleDoubleListElement<PNamespace>       __0x14_sub_namespaces;
}

/* [fkelava 19/03/26 16:20]
 * .ctor -> +3F910
 */

/// <summary>A cluster is, roughly spoken, a Phyre asset container.</summary>
/// <remarks>
///     On disk, a cluster contains the asset in question, references to other
///     assets that must be simultaneously loaded, and more.
/// </remarks>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PCluster {
    public PNamespace                              __0x00_namespace;
    public PSimpleDoubleListElement<PInstanceList> __0x1C_instance_lists;
    public nint                                    __0x24;
    public PFreeList<PInstanceList>                __0x28_free_list_PInstanceList;
    public PWorld*                                 ptr_world; // deduced from Phyre::PWorld::addInstanceList (+433F0)
    public nint                                    __0x44;
    public PSimpleDoubleListElement<PUnknown>      __0x48;
}

/* [fkelava 19/03/26 16:20]
 * .ctor -> +1A0390
 *
 * The purpose of this class is not entirely clear, because only the constructor remains
 * but _not_ the RTTI inheritance graph which would perhaps shed more light.
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PNamedSemanticDescriptor {
    public PType                              base_PType;
    public PSimpleDoubleListElement<PUnknown> base_PSimpleDoubleListElement;
}

/// <summary>A stub that corresponds to no Phyre type.</summary>
/// <remarks>Used when a target Phyre type is not known, as a placeholder.</remarks>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
public struct PUnknown {
    public nint __0x00;
    public nint __0x04;
    public nint __0x08;
    public nint __0x0C;
    public nint __0x10;
    public nint __0x14;
    public nint __0x18;
    public nint __0x1C;
    public nint __0x20;
    public nint __0x24;
    public nint __0x28;
    public nint __0x2C;
    public nint __0x30;
    public nint __0x34;
    public nint __0x38;
    public nint __0x3C;
    public nint __0x40;
    public nint __0x44;
    public nint __0x48;
    public nint __0x4C;
    public nint __0x50;
    public nint __0x54;
    public nint __0x58;
    public nint __0x5C;
    public nint __0x60;
    public nint __0x64;
    public nint __0x68;
    public nint __0x6C;
    public nint __0x70;
    public nint __0x74;
    public nint __0x78;
    public nint __0x7C;
}

/* [fkelava 25/03/26 17:04]
 * Types from this point onward were obtained by querying the global PNamespace for its class descriptors.
 *
 * Call Phyre::PNamespace::GetGlobalNamespace (+3E3E0), iterate over its class descriptors, then recurse over all sub-namespaces.
 */

/* [fkelava 25/03/26 18:30]
 * PClassDescriptor<PString> -> +891048
 */

/// <summary>
///     A simple null-terminated string.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PString {
    public nint m_buffer;

    public override string ToString() {
        return Marshal.PtrToStringAnsi(m_buffer) ?? string.Empty;
    }
}

/* [fkelava 25/03/26 18:30]
 * Derived from all class descriptors which are template instantiations of PArray, e.g.
 *
 * +1545010 (PArray<PPostEffectBase*>)
 * +15448A0 (PArray<PPostEffectManager>)
 * +8A9AB0  (PArray<float>) etc.
 *
 * In Ghidra each specialization is presented explicitly.
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PArray<T> where T : unmanaged {
    public uint m_count; // name: +70FD3C -> +90AE0 (and many others)
    public T*   m_els;   // name: +70FD80 -> +90BC1 (and many others)

    [UnscopedRef]
    public readonly unsafe Span<T> as_span() => new Span<T>(m_els, int.CreateChecked(m_count));
}

/* [fkelava 25/03/26 18:30]
 * Derived from all class descriptors which are template instantiations of PSharray, e.g.
 *
 * +8AB298 (PSharray<PAnimationClip*>)
 *
 * In Ghidra each specialization is presented explicitly.
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PSharray<T> where T : unmanaged {
   /* [fkelava 02/05/26 02:00]
    * In reality m_u is a union of T and T*,
    * but this cannot be modeled in a generic.
    *
    * The caller must cast to T if required.
    */

    public uint m_count;
    public T*   m_u;
}

/* [fkelava 25/03/26 21:00]
 * Derived from appearance in the PClassDescriptor of PTextureCommonBase.
 *
 * Neither the constructor nor class descriptor are known at this time.
 * Field meanings were deduced by debugger inspection.
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PTextureFormatBase {
    public nint                __0x00_format_name;
    public PTextureFormatBase* __0x04;
    public nint                __0x08_flags;
    public nint                __0x0C;
    public nint                __0x10;

    public override string ToString() {
        return $"{nameof(PTextureFormatBase)} - {Marshal.PtrToStringAnsi(__0x00_format_name)}";
    }
}

/* [fkelava 25/03/26 18:30]
 * Phyre::PRendering::PTextureCommonBase::Bind() -> +C20C0
 * PClassDescriptor<PTextureCommonBase>          -> +8A3530
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PTextureCommonBase {
    public PTextureFormatBase* m_format;       // 0x0
    public byte                m_memoryType;   // 0x5
    public byte                __0x06;
    public byte                __0x07;
    public uint                __0x08;
    public uint                m_mipmapCount;  // 0xC
    public uint                m_maxMipLevel;  // 0x10
    public int                 m_textureFlags; // 0x14
    public uint                __0x18;
}

/* [fkelava 25/03/26 18:30]
 * Phyre::PRendering::PTexture2DBase::Bind() -> +C3510
 * PClassDescriptor<PTexture2DBase>          -> +8A3738
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PTexture2DBase {
    public PTextureCommonBase base_PTextureCommonBase;
    public uint               m_width;  // 0x1C
    public uint               m_height; // 0x20
}

/* [fkelava 25/03/26 18:30]
 * PClassDescriptor<PTexture2DD3D11> -> +8B39A0
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal unsafe struct PTexture2DD3D11 {
    public PTexture2DBase  base_PTexture2DBase;
    public uint            __0x24;
    public ID3D11Resource* ptr_d3d_resource; // discovered by Rurusachi
    public uint            __0x2C;
    public PUnknown*       __0x30;
    public uint            __0x34;
    public uint            __0x38;
    public uint            __0x3C;
    public uint            __0x40;
    public uint            __0x44;
    public uint            __0x48;
    public uint            __0x4C;
    public uint            __0x50;
    public uint            __0x54;
    public uint            __0x58;
    public uint            __0x5C;
    public uint            __0x60;
    public uint            __0x64;
    public uint            __0x68;
    public uint            __0x6C;
    public uint            is_bound; // 0x70 - name: +196120 - PTexture2DD3D11::isBound()
}

/* [fkelava 25/03/26 18:30]
 * Phyre::PRendering::PTexture2D::Bind() -> +C34F0
 * PClassDescriptor<PTexture2D>          -> +8A37D0
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PTexture2D {
    public PTexture2DD3D11 base_PTexture2DD3D11;
}

/* [fkelava 26/04/26 14:52]
 * Phyre::PWorld::Bind()    -> +42F00
 * PClassDescriptor<PWorld> -> +890E30
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PWorld {
    public uint __0x00;
    public uint __0x04;
    public uint __0x08;
    public uint __0x0C;
}

/* [fkelava 26/04/26 14:52]
 * Phyre::PSerialization::PStreamFile::PStreamFile() -> +207D80
 */

/// <summary>
///     A file as seen by the game. Can be backed by either a VBF or OS handle.
/// </summary>
[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PStreamFile {
    public HANDLE handle_os;
    public VFile* handle_vbf;
}

/* [fkelava 26/04/26 14:52]
 * PClassDescriptor<PApplication> -> +8C9D20
 */

[StructLayout(LayoutKind.Explicit, Size = 0x3A0)]
public struct PApplication { }
// this class (descriptor) has a parent; PClassDescriptor<PBase (sz 0x0, align 0x1)>

/* [fkelava 21/12/26 01:10]
 * Obtained from PFreeList ctor -> +9C480
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)] // 0x14
public struct PMapPair {
    public uint _0x00;
    public uint _0x04;
    public uint _0x08;
    public uint _0x0C;
    public uint _0x10;
}

/* [fkelava 29/12/26 02:25]
 * Obtained from PRenderThread::handleNonRenderInstanceCommand -> +214C60
 */

internal enum PRenderCommandType {
    SET_VIEWPORT                    = 0x4,
    SET_SCISSOR                     = 0x5,
    SET_CLEAR_COLOR_VF4             = 0x6,
    SET_CLEAR_COLOR_U4              = 0x7,
    SET_CLEAR_COLOR_U8              = 0x8,
    SET_CLEAR_DEPTH                 = 0x9,
    SET_CLEAR_STENCIL               = 0xA,
    SET_COLOR_TARGET                = 0xB,
    SET_DEPTH_STENCIL_TARGET        = 0xC,
    COPY_VIEWPORT_IMAGE             = 0xD,
    STRETCH_BLIT                    = 0xE,
    CLEAR_STRUCTURED_BUFFER         = 0x10,
    RESET_STRUCTURED_BUFFER_COUNTER = 0x11,
    COPY_STRUCTURE_COUNT            = 0x12,
    BEGIN_SCENE                     = 0x13,
    CLEAR_SCENE                     = 0x14,
    END_SCENE                       = 0x15,
    FLIP                            = 0x16, // reserved
    FLIP_EYE                        = 0x17, // no-op
    SET_BLENDING                    = 0x18,
    SET_BLENDING_SEPARATE           = 0x19,
    SET_BLEND_COLOR                 = 0x1A,
    SET_ALPHA                       = 0x1B,
    SET_ALPHA_TO_DITHER             = 0x1C,
    SET_BLEND_EQUATION              = 0x1D,
    SET_DEPTH                       = 0x1E,
    SET_DEPTH_MASK                  = 0x1F,
    SET_CULL_FACE                   = 0x20,
    SET_POLYGON_FILL                = 0x21,
    SET_POLYGON_OFFSET              = 0x22,
    SET_COLOR_MASK                  = 0x23,
    SET_POINT_SIZE                  = 0x24,
    SET_LINE_WIDTH                  = 0x25,
    SET_POINT_TEX_COORD_MASK        = 0x26,
    SET_TWO_SIDED_STENCIL           = 0x27,
    SET_DEPTH_BOUNDS                = 0x28,
    MARKER_SET                      = 0x29,
    MARKER_PUSH                     = 0x2A,
    MARKER_POP                      = 0x2B,
}

/* [fkelava 29/12/26 02:40]
 * This struct is at least 0x44 in size. The contents past and including +0x08
 * are opaquely reinterpreted as whatever arguments are needed for a given render command.
 */

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
internal struct PRenderCommand {
    public PRenderCommandType type;
}
