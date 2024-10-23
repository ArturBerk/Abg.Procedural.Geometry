using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

namespace Abg.Procedural
{
    public unsafe struct NativeMeshBuilder<T> : IDisposable where T : unmanaged
    {
        private static NativeArray<VertexAttributeDescriptor> staticAttributes;

        private UnsafeList<T> vertices;
        private UnsafeList<int> indices;

        private int indexOffset;

        public int VertexCount => vertices.Length;
        public int IndexCount => indices.Length;

        public ref T Vertex(int index) => ref vertices.ElementAt(index);
        public ref int Index(int index) => ref indices.ElementAt(index);

        public static NativeArray<VertexAttributeDescriptor> Attributes
        {
            get
            {
                if (!staticAttributes.IsCreated) Init();
                return staticAttributes;
            }
        }

        private NativeArray<VertexAttributeDescriptor> attributes;

        public static void Init()
        {
            var type = typeof(T);
            var attrs = new List<VertexAttributeDescriptor>();
            foreach (var fieldInfo in type.GetFields(BindingFlags.Instance | BindingFlags.Public |
                                                     BindingFlags.NonPublic))
            {
                var c = fieldInfo.GetCustomAttribute<VertexAttributeAttribute>();
                if (c == null)
                {
                    throw new ArgumentException(
                        $"All fields of vertex struct \"{type.FullName}\" must define VertexAttributeAttribute");
                }

                attrs.Add(c.ToDescriptor());
            }

            staticAttributes = new NativeArray<VertexAttributeDescriptor>(attrs.Count, Allocator.Domain);
            for (var index = 0; index < attrs.Count; index++)
            {
                var vertexAttributeDescriptor = attrs[index];
                staticAttributes[index] = vertexAttributeDescriptor;
            }
        }

        public NativeMeshBuilder(int initialVerticesCapacity, int initialIndicesCapacity,
            AllocatorManager.AllocatorHandle allocator)
        {
            vertices = new UnsafeList<T>(initialVerticesCapacity, allocator);
            indices = new UnsafeList<int>(initialIndicesCapacity, allocator);
            indexOffset = 0;
            attributes = CollectionHelper.CreateNativeArray(Attributes, allocator);
        }

        public NativeMeshBuilder(AllocatorManager.AllocatorHandle allocator)
        {
            vertices = new UnsafeList<T>(1024, allocator);
            indices = new UnsafeList<int>(1024, allocator);
            indexOffset = 0;
            attributes = CollectionHelper.CreateNativeArray(Attributes, allocator);
        }

        public NativeMeshBuilder(AllocatorManager.AllocatorHandle allocator,
            NativeArray<VertexAttributeDescriptor> attributes)
        {
            vertices = new UnsafeList<T>(1024, allocator);
            indices = new UnsafeList<int>(1024, allocator);
            indexOffset = 0;
            this.attributes = CollectionHelper.CreateNativeArray(attributes, allocator);
        }

        public NativeMeshBuilder(int initialVerticesCapacity, int initialIndicesCapacity,
            AllocatorManager.AllocatorHandle allocator, NativeArray<VertexAttributeDescriptor> attributes)
        {
            vertices = new UnsafeList<T>(initialVerticesCapacity, allocator);
            indices = new UnsafeList<int>(initialIndicesCapacity, allocator);
            indexOffset = 0;
            this.attributes = CollectionHelper.CreateNativeArray(attributes, allocator);
        }

        public bool IsCreated => vertices.IsCreated;

        public void Clear()
        {
            vertices.Clear();
            indices.Clear();
            indexOffset = 0;
        }

