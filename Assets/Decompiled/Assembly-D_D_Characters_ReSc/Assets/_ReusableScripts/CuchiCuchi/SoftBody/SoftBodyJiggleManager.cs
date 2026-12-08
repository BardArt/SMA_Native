using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.SoftBody
{
    public class SoftBodyJiggleManager : MonoBehaviour
    {
        public static bool ClaudeSoftBodyEnabled = false;
        public static bool ClaudeSoftBodyKill = false;
        public static bool ClaudeSoftBodyUseBurst = true;
        public static float DefaultSmoothTime = 0.06f;

        private static SoftBodyJiggleManager s_instance;

        private readonly List<SoftBodyJiggleDriver> m_drivers = new List<SoftBodyJiggleDriver>();
        private bool m_dirty;
        private bool m_built;

        private TransformAccessArray m_anchorAccess;
        private TransformAccessArray m_drivenAccess;
        private NativeArray<float3> m_restLocal;
        private NativeArray<float3> m_worldVel;
        private NativeArray<float4x4> m_anchorL2W;

        public static SoftBodyJiggleManager instance => s_instance;
        public int driverCount => m_drivers.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            s_instance = null;
        }

        private static void Bootstrap()
        {
            if (s_instance != null)
                return;

            GameObject go = new GameObject("ClaudeSoftBodyJiggleManager");
            DontDestroyOnLoad(go);
            s_instance = go.AddComponent<SoftBodyJiggleManager>();
        }

        public static SoftBodyJiggleDriver Register(Transform driven, Transform anchor, float smoothTime)
        {
            if (s_instance == null)
                Bootstrap();

            SoftBodyJiggleDriver driver = new SoftBodyJiggleDriver(driven, anchor, smoothTime);
            s_instance.m_drivers.Add(driver);
            s_instance.m_dirty = true;
            return driver;
        }

        public static void Unregister(SoftBodyJiggleDriver driver)
        {
            if (s_instance == null || driver == null)
                return;

            if (s_instance.m_drivers.Remove(driver))
            {
                s_instance.m_dirty = true;
            }
        }

        private void FixedUpdate()
        {
            if (ClaudeSoftBodyKill)
                return;

            CleanInvalid();
            int count = m_drivers.Count;
            if (count == 0)
                return;

            float dt = Time.fixedDeltaTime;
            if (ClaudeSoftBodyUseBurst)
            {
                ScheduleBurst(dt);
                return;
            }

            for (int i = 0; i < count; i++)
            {
                m_drivers[i].Integrate(dt);
            }
        }

        private void CleanInvalid()
        {
            for (int i = m_drivers.Count - 1; i >= 0; i--)
            {
                if (!m_drivers[i].IsValid())
                {
                    m_drivers.RemoveAt(i);
                    m_dirty = true;
                }
            }
        }

        private void ScheduleBurst(float dt)
        {
            EnsureArrays();
            if (!m_anchorAccess.isCreated || m_anchorAccess.length == 0)
                return;

            ReadAnchorMatrixJob readJob = new ReadAnchorMatrixJob
            {
                anchorLocalToWorld = m_anchorL2W
            };
            JobHandle readHandle = readJob.Schedule(m_anchorAccess);

            SoftBodyIntegrateJob integrateJob = new SoftBodyIntegrateJob
            {
                anchorLocalToWorld = m_anchorL2W,
                restLocalPos = m_restLocal,
                smoothTime = DefaultSmoothTime,
                worldVelocity = m_worldVel,
                deltaTime = dt
            };
            JobHandle integrateHandle = integrateJob.Schedule(m_drivenAccess, readHandle);
            integrateHandle.Complete();
        }

        private void EnsureArrays()
        {
            if (m_built && !m_dirty)
                return;

            DisposeArrays();

            int count = m_drivers.Count;
            Transform[] anchors = new Transform[count];
            Transform[] drivens = new Transform[count];

            m_restLocal = new NativeArray<float3>(count, Allocator.Persistent);
            m_worldVel = new NativeArray<float3>(count, Allocator.Persistent);
            m_anchorL2W = new NativeArray<float4x4>(count, Allocator.Persistent);

            for (int i = 0; i < count; i++)
            {
                SoftBodyJiggleDriver d = m_drivers[i];
                anchors[i] = d.anchor;
                drivens[i] = d.driven;
                m_restLocal[i] = d.restLocalPos;
            }

            m_anchorAccess = new TransformAccessArray(anchors);
            m_drivenAccess = new TransformAccessArray(drivens);
            m_dirty = false;
            m_built = true;
        }

        private void DisposeArrays()
        {
            if (m_anchorAccess.isCreated)
                m_anchorAccess.Dispose();
            if (m_drivenAccess.isCreated)
                m_drivenAccess.Dispose();
            if (m_restLocal.IsCreated)
                m_restLocal.Dispose();
            if (m_worldVel.IsCreated)
                m_worldVel.Dispose();
            if (m_anchorL2W.IsCreated)
                m_anchorL2W.Dispose();

            m_built = false;
        }

        private void OnDestroy()
        {
            DisposeArrays();
            if (s_instance == this)
                s_instance = null;
        }
    }
}
