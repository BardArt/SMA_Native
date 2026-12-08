using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.SoftBody
{
    [BurstCompile]
    public struct SoftBodyIntegrateJob : IJobParallelForTransform
    {
        [ReadOnly]
        public NativeArray<float4x4> anchorLocalToWorld;

        [ReadOnly]
        public NativeArray<float3> restLocalPos;

        public float smoothTime;

        public NativeArray<float3> worldVelocity;

        public float deltaTime;

        public void Execute(int index, TransformAccess transform)
        {
            float3 target = math.transform(anchorLocalToWorld[index], restLocalPos[index]);
            float3 current = transform.position;
            float3 vel = worldVelocity[index];

            if (!math.all(math.isfinite(vel)))
            {
                vel = float3.zero;
            }

            float3 next = SmoothDamp(current, target, ref vel, smoothTime, deltaTime);
            worldVelocity[index] = vel;
            transform.position = next;
        }

        private static float3 SmoothDamp(float3 current, float3 target, ref float3 currentVelocity, float smoothTime, float deltaTime)
        {
            if (math.isnan(smoothTime) || smoothTime < 0.0001f)
            {
                smoothTime = 0.0001f;
            }

            float omega = 2f / smoothTime;
            float x = omega * deltaTime;
            float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);

            float3 change = current - target;
            float3 originalTo = target;

            float3 temp = (currentVelocity + omega * change) * deltaTime;
            currentVelocity = (currentVelocity - omega * temp) * exp;
            float3 output = target + (change + temp) * exp;

            if (math.dot(originalTo - current, output - originalTo) > 0f)
            {
                output = originalTo;
                currentVelocity = (output - originalTo) / deltaTime;
            }

            return output;
        }
    }
}
