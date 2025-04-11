using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Abg.Procedural
{
    public static class NativeMeshBuilderExtensions
    {
        public static void Apply<T>(this NativeMeshBuilder<T> builder, Component behaviour,
            bool applyToCollider = false) where T : unmanaged
        {
            var mf = behaviour.GetComponent<MeshFilter>();
            var mesh = builder.ToMesh();
            if (mf != null)
            {
                mf.sharedMesh = mesh;
            }

            if (!applyToCollider) return;
            var mc = behaviour.GetComponent<MeshCollider>();
            if (mc != null)
            {
                mc.sharedMesh = mesh;
            }
        }

        public static void ApplyAndClear<T>(this NativeMeshBuilder<T> builder, Component behaviour,
            bool applyToCollider = false, bool updateBounds = true) where T : unmanaged
        {
            Apply(builder, behaviour, applyToCollider);
            builder.Clear();
        }

        public static Mesh ApplyShared<T>(this NativeMeshBuilder<T> builder, Component behaviour,
            bool applyToCollider = false, bool updateBounds = true) where T : unmanaged
        {
            var mf = behaviour.GetComponent<MeshFilter>();
            var mesh = builder.ToMesh(mf?.sharedMesh, updateBounds);
            if (mf != null)
            {
                mf.sharedMesh = mesh;
            }

            if (!applyToCollider) return mesh;
            var mc = behaviour.GetComponent<MeshCollider>();
            if (mc != null)
            {
                mc.sharedMesh = mesh;
            }

            return mesh;
        }

        public static void ApplySharedAndClear<T>(this NativeMeshBuilder<T> builder, Component behaviour,
            bool applyToCollider = false) where T : unmanaged
        {
            ApplyShared(builder, behaviour, applyToCollider);
            builder.Clear();
        }

        public unsafe static void CopyIndices<T>(this NativeMeshBuilder<T> builder, Span<int> indices) where T : unmanaged
        {
            if (indices.Length != builder.IndexCount)
                throw new ArgumentException();
            fixed (int* pIndices = indices)
            {
                UnsafeUtility.MemCpy(pIndices, builder.indices.Ptr, UnsafeUtility.SizeOf<int>() * indices.Length);
            }
        }
    }
}