using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Abg.Procedural
{
    public struct GeometryVertexVectorAttribute
    {
        internal GeometryVertexAttribute attr;

        internal GeometryVertexVectorAttribute(GeometryVertexAttribute a)
        {
            attr = a;
        }

        public void Set(float value)
        {
            attr.Set(value);
        }

        public void Set(float x, float y)
        {
            attr.Set(new float2(x, y));
        }

        public void Set(float2 value)
        {
            attr.Set(value);
        }

        public void Set(float x, float y, float z)
        {
            attr.Set(new float3(x, y, z));
        }

        public void Set(float3 value)
        {
            attr.Set(value);
        }

        public void Set(float x, float y, float z, float w)
        {
            attr.Set(new float4(x, y, z, w));
        }

        public void Set(float4 value)
        {
            attr.Set(value);
        }
    }
}