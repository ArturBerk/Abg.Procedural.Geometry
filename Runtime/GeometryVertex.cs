using Unity.Collections.LowLevel.Unsafe;

namespace Abg.Procedural
{
    public struct GeometryVertex
    {
        public GeometryVertexVectorAttribute Position;
        public GeometryVertexVectorAttribute Normal;
        public GeometryVertexVectorAttribute Tangent;
        public GeometryVertexVectorAttribute TexCoord0;
        public GeometryVertexVectorAttribute TexCoord1;
        public GeometryVertexColorAttribute Color;

        // internal GeometryVertex(
        //     GeometryVertexAttribute position,
        //     GeometryVertexAttribute normal,
        //     GeometryVertexAttribute tangent,
        //     GeometryVertexAttribute texCoord0,
        //     GeometryVertexAttribute texCoord1,
        //     GeometryVertexAttribute color
        // )
        // {
        //     Position = UnsafeUtility.As<GeometryVertexAttribute, GeometryVertexVectorAttribute>(ref position);
        //     Normal = UnsafeUtility.As<GeometryVertexAttribute, GeometryVertexVectorAttribute>(ref normal);
        //     Tangent = UnsafeUtility.As<GeometryVertexAttribute, GeometryVertexVectorAttribute>(ref tangent);
        //     TexCoord0 = UnsafeUtility.As<GeometryVertexAttribute, GeometryVertexVectorAttribute>(ref texCoord0);
        //     TexCoord1 = UnsafeUtility.As<GeometryVertexAttribute, GeometryVertexVectorAttribute>(ref texCoord1);
        //     Color = UnsafeUtility.As<GeometryVertexAttribute, GeometryVertexColorAttribute>(ref color);
        // }
    }
}