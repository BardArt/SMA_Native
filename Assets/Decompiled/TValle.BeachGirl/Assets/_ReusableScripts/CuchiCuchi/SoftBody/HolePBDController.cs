using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.SoftBody
{
    public class HolePBDController : MonoBehaviour
    {
        public const int KindBoca = 0;
        public const int KindAnus = 1;
        public const int KindVag = 2;

        public static bool ClaudeHolePBDBoca = false;
        public static bool ClaudeHolePBDAnus = false;
        public static bool ClaudeHolePBDVag = false;
        public static bool ClaudeHolePBDKill = false;
        public static float SmoothTime = 0.05f;
        public static float MaxPush = 0.05f;
        public static float PushScale = 1f;
        public static float Softness = 0f;
        public static bool WallsAsTriggers = true;
        public static bool ClaudeNeutralizeAdmins = true;
        public static bool SleepIdleCavities = true;

        private static int s_activeCount;
        private static int s_neutralizedCount;
        private static readonly Collider[] s_overlap = new Collider[64];

        private BoneStretchedChain m_hole;
        private int m_kind;
        private Transform[] m_bodies;
        private Rigidbody[] m_rbodies;
        private Vector3[] m_restLocal;
        private Quaternion[] m_restLocalRot;
        private Collider[] m_wallCol;
        private Collider[][] m_pointCols;
        private Vector3[] m_colLocalPos;
        private Quaternion[] m_colLocalRot;
        private Vector3[] m_vel;
        private int m_mask = -1;
        private float m_queryRadius;
        private bool m_setup;
        private JointOtherbodyAdmin[] m_otherbodyAdmins;
        private bool m_adminsNeutralized;
        private int m_neutralizedHere;
        private bool m_allAtRest;
        private bool m_lastWallsAsTriggers;
        private bool m_hasAssertedTriggerState;

        public static int activeCount => s_activeCount;
        public static int neutralizedCount => s_neutralizedCount;

        public static bool KindEnabled(int kind)
        {
            if (kind == KindAnus)
                return ClaudeHolePBDAnus;
            if (kind == KindVag)
                return ClaudeHolePBDVag;
            return ClaudeHolePBDBoca;
        }

        public static void TrySetupBoca(BoneStretchedChain hole)
        {
            TrySetup(hole, KindBoca);
        }

        public static void TrySetupAnus(BoneStretchedChain hole)
        {
            TrySetup(hole, KindAnus);
        }

        public static void TrySetupVag(BoneStretchedChain hole)
        {
            TrySetup(hole, KindVag);
        }

        public static void TrySetup(BoneStretchedChain hole, int kind)
        {
            if (hole == null || !KindEnabled(kind))
                return;

            if (hole.GetComponent<HolePBDController>() != null)
                return;

            HolePBDController ctrl = hole.gameObject.AddComponent<HolePBDController>();
            ctrl.Setup(hole, kind);
        }

        public void Setup(BoneStretchedChain hole, int kind)
        {
            if (m_setup)
                return;

            m_hole = hole;
            m_kind = kind;

            List<CircularChainPointStretcherJoint> validPoints = new List<CircularChainPointStretcherJoint>();
            foreach (CircularChainPointStretcherJoint pt in hole.points)
            {
                if (pt != null && pt.otherBody != null)
                {
                    validPoints.Add(pt);
                }
            }

            if (validPoints.Count < 2)
            {
                Debug.LogWarning("HolePBDController: ring points/bodies missing; PBD not engaged.", hole.gameObject);
                enabled = false;
                return;
            }

            int count = validPoints.Count;
            m_bodies = new Transform[count];
            m_rbodies = new Rigidbody[count];
            m_otherbodyAdmins = new JointOtherbodyAdmin[count];
            m_restLocal = new Vector3[count];
            m_restLocalRot = new Quaternion[count];
            m_wallCol = new Collider[count];
            m_pointCols = new Collider[count][];
            m_colLocalPos = new Vector3[count];
            m_colLocalRot = new Quaternion[count];
            m_vel = new Vector3[count];

            for (int i = 0; i < count; i++)
            {
                CircularChainPointStretcherJoint pt = validPoints[i];
                Rigidbody rb = pt.otherBody;
                Transform bodyTr = rb.transform;

                m_bodies[i] = bodyTr;
                m_rbodies[i] = rb;
                m_otherbodyAdmins[i] = pt.GetComponent<JointOtherbodyAdmin>();
                m_restLocal[i] = bodyTr.localPosition;
                m_restLocalRot[i] = bodyTr.localRotation;

                IList<Collider> rawCols = pt.ObtenerCollidersDePunto();
                List<Collider> cols = new List<Collider>();
                Collider firstCol = null;
                if (rawCols != null)
                {
                    foreach (Collider c in rawCols)
                    {
                        if (c == null)
                            continue;
                        cols.Add(c);
                        if (firstCol == null)
                            firstCol = c;
                    }
                }

                m_pointCols[i] = cols.ToArray();
                m_wallCol[i] = firstCol;
                if (firstCol != null)
                {
                    m_colLocalPos[i] = bodyTr.InverseTransformPoint(firstCol.transform.position);
                    m_colLocalRot[i] = Quaternion.Inverse(bodyTr.rotation) * firstCol.transform.rotation;
                }

                rb.isKinematic = true;
            }

            try
            {
                m_mask = MapaSingleton<ConfiguracionGlobal>.instance.layers.layerToMaleInteractionAll;
            }
            catch
            {
                m_mask = -1;
            }

            float depth = 0.06f;
            try
            {
                depth = Vector3.Distance(hole.centroDePuntos.position, hole.fondoPhysics.position);
            }
            catch
            {
            }

            m_queryRadius = Mathf.Max(0.05f, depth * 2f);
            m_allAtRest = false;
            m_hasAssertedTriggerState = false;
            m_setup = true;
            s_activeCount++;
            ApplyAdminNeutralization();
        }

        private void ApplyAdminNeutralization()
        {
            if (m_otherbodyAdmins == null)
                return;

            if (m_adminsNeutralized == ClaudeNeutralizeAdmins)
                return;

            if (ClaudeNeutralizeAdmins)
            {
                int count = 0;
                for (int i = 0; i < m_otherbodyAdmins.Length; i++)
                {
                    JointOtherbodyAdmin admin = m_otherbodyAdmins[i];
                    if (admin != null)
                    {
                        admin.enabled = false;
                        count++;
                    }
                }

                m_neutralizedHere = count;
                s_neutralizedCount += count;
                m_adminsNeutralized = true;
            }
            else
            {
                for (int i = 0; i < m_otherbodyAdmins.Length; i++)
                {
                    JointOtherbodyAdmin admin = m_otherbodyAdmins[i];
                    if (admin != null)
                    {
                        admin.enabled = true;
                    }
                }

                s_neutralizedCount -= m_neutralizedHere;
                m_neutralizedHere = 0;
                m_adminsNeutralized = false;
            }
        }

        private void FixedUpdate()
        {
            if (!m_setup)
                return;

            if (m_hole == null || m_bodies == null)
            {
                enabled = false;
                return;
            }

            if (m_adminsNeutralized != ClaudeNeutralizeAdmins)
                ApplyAdminNeutralization();

            if (ClaudeHolePBDKill)
                return;

            float dt = Time.fixedDeltaTime;
            Transform parent = m_bodies[0] != null ? m_bodies[0].parent : null;
            if (parent == null)
                return;

            int overlapCount = 0;
            try
            {
                Vector3 center = m_hole.centroDePuntos.position;
                overlapCount = Physics.OverlapSphereNonAlloc(center, m_queryRadius, s_overlap, m_mask, QueryTriggerInteraction.Collide);
            }
            catch
            {
                overlapCount = 0;
            }

            bool sleepIdle = SleepIdleCavities;
            bool allAtRest;
            if (!sleepIdle)
            {
                m_allAtRest = false;
                allAtRest = false;
            }
            else
            {
                if (overlapCount <= 0 && m_hasAssertedTriggerState && m_lastWallsAsTriggers == WallsAsTriggers && m_allAtRest)
                    return;

                m_allAtRest = false;
                allAtRest = overlapCount == 0;
            }

            for (int i = 0; i < m_bodies.Length; i++)
            {
                Transform body = m_bodies[i];
                if (body == null)
                    continue;

                Rigidbody rb = m_rbodies[i];
                if (rb != null && !rb.isKinematic)
                    rb.isKinematic = true;

                Collider[] cols = m_pointCols[i];
                if (cols != null)
                {
                    for (int c = 0; c < cols.Length; c++)
                    {
                        Collider col = cols[c];
                        if (col != null && col.isTrigger != WallsAsTriggers)
                        {
                            col.isTrigger = WallsAsTriggers;
                        }
                    }
                }

                Vector3 targetLocal;
                if (sleepIdle && overlapCount == 0)
                {
                    targetLocal = m_restLocal[i];
                }
                else
                {
                    Vector3 restWorldPos = parent.TransformPoint(m_restLocal[i]);
                    Quaternion restWorldRot = parent.rotation * m_restLocalRot[i];
                    Vector3 bestPush = Vector3.zero;

                    Collider wallCol = m_wallCol[i];
                    if (overlapCount > 0 && wallCol != null)
                    {
                        Matrix4x4 bodyMatrix = Matrix4x4.TRS(restWorldPos, restWorldRot, body.lossyScale);
                        Vector3 colWorldPos = bodyMatrix.MultiplyPoint3x4(m_colLocalPos[i]);
                        Quaternion colWorldRot = restWorldRot * m_colLocalRot[i];
                        float bestDistSqr = 0f;

                        for (int k = 0; k < overlapCount; k++)
                        {
                            Collider other = s_overlap[k];
                            if (other == null || other == wallCol)
                                continue;

                            if (Physics.ComputePenetration(
                                wallCol, colWorldPos, colWorldRot,
                                other, other.transform.position, other.transform.rotation,
                                out Vector3 dir, out float dist))
                            {
                                float distSqr = dist * dist;
                                if (distSqr > bestDistSqr)
                                {
                                    bestDistSqr = distSqr;
                                    bestPush = dir * dist;
                                }
                            }
                        }

                        float pushLen = bestPush.magnitude;
                        if (pushLen > 1e-6f)
                        {
                            float scaled = Softness > 0f
                                ? (pushLen * pushLen) / (pushLen + Softness)
                                : pushLen;
                            scaled = Mathf.Min(scaled, MaxPush) * PushScale;
                            bestPush *= scaled / pushLen;
                        }
                    }

                    targetLocal = parent.InverseTransformPoint(restWorldPos + bestPush);
                }

                Vector3 nextLocal = Vector3.SmoothDamp(body.localPosition, targetLocal, ref m_vel[i], SmoothTime, float.PositiveInfinity, dt);

                if (sleepIdle && overlapCount == 0)
                {
                    if ((nextLocal - targetLocal).sqrMagnitude <= 1e-10f && m_vel[i].sqrMagnitude <= 1e-10f)
                    {
                        nextLocal = targetLocal;
                        m_vel[i] = Vector3.zero;
                    }
                    else
                    {
                        allAtRest = false;
                    }
                }

                body.localPosition = nextLocal;
            }

            if (sleepIdle)
            {
                m_lastWallsAsTriggers = WallsAsTriggers;
                m_hasAssertedTriggerState = true;
                m_allAtRest = allAtRest;
            }
        }

        private void OnDestroy()
        {
            if (m_setup)
            {
                s_activeCount--;
                m_setup = false;
            }

            if (m_neutralizedHere != 0)
            {
                s_neutralizedCount -= m_neutralizedHere;
                m_neutralizedHere = 0;
                m_adminsNeutralized = false;
            }
        }
    }
}
