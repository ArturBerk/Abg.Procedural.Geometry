using System;
using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;

namespace Abg.Procedural
{
    internal static class GeometryVertexAttributeAccess
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Set(this GeometryVertexAttribute attr, float value)
        {
            if (attr.data == null)
                return;
            switch (attr.format)
            {
                case GeometryVertexAttributeFormat.Float:
                    if (attr.size >= 1)
                        *(float*)attr.data = value;
                    break;
                case GeometryVertexAttributeFormat.Half:
                    if (attr.size >= 1)
                        *(half*)attr.data = (half)value;
                    break;
                case GeometryVertexAttributeFormat.UNorm:
                    if (attr.size >= 1)
                        *(byte*)attr.data = (byte)(math.saturate(value) * 255);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Set(this GeometryVertexAttribute attr, float2 value)
        {
            if (attr.data == null)
                return;
            switch (attr.format)
            {
                case GeometryVertexAttributeFormat.Float:
                    switch (attr.size)
                    {
                        case >= 2:
                            *(float2*)attr.data = value;
                            break;
                        case 1:
                            ((float*)attr.data)[0] = value.x;
                            break;
                    }

                    break;
                case GeometryVertexAttributeFormat.Half:
                    switch (attr.size)
                    {
                        case >= 2:
                            *(half2*)attr.data = (half2)value;
                            break;
                        case 1:
                            ((half*)attr.data)[0] = (half)value.x;
                            break;
                    }

                    break;
                case GeometryVertexAttributeFormat.UNorm:
                    switch (attr.size)
                    {
                        case >= 2:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            fData[1] = (byte)(math.saturate(value.y) * 255);
                            break;
                        }
                        case 1:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            break;
                        }
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Set(this GeometryVertexAttribute attr, float3 value)
        {
            if (attr.data == null)
                return;
            switch (attr.format)
            {
                case GeometryVertexAttributeFormat.Float:
                    switch (attr.size)
                    {
                        case >= 3:
                            UnsafeUtility.CopyStructureToPtr(ref value, attr.data);
                            break;
                        case 2:
                            var fData = (float*)attr.data;
                            fData[0] = value.x;
                            fData[1] = value.y;
                            break;
                        case 1:
                            ((float*)attr.data)[0] = value.x;
                            break;
                    }

                    break;
                case GeometryVertexAttributeFormat.Half:
                    switch (attr.size)
                    {
                        case >= 3:
                            *(half3*)attr.data = (half3)value;
                            break;
                        case 2:
                            var fData = (half*)attr.data;
                            fData[0] = (half)value.x;
                            fData[1] = (half)value.y;
                            break;
                        case 1:
                            ((half*)attr.data)[0] = (half)value.x;
                            break;
                    }

                    break;
                case GeometryVertexAttributeFormat.UNorm:
                    switch (attr.size)
                    {
                        case >= 3:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            fData[1] = (byte)(math.saturate(value.y) * 255);
                            fData[2] = (byte)(math.saturate(value.z) * 255);
                            break;
                        }
                        case 2:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            fData[1] = (byte)(math.saturate(value.y) * 255);
                            break;
                        }
                        case 1:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            break;
                        }
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Set(this GeometryVertexAttribute attr, float4 value)
        {
            if (attr.data == null)
                return;
            switch (attr.format)
            {
                case GeometryVertexAttributeFormat.Float:
                    switch (attr.size)
                    {
                        case >= 4:
                            *(float4*)attr.data = value;
                            break;
                        case 3:
                        {
                            var fData = (float*)attr.data;
                            fData[0] = value.x;
                            fData[1] = value.y;
                            fData[2] = value.z;
                            break;
                        }
                        case 2:
                        {
                            var fData = (float*)attr.data;
                            fData[0] = value.x;
                            fData[1] = value.y;
                            break;
                        }
                        case 1:
                            ((float*)attr.data)[0] = value.x;
                            break;
                    }

                    break;
                case GeometryVertexAttributeFormat.Half:
                    switch (attr.size)
                    {
                        case >= 4:
                            *(half4*)attr.data = (half4)value;
                            break;
                        case 3:
                        {
                            var fData = (half*)attr.data;
                            fData[0] = (half)value.x;
                            fData[1] = (half)value.y;
                            fData[2] = (half)value.z;
                            break;
                        }
                        case 2:
                        {
                            var fData = (half*)attr.data;
                            fData[0] = (half)value.x;
                            fData[1] = (half)value.y;
                            break;
                        }
                        case 1:
                            ((half*)attr.data)[0] = (half)value.x;
                            break;
                    }

                    break;
                case GeometryVertexAttributeFormat.UNorm:
                    switch (attr.size)
                    {
                        case >= 4:
                        {
                            byte* fData = (byte*)attr.data;
                            var clamped = math.saturate(value);
                            fData[0] = (byte)(clamped.x * 255);
                            fData[1] = (byte)(clamped.y * 255);
                            fData[2] = (byte)(clamped.z * 255);
                            fData[3] = (byte)(clamped.w * 255);
                            break;
                        }
                        case 3:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            fData[1] = (byte)(math.saturate(value.y) * 255);
                            fData[2] = (byte)(math.saturate(value.z) * 255);
                            break;
                        }
                        case 2:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            fData[1] = (byte)(math.saturate(value.y) * 255);
                            break;
                        }
                        case 1:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = (byte)(math.saturate(value.x) * 255);
                            break;
                        }
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void Set(this GeometryVertexAttribute attr, Color32 value)
        {
            if (attr.data == null)
                return;
            switch (attr.format)
            {
                case GeometryVertexAttributeFormat.Float:
                    Set(attr, new float4(
                        value.r / 255f,
                        value.g / 255f,
                        value.b / 255f,
                        value.a / 255f
                        ));
                    break;
                case GeometryVertexAttributeFormat.Half:
                    Set(attr, new float4(
                        value.r / 255f,
                        value.g / 255f,
                        value.b / 255f,
                        value.a / 255f
                    ));
                    break;
                case GeometryVertexAttributeFormat.UNorm:
                    switch (attr.size)
                    {
                        case >= 4:
                        {
                            *(Color32*)attr.data = value;
                            break;
                        }
                        case 3:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = value.r;
                            fData[1] = value.g;
                            fData[2] = value.b;
                            break;
                        }
                        case 2:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = value.r;
                            fData[1] = value.g;
                            break;
                        }
                        case 1:
                        {
                            byte* fData = (byte*)attr.data;
                            fData[0] = value.r;
                            break;
                        }
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}