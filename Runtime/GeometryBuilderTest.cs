using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Abg.Procedural
{
    [RequireComponent(typeof(MeshFilter))]
    public class GeometryBuilderTest : MonoBehaviour
    {
        private Mesh generatedMesh;
        
        private void Start()
        {
            var meshDataArray = Mesh.AllocateWritableMeshData(1);
            try
            {
                new Job
                {
                    MeshData = meshDataArray[0]
                }.Run();

                generatedMesh = meshDataArray.ToMesh();
                generatedMesh.RecalculateBounds();
                GetComponent<MeshFilter>().sharedMesh = generatedMesh;
            }
            catch
            {
                meshDataArray.Dispose();
                throw;
            }
        }

        private void OnDestroy()
        {
            if (generatedMesh != null)
            {
                Destroy(generatedMesh);
                generatedMesh = null;
            }
        }

        [BurstCompile]
        private struct Job : IJob
        {
            public Mesh.MeshData MeshData;
            
            public void Execute()
            {
                using var builder = GeometryBuilder
                    .WithPosition()
                    .WithNormal()
                    .Create(Allocator.Temp);

                var v = builder.AddVertex();
                v.Position.Set(new float2(0,0));
                v.Normal.Set(new float3(0,0,1));

                v = builder.AddVertex();
                v.Position.Set(new float2(0,100));
                v.Normal.Set(new float3(0,0,1));
            
                v = builder.AddVertex();
                v.Position.Set(new float2(100,100));
                v.Normal.Set(new float3(0,0,1));
            
                v = builder.AddVertex();
                v.Position.Set(new float2(100,0));
                v.Normal.Set(new float3(0,0,1)); 
            
                builder.AddQuad(-4);
                
                builder.ToMeshData(MeshData);
            }
        }
    }
}