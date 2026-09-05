using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Abg.Procedural;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Abg
{
    [StructLayout(LayoutKind.Sequential)]
    // [NativeContainer]
    public unsafe struct MeshBuilder<TVertex> : INativeDisposable
        where TVertex : unmanaged
    {
// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//         internal AtomicSafetyHandle m_Safety;
//         // internal int m_SafetyIndexHint;
//         // internal static readonly SharedStatic<int> s_staticSafetyId =
//         //      SharedStatic<int>.GetOrCreate<MeshBuilder<TVertex>>(); 
// #endif
        [NativeDisableUnsafePtrRestriction]
        private InternalData* data;

        public VertexAccess Vertices;
        public IndexAccess Indices;
        public SubMeshAccess SubMeshes;

        public bool IsCreated => data != null;

        public MeshBuilder(VertexAttributes vertexAttributes, AllocatorManager.AllocatorHandle allocator) : this()
        {
            data = AllocatorManager.Allocate<InternalData>(allocator);
            *data = new InternalData(data, allocator, vertexAttributes);
            SubMeshes = new SubMeshAccess(
                (VertexAttributes*)UnsafeUtility.AddressOf(ref data->VertexAttributes),
                (UnsafeList<SubMeshBuilder<TVertex>>*)UnsafeUtility.AddressOf(ref data->SubMeshes));
            Vertices = new VertexAccess(UnsafeUtility.AddressOf(ref data->SubMeshes));
            Indices = new IndexAccess(UnsafeUtility.AddressOf(ref data->SubMeshes));

// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             m_Safety = CollectionHelper.CreateSafetyHandle(allocator.Handle);
//
//             // CollectionHelper.SetStaticSafetyId<MeshBuilder<TVertex>>(ref m_Safety, ref s_staticSafetyId.Data);
//             //
//             // m_SafetyIndexHint = (allocator.Handle).AddSafetyHandle(m_Safety);
//
//             // AtomicSafetyHandle.SetBumpSecondaryVersionOnScheduleWrite(m_Safety, true);
// #endif
        }

        public void ToMesh(Mesh mesh, Bounds bounds, bool jointSubMeshes = true,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            if (mesh == null)
                mesh = new Mesh();
            if (SubMeshes.Count == 0)
                return;
            var meshDataArray = Mesh.AllocateWritableMeshData(1);
            ToMeshData(meshDataArray[0], jointSubMeshes, meshUpdateFlags);
            Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, mesh, meshUpdateFlags);
            mesh.bounds = bounds;
        }
        
        public void ToMesh(Mesh mesh, bool jointSubMeshes = true,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            if (mesh == null)
                mesh = new Mesh();
            if (SubMeshes.Count == 0)
                return;
            var meshDataArray = Mesh.AllocateWritableMeshData(1);
            ToMeshData(meshDataArray[0], jointSubMeshes, meshUpdateFlags);
            Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, mesh, meshUpdateFlags);
            mesh.bounds = JoinSubBounds();
        }

        public Bounds JoinSubBounds()
        {
            var bounds = default(Bounds);
            for (int i = 0; i < SubMeshes.Count; i++)
            {
                if (i == 0)
                    bounds = SubMeshes[i].Bounds;
                else
                {
                    bounds.Encapsulate(SubMeshes[i].Bounds);
                }
            }

            return bounds;
        }

        public JobHandle ToMeshDataAsJob(Mesh.MeshData meshData, JobHandle deps, bool jointSubMeshes = true,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            return new ToMeshDataJob(this, meshData, jointSubMeshes, meshUpdateFlags).Schedule(deps);
        }

        public readonly struct VertexAccess
        {
            [NativeDisableUnsafePtrRestriction]
            private readonly UnsafeList<SubMeshBuilder<TVertex>>* subMeshes;

            public int CalculateCount()
            {
                var sum = 0;
                for (int i = 0; i < subMeshes->Length; i++)
                {
                    sum += subMeshes->Ptr[i].Vertices.Count;
                }

                return sum;
            }

            internal VertexAccess(void* subMeshes)
            {
                this.subMeshes = (UnsafeList<SubMeshBuilder<TVertex>>*)subMeshes;
            }

            public void ToSpan(Span<TVertex> vSpan)
            {
                // if (vSpan.Length != Count)
                //     throw new InvalidOperationException("Can't write vertices to span, length is different");
                var offset = 0;
                for (int i = 0; i < subMeshes->Length; i++)
                {
                    ref var subMeshBuilder = ref subMeshes->Ptr[i];
                    var verticesCount = subMeshBuilder.Vertices.Count;
                    var targetSpan = vSpan.Slice(offset, verticesCount);
                    offset += verticesCount;
                    subMeshBuilder.Vertices.ToSpan(targetSpan);
                }
            }
        }

        public struct IndexAccess
        {
            [NativeDisableUnsafePtrRestriction]
            private readonly UnsafeList<SubMeshBuilder<TVertex>>* subMeshes;

            public int CalculateCount()
            {
                var sum = 0;
                for (int i = 0; i < subMeshes->Length; i++)
                {
                    sum += subMeshes->Ptr[i].Indices.Count;
                }

                return sum;
            }

            internal IndexAccess(void* subMeshes)
            {
                this.subMeshes = (UnsafeList<SubMeshBuilder<TVertex>>*)subMeshes;
            }

            public void ToSpan(Span<int> vSpan)
            {
                // if (vSpan.Length != Count)
                //     throw new InvalidOperationException("Can't write vertices to span, length is different");
                var offset = 0;
                var indexOffset = 0;
                for (int i = 0; i < subMeshes->Length; i++)
                {
                    ref var subMeshBuilder = ref subMeshes->Ptr[i];
                    var indicesCount = subMeshBuilder.Indices.Count;
                    var targetSpan = vSpan.Slice(offset, indicesCount);
                    offset += indicesCount;
                    subMeshBuilder.Indices.ToSpan(targetSpan, indexOffset);
                    indexOffset += subMeshBuilder.Vertices.Count;
                }
            }
        }

        private struct ToMeshDataJob : IJob
        {
            [ReadOnly] public MeshBuilder<TVertex> MeshBuilder;
            [WriteOnly] public Mesh.MeshData Mesh;
            [WriteOnly] public bool JoinSubMeshes;
            [WriteOnly] public MeshUpdateFlags MeshUpdateFlags;

            public ToMeshDataJob(
                MeshBuilder<TVertex> meshBuilder,
                Mesh.MeshData mesh,
                bool joinSubMeshes = true,
                MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
            {
                MeshBuilder = meshBuilder;
                Mesh = mesh;
                JoinSubMeshes = joinSubMeshes;
                MeshUpdateFlags = meshUpdateFlags;
            }

            public void Execute()
            {
                MeshBuilder.ToMeshData(Mesh, JoinSubMeshes, MeshUpdateFlags);
            }
        }

        public void ToMeshData(Mesh.MeshData meshData, bool jointSubMeshes = true,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            if (SubMeshes.Count == 0)
                return;
            if (SubMeshes.Count == 1)
            {
                SubMeshes[0].ToMeshData(meshData, meshUpdateFlags);
                return;
            }

            var vertexCount = 0;
            var indexCount = 0;
            var bounds = default(Bounds);
            for (int i = 0; i < SubMeshes.Count; i++)
            {
                vertexCount += SubMeshes[i].Vertices.Count;
                indexCount += SubMeshes[i].Indices.Count;
                if (i == 0)
                    bounds = SubMeshes[i].Bounds;
                else
                {
                    bounds.Encapsulate(SubMeshes[i].Bounds);
                }
            }

            meshData.SetVertexBufferParams(vertexCount, data->VertexAttributes);
            meshData.SetIndexBufferParams(indexCount, IndexFormat.UInt32);

            var vertexData = meshData.GetVertexData<TVertex>();
            var indexData = meshData.GetIndexData<int>();

            meshData.subMeshCount = jointSubMeshes ? 1 : SubMeshes.Count;

            var vertexOffset = 0;
            var indexOffset = 0;
            for (int i = 0; i < SubMeshes.Count; i++)
            {
                var subMeshBuilder = SubMeshes[i];
                var vSpan = vertexData.AsSpan().Slice(vertexOffset, subMeshBuilder.Vertices.Count);
                var iSpan = indexData.AsSpan().Slice(indexOffset, subMeshBuilder.Indices.Count);
                subMeshBuilder.Vertices.ToSpan(vSpan);
                subMeshBuilder.Indices.ToSpan(iSpan, vertexOffset);

                if (!jointSubMeshes)
                {
                    // Диапазон вершин — явно: конструктор SubMeshDescriptor его не заполняет, а вывести из индексов
                    // Unity может только при валидации. Нули ломают потребителей дескриптора (BVH в UnifiedRayTracing).
                    meshData.SetSubMesh(i, new SubMeshDescriptor(indexOffset, iSpan.Length)
                    {
                        firstVertex = vertexOffset,
                        vertexCount = vSpan.Length
                    }, meshUpdateFlags);
                }

                vertexOffset += vSpan.Length;
                indexOffset += iSpan.Length;
            }

            if (jointSubMeshes)
            {
                // Диапазон вершин — явно: конструктор SubMeshDescriptor его не заполняет, а вывести из индексов
                // Unity может только при валидации. Нули ломают потребителей дескриптора (BVH в UnifiedRayTracing).
                meshData.SetSubMesh(0, new SubMeshDescriptor(0, indexData.Length)
                {
                    firstVertex = 0,
                    vertexCount = vertexCount
                }, meshUpdateFlags);
            }
        }

        public readonly struct SubMeshAccess
        {
            [NativeDisableUnsafePtrRestriction]
            private readonly UnsafeList<SubMeshBuilder<TVertex>>* subMeshes;
            [NativeDisableUnsafePtrRestriction]
            private readonly VertexAttributes* vertexAttributes;

            public ref SubMeshBuilder<TVertex> this[int index]
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => ref (*subMeshes).ElementAt(index);
            }

            public int Count => subMeshes->Length;

            public SubMeshAccess(VertexAttributes* vertexAttributes,
                UnsafeList<SubMeshBuilder<TVertex>>* subMeshes)
            {
                this.vertexAttributes = vertexAttributes;
                this.subMeshes = subMeshes;
            }

            public SubMeshBuilder<TVertex> Add()
            {
                var builder = new SubMeshBuilder<TVertex>(*vertexAttributes, subMeshes->Allocator);
                subMeshes->Add(builder);
                return builder;
            }
        }

        private struct InternalData : IDisposable
        {
            public UnsafeList<SubMeshBuilder<TVertex>> SubMeshes;
            public AllocatorManager.AllocatorHandle Allocator;
            [NativeDisableUnsafePtrRestriction]
            public InternalData* Data;
            [NativeDisableUnsafePtrRestriction]
            public VertexAttributes VertexAttributes;

            public InternalData(InternalData* dataPtr, AllocatorManager.AllocatorHandle allocatorHandle,
                VertexAttributes vertexAttributes)
            {
                Data = dataPtr;
                Allocator = allocatorHandle;
                VertexAttributes = vertexAttributes;
                SubMeshes = new UnsafeList<SubMeshBuilder<TVertex>>(4, allocatorHandle);
            }

            public void Dispose()
            {
                foreach (var subMeshBuilder in SubMeshes)
                {
                    subMeshBuilder.Dispose();
                }

                SubMeshes.Dispose();
                AllocatorManager.Free(Allocator, Data);
            }
        }

        public void Dispose()
        {
// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             if (!AtomicSafetyHandle.IsDefaultValue(m_Safety))
//             {
//                 AtomicSafetyHandle.CheckExistsAndThrow(m_Safety);
//             }
// #endif
            if (!IsCreated)
                return;

// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             CollectionHelper.DisposeSafetyHandle(ref m_Safety);
// #endif
            data->Dispose();
            data = null;
        }

        public JobHandle Dispose(JobHandle inputDeps)
        {
// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             if (!AtomicSafetyHandle.IsDefaultValue(m_Safety))
//             {
//                 AtomicSafetyHandle.CheckExistsAndThrow(m_Safety);
//             }
// #endif
            if (!IsCreated)
            {
                return inputDeps;
            }

// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             var jobHandle = new MeshBuilderDisposeJob
//             {
//                 Data = new MeshBuilderDispose
//                 {
//                     data = data,
//                     m_Safety = m_Safety
//                 }
//             }.Schedule(inputDeps);
//             AtomicSafetyHandle.Release(m_Safety);
// #else
            var jobHandle = new MeshBuilderDisposeJob
            {
                Data = new MeshBuilderDispose
                {
                    data = data
                }
            }.Schedule(inputDeps);
// #endif
            data = null;
            return jobHandle;
        }


        [BurstCompile]
        private struct MeshBuilderDisposeJob : IJob
        {
            internal MeshBuilderDispose Data;

            public void Execute()
            {
                Data.Dispose();
            }
        }

        [NativeContainer]
        private struct MeshBuilderDispose
        {
            [NativeDisableUnsafePtrRestriction]
            public InternalData* data;

// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             internal AtomicSafetyHandle m_Safety;
// #endif

            public void Dispose()
            {
                data->Dispose();
            }
        }
    }

    public unsafe struct SubMeshBuilder<TVertex> where TVertex : unmanaged
    {
        [NativeDisableUnsafePtrRestriction]
        private InternalData* data;
        public VertexAccess Vertices;
        public IndexAccess Indices;

        public Bounds Bounds
        {
            get => data->Bounds;
            set => data->Bounds = value;
        }

        public SubMeshBuilder(VertexAttributes vertexAttributes, AllocatorManager.AllocatorHandle allocator)
        {
            data = AllocatorManager.Allocate<InternalData>(allocator);
            *data = new InternalData(data, allocator, vertexAttributes);
            Vertices = new VertexAccess((UnsafeBlocks<TVertex>*)UnsafeUtility.AddressOf(ref data->Vertices));
            Indices = new IndexAccess((UnsafeBlocks<int>*)UnsafeUtility.AddressOf(ref data->Indices));
        }

        public MeshPartBuilder StartPart()
        {
            if (data->PartStarted)
                throw new InvalidOperationException("Complete previous part before start new one");
            return new MeshPartBuilder((SubMeshBuilder<TVertex>*)UnsafeUtility.AddressOf(ref this));
        }

        public void Dispose()
        {
            data->Dispose();
        }

        public void ToMesh(Mesh mesh, MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            if (mesh == null)
                mesh = new Mesh();
            var meshDataArray = Mesh.AllocateWritableMeshData(1);
            ToMeshData(meshDataArray[0], meshUpdateFlags);
            Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, mesh, meshUpdateFlags);
        }

        public void ToMeshData(Mesh.MeshData meshData, MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            meshData.SetVertexBufferParams(data->Vertices.Count, data->VertexAttributes);
            meshData.SetIndexBufferParams(data->Indices.Count, IndexFormat.UInt32);
            var vertexData = meshData.GetVertexData<TVertex>();
            var indexData = meshData.GetIndexData<int>();

            data->Vertices.CopyTo(vertexData.AsSpan());
            data->Indices.CopyTo(indexData.AsSpan());

            meshData.subMeshCount = 1;
            // Диапазон вершин — явно: конструктор SubMeshDescriptor его не заполняет, а вывести из индексов
            // Unity может только при валидации. Нули ломают потребителей дескриптора (BVH в UnifiedRayTracing).
            meshData.SetSubMesh(0, new SubMeshDescriptor(0, indexData.Length)
            {
                firstVertex = 0,
                vertexCount = vertexData.Length
            }, meshUpdateFlags);
        }

        public readonly struct VertexAccess
        {
            [NativeDisableUnsafePtrRestriction]
            private readonly UnsafeBlocks<TVertex>* vertices;

            public ref TVertex this[int index]
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => ref (*vertices)[index];
            }

            public int Count
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => vertices->Count;
            }

            internal VertexAccess(UnsafeBlocks<TVertex>* vertices)
            {
                this.vertices = vertices;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void ToSpan(Span<TVertex> vSpan)
            {
                if (vSpan.Length != Count)
                    throw new InvalidOperationException("Can't write vertices to span, length is different");
                vertices->CopyTo(vSpan);
            }
        }

        public struct IndexAccess
        {
            [NativeDisableUnsafePtrRestriction]
            private UnsafeBlocks<int>* indices;

            public ref int this[int index]
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => ref (*indices)[index];
            }

            public int Count
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => indices->Count;
            }

            internal IndexAccess(UnsafeBlocks<int>* indices)
            {
                this.indices = indices;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void ToSpan(Span<int> span, int indexOffset)
            {
                if (span.Length != Count)
                    throw new InvalidOperationException("Can't write vertices to span, length is different");
                indices->CopyTo(span);
                if (indexOffset == 0)
                    return;
                for (int i = 0; i < span.Length; i++)
                {
                    span[i] += indexOffset;
                }
            }
        }

        public struct MeshPartBuilder : IDisposable
        {
            private InternalData* data;
            public VertexBuilder Vertices;
            public IndexBuilder Indices;

            public MeshPartBuilder(SubMeshBuilder<TVertex>* builder)
            {
                data = builder->data;
                if (data->PartStarted)
                    throw new InvalidOperationException("Can't start new Part, complete previous one");
                Vertices = default;
                Indices = default;
                Vertices = new VertexBuilder(builder);
                Indices = new IndexBuilder(builder);
            }

            public void Complete()
            {
                data->PartStarted = false;
            }

            public void Dispose()
            {
                Complete();
            }

            public struct VertexBuilder
            {
                private UnsafeBlocks<TVertex>* vertices;

                public VertexBuilder(SubMeshBuilder<TVertex>* builder) : this()
                {
                    vertices = (UnsafeBlocks<TVertex>*)UnsafeUtility.AddressOf(ref builder->data->Vertices);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public ref TVertex Add()
                {
                    return ref (*vertices).Add(default);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Add(TVertex vertex)
                {
                    (*vertices).Add(vertex);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Add(Span<TVertex> vertices)
                {
                    for (int i = 0; i < vertices.Length; i++)
                    {
                        (*this.vertices).Add(vertices[i]);
                    }
                }
            }

            public readonly struct IndexBuilder
            {
                private readonly UnsafeBlocks<int>* indices;
                private readonly int indexOffset;

                public IndexBuilder(SubMeshBuilder<TVertex>* builder) : this()
                {
                    indices = (UnsafeBlocks<int>*)UnsafeUtility.AddressOf(ref builder->data->Indices);
                    indexOffset = builder->data->Vertices.Count;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Add(int index)
                {
                    (*indices).Add(index + indexOffset);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Add(Span<int> indicesToAdd)
                {
                    for (int i = 0; i < indicesToAdd.Length; i++)
                    {
                        (*indices).Add(indicesToAdd[i] + indexOffset);
                    }
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void AddQuad(int i0, int i1, int i2, int i3)
                {
                    (*indices).Add(i0 + indexOffset);
                    (*indices).Add(i1 + indexOffset);
                    (*indices).Add(i2 + indexOffset);
                    (*indices).Add(i0 + indexOffset);
                    (*indices).Add(i2 + indexOffset);
                    (*indices).Add(i3 + indexOffset);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void AddTriangle(int i0, int i1, int i2)
                {
                    (*indices).Add(i0 + indexOffset);
                    (*indices).Add(i1 + indexOffset);
                    (*indices).Add(i2 + indexOffset);
                }
            }
        }

        private struct InternalData : IDisposable
        {
            [NativeDisableUnsafePtrRestriction]
            private InternalData* ptrToSelfToDispose;
            private AllocatorManager.AllocatorHandle allocator;

            public UnsafeBlocks<TVertex> Vertices;
            public UnsafeBlocks<int> Indices;
            public bool PartStarted;
            public Bounds Bounds;
            [NativeDisableUnsafePtrRestriction]
            public VertexAttributes VertexAttributes;

            public InternalData(InternalData* ptrToSelfToDisposePtr, AllocatorManager.AllocatorHandle allocator,
                VertexAttributes vertexAttributes)
            {
                ptrToSelfToDispose = ptrToSelfToDisposePtr;
                this.allocator = allocator;
                VertexAttributes = vertexAttributes;
                Vertices = new UnsafeBlocks<TVertex>(allocator, 128);
                Indices = new UnsafeBlocks<int>(allocator, 256);
                PartStarted = false;
                Bounds = default;
            }

            public void Dispose()
            {
                Vertices.Dispose();
                Indices.Dispose();
                AllocatorManager.Free(allocator, ptrToSelfToDispose);
            }
        }
    }
}