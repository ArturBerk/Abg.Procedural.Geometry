using System;
using System.Runtime.CompilerServices;
using Abg.Procedural;
using Unity.Collections;
using Unity.Mathematics;

namespace Abg
{
    public struct Vertex_P3 : IVertexWithPosition<float3>
    {
        public static readonly VertexAttributes Attributes = VertexAttributes.WithPosition(Allocator.Domain);

        public float3 Position;

        public Vertex_P3(float3 position)
        {
            Position = position;
        }

        float3 IVertexWithPosition<float3>.Position
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Position;
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => Position = value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vertex_P3(ValueTuple<float3> value)
        {
            return new Vertex_P3(value.Item1);
        }
    }

    public struct Vertex_P3_N3 : IVertexWithPosition<float3>
    {
        public static readonly VertexAttributes Attributes =
            VertexAttributes.WithPosition(Allocator.Domain).WithNormal();

        public float3 Position;
        public float3 Normal;

        public Vertex_P3_N3(float3 position, float3 normal)
        {
            Position = position;
            Normal = normal;
        }

        float3 IVertexWithPosition<float3>.Position
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Position;
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => Position = value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vertex_P3_N3(ValueTuple<float3, float3> value)
        {
            return new Vertex_P3_N3(value.Item1, value.Item2);
        }
    }
    
    public struct Vertex_P3_N3_UV2 : IVertexWithPosition<float3>
    {
        public static readonly VertexAttributes Attributes =
            VertexAttributes.WithPosition(Allocator.Domain).WithNormal().WithTexCoord0();

        public float3 Position;
        public float3 Normal;
        public float2 Uv;

        public Vertex_P3_N3_UV2(float3 position, float3 normal, float2 uv)
        {
            Position = position;
            Normal = normal;
            Uv = uv;
        }

        float3 IVertexWithPosition<float3>.Position
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Position;
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => Position = value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vertex_P3_N3_UV2(ValueTuple<float3, float3, float2> value)
        {
            return new Vertex_P3_N3_UV2(value.Item1, value.Item2, value.Item3);
        }
    }
}