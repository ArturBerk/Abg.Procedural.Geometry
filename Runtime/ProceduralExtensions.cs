using System;
using System.Runtime.CompilerServices;
using Abg.Procedural;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Abg
{
    public static class ProceduralExtensions
    {
        public static Bounds CalculateBounds<TVertex>(ref this NativeMeshBuilder<TVertex> meshBuilder)
            where TVertex : unmanaged, IVertexWithPosition<float3>
        {
            if (meshBuilder.VertexCount <= 0) return default;

            var bounds = new Bounds(meshBuilder.Vertex(0).Position, Vector3.zero);
            for (int i = 1; i < meshBuilder.VertexCount; i++)
            {
                bounds.Encapsulate(meshBuilder.Vertex(i).Position);
            }

            return bounds;
        }

        public static void CalculateBounds<TVertex>(ref this SubMeshBuilder<TVertex> meshBuilder)
            where TVertex : unmanaged, IVertexWithPosition<float3>
        {
            if (meshBuilder.Vertices.Count <= 0) return;

            var bounds = new Bounds(meshBuilder.Vertices[0].Position, Vector3.zero);
            for (int i = 1; i < meshBuilder.Vertices.Count; i++)
            {
                bounds.Encapsulate(meshBuilder.Vertices[i].Position);
            }

            meshBuilder.Bounds = bounds;
        }
        
        public static void ToPositionSpan<TVertex>(this MeshBuilder<TVertex> builder, Span<float3> vSpan)
            where TVertex : unmanaged, IVertexWithPosition<float3>
        {
            // if (vSpan.Length != Count)
            //     throw new InvalidOperationException("Can't write vertices to span, length is different");
            var offset = 0;
            for (int i = 0; i < builder.SubMeshes.Count; i++)
            {
                ref var subMeshBuilder = ref builder.SubMeshes[i];
                var verticesCount = subMeshBuilder.Vertices.Count;
                var targetSpan = vSpan.Slice(offset, verticesCount);
                offset += verticesCount;

                for (int j = 0; j < targetSpan.Length; j++)
                {
                    targetSpan[j] = subMeshBuilder.Vertices[j].Position;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddTriangle<TVertex>(ref this SubMeshBuilder<TVertex> meshBuilder,
            TVertex v0, TVertex v1, TVertex v2)
            where TVertex : unmanaged, IVertexWithPosition<float3>
        {
            using var part = meshBuilder.StartPart();
            part.Vertices.Add(v0);
            part.Vertices.Add(v1);
            part.Vertices.Add(v2);
            part.Indices.AddTriangle(0, 1, 2);
        }
    }
}