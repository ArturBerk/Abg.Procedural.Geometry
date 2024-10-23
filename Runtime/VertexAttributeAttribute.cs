using System;
using UnityEngine.Rendering;

namespace Abg.Procedural
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class VertexAttributeAttribute : Attribute
    {
        public VertexAttribute Attribute;
        public VertexAttributeFormat Format = VertexAttributeFormat.Float32;
        public int Dimensions = 3;

        public VertexAttributeAttribute(VertexAttribute attribute)
        {
            Attribute = attribute;
        }

        public VertexAttributeAttribute(VertexAttribute attribute, int dimensions)
        {
            Attribute = attribute;
            Dimensions = dimensions;
        }

        public VertexAttributeDescriptor ToDescriptor()
        {
            return new VertexAttributeDescriptor(Attribute, Format, Dimensions);
        }
    }
}