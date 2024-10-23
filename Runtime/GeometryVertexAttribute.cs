using UnityEngine;

namespace Abg.Procedural
{
    public enum GeometryVertexAttributeFormat
    {
        Float,
        Half,
        UNorm
    }

    internal unsafe struct GeometryVertexAttribute
    {
        public void* data;
        public uint size;
        public GeometryVertexAttributeFormat format;

        public GeometryVertexAttribute(void* data, uint size, GeometryVertexAttributeFormat format)
        {
            this.data = data;
            this.size = size;
            this.format = format;
        }
    }
}