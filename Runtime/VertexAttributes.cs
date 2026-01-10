using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Rendering;

namespace Abg.Procedural
{
    public struct VertexAttributes : IDisposable
    {
        private UnsafeList<VertexAttributeDescriptor> attributeDescriptors;

        public static VertexAttributes FromVertex<T>(AllocatorManager.AllocatorHandle allocatorHandle)
            where T : unmanaged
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

            var staticAttributes = new UnsafeList<VertexAttributeDescriptor>(attrs.Count, allocatorHandle.ToAllocator);
            for (var index = 0; index < attrs.Count; index++)
            {
                var vertexAttributeDescriptor = attrs[index];
                staticAttributes[index] = vertexAttributeDescriptor;
            }

            return new VertexAttributes
            {
                attributeDescriptors = staticAttributes
            };
        }

        public static VertexAttributes WithPosition(AllocatorManager.AllocatorHandle allocatorHandle, int dimension = 3,
            VertexAttributeFormat format = VertexAttributeFormat.Float32, int stream = 0)
        {
            var tempWithPosition = new VertexAttributes
            {
                attributeDescriptors = new UnsafeList<VertexAttributeDescriptor>(2, allocatorHandle)
            };
            tempWithPosition.attributeDescriptors.Add(new VertexAttributeDescriptor(VertexAttribute.Position, format,
                dimension, stream));
            return tempWithPosition;
        }

        public static VertexAttributes TempWithPosition(int dimension = 3,
            VertexAttributeFormat format = VertexAttributeFormat.Float32, int stream = 0)
        {
            return WithPosition(Allocator.Temp, dimension, format, stream);
        }

        public VertexAttributes WithNormal(int dimension = 3,
            VertexAttributeFormat format = VertexAttributeFormat.Float32, int stream = 0)
        {
            attributeDescriptors.Add(new VertexAttributeDescriptor(VertexAttribute.Normal, format, dimension, stream));
            return this;
        }

        public VertexAttributes WithTangent(int dimension = 4,
            VertexAttributeFormat format = VertexAttributeFormat.Float32, int stream = 0)
        {
            attributeDescriptors.Add(new VertexAttributeDescriptor(VertexAttribute.Tangent, format, dimension, stream));
            return this;
        }

        public VertexAttributes WithTexCoord0(int dimension = 2,
            VertexAttributeFormat format = VertexAttributeFormat.Float32, int stream = 0)
        {
            attributeDescriptors.Add(
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0, format, dimension, stream));
            return this;
        }

        public VertexAttributes WithTexCoord1(int dimension = 2,
            VertexAttributeFormat format = VertexAttributeFormat.Float32, int stream = 0)
        {
            attributeDescriptors.Add(
                new VertexAttributeDescriptor(VertexAttribute.TexCoord1, format, dimension, stream));
            return this;
        }

        public VertexAttributes WithColor(int dimension = 4,
            VertexAttributeFormat format = VertexAttributeFormat.UNorm8, int stream = 0)
        {
            attributeDescriptors.Add(new VertexAttributeDescriptor(VertexAttribute.Color, format, dimension, stream));
            return this;
        }

        public VertexAttributes WithAttribute(VertexAttribute a, int dimension = 3,
            VertexAttributeFormat format = VertexAttributeFormat.Float32, int stream = 0)
        {
            attributeDescriptors.Add(new VertexAttributeDescriptor(a, format, dimension, stream));
            return this;
        }

        public void Dispose()
        {
            attributeDescriptors.Dispose();
        }

        public static unsafe implicit operator NativeArray<VertexAttributeDescriptor>(VertexAttributes a)
        {
            var arr = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<VertexAttributeDescriptor>(
                a.attributeDescriptors.Ptr, a.attributeDescriptors.Length, Allocator.None);
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            NativeArrayUnsafeUtility.SetAtomicSafetyHandle(ref arr, AtomicSafetyHandle.GetTempMemoryHandle());
#endif
            return arr;
        }
    }
}