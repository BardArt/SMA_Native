using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.NewFeatures.SlapRipple
{
    public static class SlapRippleSystem
    {
        public static readonly List<SlapRippleBody> Bodies = new List<SlapRippleBody>();
        public static ComputeShader Shader { get; private set; }
        public static int CaptureKernel { get; private set; }
        public static int ApplyKernel { get; private set; }
        public static string LastNote = "no slap yet";
        public static int Slaps;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetStatics()
        {
            Bodies.Clear();
            Shader = null;
            LastNote = "no slap yet";
            Slaps = 0;
            SlapRippleSkin.Live.Clear();
        }

        public static bool EnsureShader()
        {
            if (Shader != null)
                return true;

            if (!SystemInfo.supportsComputeShaders)
                return false;

            ComputeShader cs = Resources.Load<ComputeShader>("SlapRipple");
            if (cs == null || !cs.HasKernel("Capture") || !cs.HasKernel("Apply"))
                return false;

            CaptureKernel = cs.FindKernel("Capture");
            ApplyKernel = cs.FindKernel("Apply");
            Shader = cs;
            return true;
        }

        public static SlapRippleBody BodyFor(Transform root)
        {
            for (int i = Bodies.Count - 1; i >= 0; i--)
            {
                SlapRippleBody existing = Bodies[i];
                if (existing.Root == null)
                {
                    Bodies.RemoveAt(i);
                    continue;
                }

                if (existing.Root == root)
                    return existing;
            }

            SlapRippleBody created = new SlapRippleBody(root);
            Bodies.Add(created);
            return created;
        }

        public static bool Slap(
            Transform herRoot,
            Transform anchor,
            Vector3 skinLocal,
            Vector3 normalLocal,
            float strength01,
            bool softPart,
            Func<bool> touched = null)
        {
            if (!SlapRippleConfig.Enabled)
            {
                LastNote = "disabled";
                return false;
            }

            if (herRoot == null || anchor == null)
            {
                LastNote = "no girl or no anchor";
                return false;
            }

            if (!EnsureShader())
            {
                LastNote = "compute shader SlapRipple missing or unsupported";
                return false;
            }

            float height = SlapRippleConfig.HeightFor(strength01, softPart);
            if (height <= 0f)
            {
                LastNote = "zero height";
                return false;
            }

            SlapRippleBody body = BodyFor(herRoot);
            if (body.Attach() == 0)
            {
                LastNote = "no deforming skin under " + herRoot.name;
                return false;
            }

            body.Begin(anchor, skinLocal, normalLocal, height, touched);
            Slaps++;
            LastNote = "ripple on " + herRoot.name + ", " + body.Skins + " skins, height " + (height * 1000f).ToString("0.0") + " mm";
            return true;
        }

        public static void StopAll()
        {
            for (int i = 0; i < Bodies.Count; i++)
            {
                Bodies[i].Stop();
            }
        }

        public static string FireTest(float strength01)
        {
            if (!Application.isPlaying)
                return "not playing";

            Camera main = Camera.main;
            NalgaSkin best = null;
            float bestSqr = float.PositiveInfinity;

            NalgaSkin[] all = UnityEngine.Object.FindObjectsByType<NalgaSkin>(FindObjectsInactive.Exclude);
            for (int i = 0; i < all.Length; i++)
            {
                NalgaSkin cheek = all[i];
                if (cheek == null || !cheek.isActiveAndEnabled)
                    continue;
                if (cheek.rigid == null || cheek.side != Side.R)
                    continue;

                float sqr = main != null
                    ? (cheek.rigid.position - main.transform.position).sqrMagnitude
                    : 0f;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = cheek;
                }
            }

            if (best == null)
                return "no girl with a right cheek on stage";

            Transform root = best.transform.root;
            Transform pelvis = FindDeep(root, "CC_Base_Pelvis");
            if (pelvis == null)
                return "no CC_Base_Pelvis under " + root.name;

            Vector3 normalWorld = -pelvis.up;
            Vector3 com = best.rigid.worldCenterOfMass;
            Vector3 hitWorld = com + normalWorld * 0.08f;

            Collider col = best.rigid.GetComponentInChildren<Collider>();
            MeshCollider meshCol = col as MeshCollider;
            if (col != null && col.enabled && (meshCol == null || meshCol.convex))
            {
                hitWorld = col.ClosestPoint(com + normalWorld * 0.5f);
            }

            Transform anchor = best.rigid.transform;
            Vector3 local = anchor.InverseTransformPoint(hitWorld);
            Vector3 normalLocal = anchor.InverseTransformDirection(normalWorld);

            bool ok = Slap(root, anchor, local, normalLocal, strength01, true, null);
            return (ok ? "fired: " : "not fired: ") + LastNote;
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            if (parent.name == name)
                return parent;

            int childCount = parent.childCount;
            for (int i = 0; i < childCount; i++)
            {
                Transform found = FindDeep(parent.GetChild(i), name);
                if (found != null)
                    return found;
            }

            return null;
        }
    }
}