        public void ClearIndices()
        {
            indices.Clear();
            indexOffset = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddVertex(T vertex)
        {
            vertices.Add(vertex);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddVertices(NativeArray<T> vertices)
        {
            this.vertices.AddRange(vertices.GetUnsafePtr(), vertices.Length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddVertex(ref T vertex)
        {
            vertices.Add(vertex);
        }

        public void AddTriangle(T v0, T v1, T v2)
        {
            indexOffset = vertices.Length;

            var index = vertices.Length;
            vertices.Resize(vertices.Length + 3, NativeArrayOptions.UninitializedMemory);
            vertices[index] = v0;
            vertices[index + 1] = v1;
            vertices[index + 2] = v2;

            index = indices.Length;
            indices.Resize(indices.Length + 3, NativeArrayOptions.UninitializedMemory);
            indices[index] = indexOffset;
            indices[index + 1] = indexOffset + 1;
            indices[index + 2] = indexOffset + 2;

            indexOffset = vertices.Length;
        }

        public void AddTriangle(ref T v0, ref T v1, ref T v2)
        {
            indexOffset = vertices.Length;

            var index = vertices.Length;
            vertices.Resize(vertices.Length + 3, NativeArrayOptions.UninitializedMemory);
            vertices[index] = v0;
            vertices[index + 1] = v1;
            vertices[index + 2] = v2;

            index = indices.Length;
            indices.Resize(indices.Length + 3, NativeArrayOptions.UninitializedMemory);
            indices[index] = indexOffset;
            indices[index + 1] = indexOffset + 1;
            indices[index + 2] = indexOffset + 2;

            indexOffset = vertices.Length;
        }

        public void AddQuad(T v0, T v1, T v2, T v3)
        {
            indexOffset = vertices.Length;

            var index = vertices.Length;
            vertices.Resize(vertices.Length + 4, NativeArrayOptions.UninitializedMemory);
            vertices[index] = v0;
            vertices[index + 1] = v1;
            vertices[index + 2] = v2;
            vertices[index + 3] = v3;

            index = indices.Length;
            indices.Resize(indices.Length + 6, NativeArrayOptions.UninitializedMemory);
            indices[index] = indexOffset;
            indices[index + 1] = indexOffset + 1;
            indices[index + 2] = indexOffset + 2;
            indices[index + 3] = indexOffset;
            indices[index + 4] = indexOffset + 2;
            indices[index + 5] = indexOffset + 3;

            indexOffset = vertices.Length;
        }

        public void AddQuad(ref T v0, ref T v1, ref T v2, ref T v3)
        {
            indexOffset = vertices.Length;

            var index = vertices.Length;
            vertices.Resize(vertices.Length + 4, NativeArrayOptions.UninitializedMemory);
            vertices[index] = v0;
            vertices[index + 1] = v1;
            vertices[index + 2] = v2;
            vertices[index + 3] = v3;

            index = indices.Length;
            indices.Resize(indices.Length + 6, NativeArrayOptions.UninitializedMemory);
            indices[index] = indexOffset;
            indices[index + 1] = indexOffset + 1;
            indices[index + 2] = indexOffset + 2;
            indices[index + 3] = indexOffset;
            indices[index + 4] = indexOffset + 2;
            indices[index + 5] = indexOffset + 3;

            indexOffset = vertices.Length;
        }

        public void AddIndex(int i)
        {
            var index = indices.Length;
            indices.Resize(indices.Length + 1, NativeArrayOptions.UninitializedMemory);
            indices[index] = indexOffset + i;
        }

        public void AddTriangleIndices(int i0, int i1, int i2)
        {
            var index = indices.Length;
            indices.Resize(indices.Length + 3, NativeArrayOptions.UninitializedMemory);
            indices[index] = indexOffset + i0;
            indices[index + 1] = indexOffset + i1;
            indices[index + 2] = indexOffset + i2;
        }

        public void AddQuadIndices(int i0, int i1, int i2, int i3)
        {
            var index = indices.Length;
            indices.Resize(indices.Length + 6, NativeArrayOptions.UninitializedMemory);
            indices[index] = indexOffset + i0;
            indices[index + 1] = indexOffset + i1;
            indices[index + 2] = indexOffset + i2;
            indices[index + 3] = indexOffset + i0;
            indices[index + 4] = indexOffset + i2;
            indices[index + 5] = indexOffset + i3;
        }

        public void AddIndices(NativeArray<int> newIndices)
        {
            if (indexOffset == 0)
            {
                indices.AddRange(newIndices.GetUnsafePtr(), newIndices.Length);
                return;
            }

            var index = indices.Length;
            indices.Resize(indices.Length + newIndices.Length, NativeArrayOptions.UninitializedMemory);
            for (int i = 0; i < newIndices.Length; i++)
            {
                indices[index + i] = indexOffset + newIndices[i];
            }
        }

        public void AddIndices(UnsafeArray<int> newIndices)
        {
            if (indexOffset == 0)
            {
                indices.AddRange(newIndices.Elements, newIndices.Length);
                return;
            }

            var index = indices.Length;
            indices.Resize(indices.Length + newIndices.Length, NativeArrayOptions.UninitializedMemory);
            for (int i = 0; i < newIndices.Length; i++)
            {
                indices[index + i] = indexOffset + newIndices[i];
            }
        }

        public void AddIndices(int[] newIndices)
        {
            var index = indices.Length;
            indices.Resize(indices.Length + newIndices.Length, NativeArrayOptions.UninitializedMemory);
            for (int i = 0; i < newIndices.Length; i++)
            {
                indices[index + i] = indexOffset + newIndices[i];
            }
        }

        public void EndPart()
        {
            indexOffset = vertices.Length;
        }

        public void MoveIndexOffset(int offset)
        {
            indexOffset += offset;
        }

        public Mesh ToMeshAndClear(Mesh meshData = null, bool updateBounds = true,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.DontNotifyMeshUsers
                                              | MeshUpdateFlags.DontRecalculateBounds
                                              | MeshUpdateFlags.DontValidateIndices, bool packIndices = false)
        {
            var result = ToMesh(meshData, updateBounds, meshUpdateFlags, packIndices);
            Clear();
            return result;
        }

        public Mesh ToMesh(Mesh mesh = null, bool updateBounds = true,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.DontNotifyMeshUsers
                                              | MeshUpdateFlags.DontRecalculateBounds
                                              | MeshUpdateFlags.DontValidateIndices, bool packIndices = false)
        {
            if (mesh == null) mesh = new Mesh();
            if (updateBounds)
                meshUpdateFlags = meshUpdateFlags & ~MeshUpdateFlags.DontRecalculateBounds;

            mesh.SetVertexBufferParams(vertices.Length, attributes);
            var tempVertices =
                NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>(vertices.Ptr, vertices.Length,
                    Allocator.Temp);
// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             NativeArrayUnsafeUtility.SetAtomicSafetyHandle(ref tempVertices, AtomicSafetyHandle.GetTempMemoryHandle());
// #endif
            mesh.SetVertexBufferData(tempVertices, 0, 0, vertices.Length);

            if (packIndices && indices.Length < ushort.MaxValue)
            {
                mesh.SetIndexBufferParams(indices.Length, IndexFormat.UInt16);
                var tempIndices = new NativeArray<ushort>(indices.Length, Allocator.Temp);
                for (int i = 0; i < tempIndices.Length; i++)
                {
                    tempIndices[i] = (ushort)indices[i];
                }

                mesh.SetIndexBufferData(tempIndices, 0, 0, tempIndices.Length, meshUpdateFlags);
            }
            else
            {
                mesh.SetIndexBufferParams(indices.Length, IndexFormat.UInt32);
                var tempIndices =
                    NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(indices.Ptr, indices.Length,
                        Allocator.Temp);
// #if ENABLE_UNITY_COLLECTIONS_CHECKS
//             NativeArrayUnsafeUtility.SetAtomicSafetyHandle(ref tempIndices, AtomicSafetyHandle.GetTempMemoryHandle());
// #endif
                mesh.SetIndexBufferData(tempIndices, 0, 0, tempIndices.Length, meshUpdateFlags);
            }

            mesh.subMeshCount = 1;
            mesh.SetSubMesh(0, new SubMeshDescriptor(0, indices.Length), meshUpdateFlags);

            if (updateBounds)
                mesh.RecalculateBounds();

            return mesh;
        }

        public void Dispose()
        {
            vertices.Dispose();
            indices.Dispose();
            attributes.Dispose();
        }

        public void ToMeshData(Mesh.MeshData meshData,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.DontNotifyMeshUsers
                                              | MeshUpdateFlags.DontRecalculateBounds
                                              | MeshUpdateFlags.DontValidateIndices, bool packIndices = false)
        {
            meshData.SetVertexBufferParams(vertices.Length, attributes);
            var vertexData = meshData.GetVertexData<T>();
            UnsafeUtility.MemCpy(vertexData.GetUnsafePtr(), vertices.Ptr, vertices.Length * UnsafeUtility.SizeOf<T>());
            if (packIndices && indices.Length < ushort.MaxValue)
            {
                meshData.SetIndexBufferParams(indices.Length, IndexFormat.UInt16);
                var indexData = meshData.GetIndexData<ushort>();
                for (int i = 0; i < indexData.Length; i++)
                {
                    indexData[i] = (ushort)indices[i];
                }
            }
            else
            {
                meshData.SetIndexBufferParams(indices.Length, IndexFormat.UInt32);
                var indexData = meshData.GetIndexData<int>();
                UnsafeUtility.MemCpy(indexData.GetUnsafePtr(), indices.Ptr,
                    indices.Length * UnsafeUtility.SizeOf<int>());
            }

            meshData.subMeshCount = 1;
            meshData.SetSubMesh(0, new SubMeshDescriptor(0, indices.Length, MeshTopology.Triangles), meshUpdateFlags);
        }
    }
}