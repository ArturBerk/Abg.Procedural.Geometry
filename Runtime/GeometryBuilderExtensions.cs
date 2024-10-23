using UnityEngine;
using UnityEngine.Rendering;

namespace Abg.Procedural
{
    public static class GeometryBuilderExtensions
    {
        public static Mesh ToMesh(this GeometryBuilder geometryBuilder, Mesh targetMesh = null, 
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            if (targetMesh == null)
                targetMesh = new Mesh();
            else
                targetMesh.Clear();

            var meshDataArray = Mesh.AllocateWritableMeshData(1);
            try
            {
                geometryBuilder.ToMeshData(meshDataArray[0]);
                Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, targetMesh, meshUpdateFlags);
            }
            catch
            {
                meshDataArray.Dispose();
                throw;
            }

            return targetMesh;
        }
        
        public static Mesh ToMesh(this Mesh.MeshDataArray meshDataArray, Mesh targetMesh = null, 
            MeshUpdateFlags meshUpdateFlags = MeshUpdateFlags.Default)
        {
            if (targetMesh == null)
                targetMesh = new Mesh();
            else
                targetMesh.Clear();

            Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, targetMesh, meshUpdateFlags);

            return targetMesh;
        }
    }
}