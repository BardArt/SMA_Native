using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.SoftBody
{
    [BurstCompile]
    public struct ReadAnchorMatrixJob : IJobParallelForTransform
    {
        [WriteOnly]
        public NativeArray<float4x4> anchorLocalToWorld;

        public void Execute(int index, TransformAccess transform)
        {
            anchorLocalToWorld[index] = transform.localToWorldMatrix;
        }
    }
}
