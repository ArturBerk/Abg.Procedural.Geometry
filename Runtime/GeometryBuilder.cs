using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

namespace Abg.Procedural
{
    public unsafe struct GeometryBuilder : IDisposable
    {
        private UnsafeList<byte> data;
        private UnsafeList<int> indices;
        private UnsafeList<ushort> indicesShort;

        private int vertexLength;
        private int vertexCount;
        private int indexCount;

        private VertexAttributeDefBag vertexAttributeDefs;

        private struct VertexAttributeDefBag
        {
            public VertexAttributeDef Position;
            public VertexAttributeDef Normal;
            public VertexAttributeDef Tangent;
            public VertexAttributeDef Color;
            public VertexAttributeDef TexCoord0;
            public VertexAttributeDef TexCoord1;

            public int Length => 6;

            public VertexAttributeDef this[int index]
            {
                get
                {
                    switch (index)
                    {
                        case 0:
                            return Position;
                        case 1:
                            return Normal;
                        case 2:
                            return Tangent;
                        case 3:
                            return Color;
                        case 4:
                            return TexCoord0;
                        case 5:
                            return TexCoord1;
                        default:
                            throw new IndexOutOfRangeException();
                    }
                }
            }
        }

        private readonly struct VertexAttributeDef
        {
            public readonly uint ElementCount;
            public readonly VertexAttribute Attribute;
            public readonly GeometryVertexAttributeFormat Format;
            public readonly int Length;

            public VertexAttributeDef(VertexAttribute attribute, uint elementCount,
                GeometryVertexAttributeFormat format, int length)
            {
                Attribute = attribute;
                ElementCount = elementCount;
                Format = format;
                Length = length;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public GeometryVertexAttribute CreateGeometryVertexAttributeAndOffsetDataPtr()
            {
                GeometryVertexAttribute a = default;
                a.size = ElementCount;
                a.format = Format;
                return a;
            }
            
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void CreateGeometryVertexAttributeAndOffsetDataPtr(ref byte* data, ref GeometryVertexAttribute a)
            {
                if (ElementCount == 0)
                {
                    a = default;
                    return;
                }

                a.data = data;
                a.size = ElementCount;
                a.format = Format;
                data += Length;
            }
        }

        private GeometryBuilder(AllocatorManager.AllocatorHandle allocator, VertexAttributeDefBag vertexAttributeDefs, 
            int verticesCapacity = 1024, int indicesCapacity = 1024)
        {
            indices = default;
            vertexCount = 0;
            indexCount = 0;
            this.vertexAttributeDefs = vertexAttributeDefs;
            vertexLength = 0;
            for (int i = 0; i < vertexAttributeDefs.Length; i++)
            {
                vertexLength += vertexAttributeDefs[i].Length;
            }
            data = new UnsafeList<byte>(verticesCapacity * vertexLength, allocator, NativeArrayOptions.ClearMemory);
            indicesShort = new UnsafeList<ushort>(indicesCapacity, allocator);
            
            geometryVertex.Position = new GeometryVertexVectorAttribute(
                vertexAttributeDefs.Position.CreateGeometryVertexAttributeAndOffsetDataPtr());
            geometryVertex.Normal = new GeometryVertexVectorAttribute(
                vertexAttributeDefs.Normal.CreateGeometryVertexAttributeAndOffsetDataPtr());
            geometryVertex.Tangent = new GeometryVertexVectorAttribute(
                vertexAttributeDefs.Tangent.CreateGeometryVertexAttributeAndOffsetDataPtr());
            geometryVertex.TexCoord0 = new GeometryVertexVectorAttribute(
                vertexAttributeDefs.TexCoord0.CreateGeometryVertexAttributeAndOffsetDataPtr());
            geometryVertex.TexCoord1 = new GeometryVertexVectorAttribute(
                vertexAttributeDefs.TexCoord1.CreateGeometryVertexAttributeAndOffsetDataPtr());
            geometryVertex.Color = new GeometryVertexColorAttribute(
                vertexAttributeDefs.Color.CreateGeometryVertexAttributeAndOffsetDataPtr());
        }

        private GeometryVertex geometryVertex;
        
        public GeometryVertex AddVertex()
        {
            var newLength = data.Length + vertexLength;
            if (newLength > data.Capacity)
            {
                data.Resize(newLength, NativeArrayOptions.ClearMemory);
            }

            data.Length = newLength;
            var ptr = data.Ptr + data.Length - vertexLength;
            ++vertexCount;
            //var fData = new Span<float>((float*)data.Ptr, data.Length / sizeof(float));

            var geometryVertex = this.geometryVertex;
            geometryVertex.Position.attr.data = ptr;
            ptr += vertexAttributeDefs.Position.Length;
            
            geometryVertex.Normal.attr.data = ptr;
            ptr += vertexAttributeDefs.Normal.Length;
            
            geometryVertex.Tangent.attr.data = ptr;
            ptr += vertexAttributeDefs.Tangent.Length;
            
            geometryVertex.Color.attr.data = ptr;
            ptr += vertexAttributeDefs.Color.Length;
            
            geometryVertex.TexCoord0.attr.data = ptr;
            ptr += vertexAttributeDefs.TexCoord0.Length;
            
            geometryVertex.TexCoord1.attr.data = ptr;
            return geometryVertex;
        }

        public void AddQuad(int startIndex)
        {
            if (startIndex < 0)
                startIndex -= 3;

            AddIndex(startIndex);
            AddIndex(startIndex + 1);
            AddIndex(startIndex + 2);
            AddIndex(startIndex);
            AddIndex(startIndex + 2);
            AddIndex(startIndex + 3);
        }

        public void AddQuad(int i0, int i1, int i2, int i3)
        {
            AddIndex(i0);
            AddIndex(i1);
            AddIndex(i2);
            AddIndex(i0);
            AddIndex(i2);
            AddIndex(i3);
        }

        public void AddTriangle(int startIndex)
        {
            if (startIndex < 0)
                startIndex -= 2;

            AddIndex(startIndex);
            AddIndex(startIndex + 1);
            AddIndex(startIndex + 2);
        }

        public void AddTriangle(int i0, int i1, int i2)
        {
            AddIndex(i0);
            AddIndex(i1);
            AddIndex(i2);
        }

        public void AddIndex(int index)
        {
            if (index < 0)
                index = vertexCount + index;
            if (indices.IsCreated)
            {
                indices.Add(index);
            }
            else if (index > ushort.MaxValue)
            {
                indices = new UnsafeList<int>(indexCount + 1024, data.Allocator);
                indices.Length = indicesShort.Length;
                for (int i = 0; i < indicesShort.Length; i++)
                {
                    indices[i] = indicesShort[i];
                }

                indicesShort.Dispose();
                indicesShort = default;

                indices.Add(index);
            }
            else
            {
                indicesShort.Add((ushort)index);
            }

            ++indexCount;
        }

        public void ToMeshData(Mesh.MeshData meshData,
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            Span<VertexAttributeDescriptor> attributesSpan = stackalloc VertexAttributeDescriptor[16];
            var attributesCount = 0;

            for (int i = 0; i < vertexAttributeDefs.Length; i++)
            {
                var vertexAttributeDef = vertexAttributeDefs[i];
                if (vertexAttributeDef.ElementCount <= 0)
                    continue;
                attributesSpan[attributesCount] = (new VertexAttributeDescriptor(
                    attribute: vertexAttributeDef.Attribute,
                    dimension: (int)vertexAttributeDef.ElementCount, format: Format(vertexAttributeDef.Format)));
                ++attributesCount;
            }

            var attributes = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray(
                attributesSpan.Slice(0, attributesCount), Allocator.None);
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            NativeArrayUnsafeUtility.SetAtomicSafetyHandle(ref attributes,
                AtomicSafetyHandle.GetTempUnsafePtrSliceHandle());
#endif

            meshData.SetVertexBufferParams(vertexCount, attributes);
            var vertexData = meshData.GetVertexData<byte>();
            UnsafeUtility.MemCpy(vertexData.GetUnsafePtr(), data.Ptr, data.Length);

            meshData.SetIndexBufferParams(indexCount, indices.IsCreated ? IndexFormat.UInt32 : IndexFormat.UInt16);
            if (indices.IsCreated)
            {
                var indexData = meshData.GetIndexData<int>();
                UnsafeUtility.MemCpy(indexData.GetUnsafePtr(), indices.Ptr, indices.Length * sizeof(int));
            }
            else
            {
                var indexData = meshData.GetIndexData<ushort>();
                UnsafeUtility.MemCpy(indexData.GetUnsafePtr(), indicesShort.Ptr, indicesShort.Length * sizeof(ushort));
            }

            meshData.subMeshCount = 1;
            // Диапазон вершин — явно: конструктор SubMeshDescriptor его не заполняет, а вывести из индексов
            // Unity может только при валидации. Нули ломают потребителей дескриптора (BVH в UnifiedRayTracing).
            meshData.SetSubMesh(0, new SubMeshDescriptor(0, indexCount)
            {
                firstVertex = 0,
                vertexCount = vertexCount
            }, meshUpdateFlags);
        }

        public static GeometryBuilderBuilder WithPosition(uint size = 3,
            GeometryVertexAttributeFormat format = GeometryVertexAttributeFormat.Float) =>
            GeometryBuilderBuilder.WithPosition(size, format);

        private static int FormatLength(GeometryVertexAttributeFormat format)
        {
            return format switch
            {
                GeometryVertexAttributeFormat.Float => 4,
                GeometryVertexAttributeFormat.Half => 2,
                GeometryVertexAttributeFormat.UNorm => 1,
                _ => throw new Exception()
            };
        }

        private static VertexAttributeFormat Format(GeometryVertexAttributeFormat format)
        {
            return format switch
            {
                GeometryVertexAttributeFormat.Float => VertexAttributeFormat.Float32,
                GeometryVertexAttributeFormat.Half => VertexAttributeFormat.Float16,
                GeometryVertexAttributeFormat.UNorm => VertexAttributeFormat.UNorm8,
                _ => throw new Exception()
            };
        }

        public void Dispose()
        {
            data.Dispose();
            if (indices.IsCreated)
                indices.Dispose();
            if (indicesShort.IsCreated)
                indicesShort.Dispose();
        }

        public struct GeometryBuilderBuilder
        {
            private VertexAttributeDefBag vertexAttributeDefs;

            public static GeometryBuilderBuilder WithPosition(uint size = 3,
                GeometryVertexAttributeFormat format = GeometryVertexAttributeFormat.Float)
            {
                var result = new GeometryBuilderBuilder();
                result.vertexAttributeDefs.Position = new VertexAttributeDef(VertexAttribute.Position, size, format,
                    FormatLength(format) * (int)size);
                return result;
            }

            public GeometryBuilderBuilder WithNormal(uint size = 3,
                GeometryVertexAttributeFormat format = GeometryVertexAttributeFormat.Float)
            {
                vertexAttributeDefs.Normal = new VertexAttributeDef(VertexAttribute.Normal, size, format,
                    FormatLength(format) * (int)size);
                return this;
            }

            public GeometryBuilderBuilder WithTangent(uint size = 4,
                GeometryVertexAttributeFormat format = GeometryVertexAttributeFormat.Float)
            {
                vertexAttributeDefs.Tangent = new VertexAttributeDef(VertexAttribute.Tangent, size, format,
                    FormatLength(format) * (int)size);
                return this;
            }

            public GeometryBuilderBuilder WithTextCoord0(uint size = 2,
                GeometryVertexAttributeFormat format = GeometryVertexAttributeFormat.Float)
            {
                vertexAttributeDefs.TexCoord0 = new VertexAttributeDef(VertexAttribute.TexCoord0, size, format,
                    FormatLength(format) * (int)size);
                return this;
            }

            public GeometryBuilderBuilder WithTextureCoordinates1(uint size = 2,
                GeometryVertexAttributeFormat format = GeometryVertexAttributeFormat.Float)
            {
                vertexAttributeDefs.TexCoord1 = new VertexAttributeDef(VertexAttribute.TexCoord1, size, format,
                    FormatLength(format) * (int)size);
                return this;
            }

            public GeometryBuilderBuilder WithColor(uint size = 4,
                GeometryVertexAttributeFormat format = GeometryVertexAttributeFormat.UNorm)
            {
                vertexAttributeDefs.Color = new VertexAttributeDef(VertexAttribute.Color, size, format,
                    FormatLength(format) * (int)size);
                return this;
            }

            public GeometryBuilder Create(AllocatorManager.AllocatorHandle allocatorHandle, 
                int verticesCapacity = 1024, int indicesCapacity = 1024)
            {
                return new GeometryBuilder(allocatorHandle, vertexAttributeDefs, verticesCapacity, indicesCapacity);
            }
        }
    }
}