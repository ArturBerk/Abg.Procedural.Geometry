using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;

namespace Abg.Procedural
{
    public struct GeometryVertexColorAttribute
    {
        internal GeometryVertexAttribute attr;

        internal GeometryVertexColorAttribute(GeometryVertexAttribute a)
        {
            attr = a;
        }
        
        public void Set(Color value)
        {
            attr.Set(UnsafeUtility.As<Color, float4>(ref value));
        }
        
        public void Set(Color32 value)
        {
            attr.Set(value);
        }
        
        public void Set(float value)
        {
            attr.Set(value);
        }
        
        public void Set(float2 value)
        {
            attr.Set(value);
        }

        public void Set(float3 value)
        {
            attr.Set(value);
        }

        public void Set(float4 value)
        {
            attr.Set(value);
        }
    }
}