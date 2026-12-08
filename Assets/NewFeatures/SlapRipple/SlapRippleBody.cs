using System;
using System.Collections.Generic;
using Kalagaan;
using UnityEngine;

namespace Assets.NewFeatures.SlapRipple
{
    public sealed class SlapRippleBody
    {
        public sealed class Slot
        {
            public bool Active;
            public bool Started;
            public int Serial;
            public Transform Anchor;
            public Vector3 Local;
            public Vector3 NormalLocal;
            public float Earliest;
            public float Start;
            public float Height;
            public Func<bool> Touched;
        }

        private static int serials;
        private static readonly List<VertExmotionBase> scan = new List<VertExmotionBase>();

        public readonly Transform Root;
        public readonly Slot[] Slots = new Slot[SlapRippleConfig.Slots];
        public readonly Vector4[] Wave = new Vector4[SlapRippleConfig.Slots];
        public readonly Vector4[] Center = new Vector4[SlapRippleConfig.Slots];
        public readonly Vector3[] Normal = new Vector3[SlapRippleConfig.Slots];

        public bool AnyActive { get; private set; }
        public bool AnyStarted { get; private set; }
        public int StartedCount { get; private set; }
        public int DroppedCount { get; private set; }
        public int Skins { get; private set; }

        private int next;
        private int lastFrame = -1;

        public SlapRippleBody(Transform root)
        {
            Root = root;
            for (int i = 0; i < Slots.Length; i++)
            {
                Slots[i] = new Slot();
            }
        }

        public int Attach()
        {
            Skins = 0;
            if (Root == null)
                return 0;

            Root.GetComponentsInChildren(true, scan);
            for (int i = 0; i < scan.Count; i++)
            {
                VertExmotionBase vtm = scan[i];
                if (vtm == null)
                    continue;
                if (vtm.GetComponent<SkinnedMeshRenderer>() == null)
                    continue;

                SlapRippleSkin skin = vtm.GetComponent<SlapRippleSkin>();
                if (skin == null)
                {
                    skin = vtm.gameObject.AddComponent<SlapRippleSkin>();
                    skin.Init(vtm);
                }

                skin.Bind(this);
                Skins++;
            }

            scan.Clear();
            return Skins;
        }

        public void Begin(Transform anchor, Vector3 local, Vector3 normalLocal, float height, Func<bool> touched)
        {
            Slot slot = Slots[next];
            next = (next + 1) % Slots.Length;

            slot.Active = true;
            slot.Started = false;
            slot.Anchor = anchor;
            slot.Local = local;
            slot.NormalLocal = normalLocal;
            slot.Height = height;
            slot.Touched = touched;
            slot.Earliest = Time.time + Mathf.Max(0f, SlapRippleConfig.Delay);

            AnyActive = true;
            lastFrame = -1;
        }

        public void Stop()
        {
            for (int i = 0; i < Slots.Length; i++)
            {
                Slots[i].Active = false;
                Wave[i] = Vector4.zero;
            }

            AnyActive = false;
            AnyStarted = false;
        }

        public void Advance()
        {
            int frame = Time.frameCount;
            if (lastFrame == frame)
                return;

            lastFrame = frame;
            float now = Time.time;

            bool anyActive = false;
            bool anyStarted = false;

            for (int i = 0; i < Slots.Length; i++)
            {
                Wave[i] = Vector4.zero;
                Slot slot = Slots[i];
                if (!slot.Active)
                    continue;

                if (slot.Anchor == null)
                {
                    slot.Active = false;
                    continue;
                }

                if (!slot.Started)
                {
                    if (now >= slot.Earliest)
                    {
                        if (slot.Touched == null || slot.Touched())
                        {
                            slot.Start = now;
                            slot.Started = true;
                            slot.Serial = ++serials;
                            StartedCount++;
                        }
                        else if (now > slot.Earliest + Mathf.Max(0f, SlapRippleConfig.TouchWait))
                        {
                            slot.Active = false;
                            DroppedCount++;
                            continue;
                        }
                    }

                    if (!slot.Started)
                    {
                        anyActive = true;
                        continue;
                    }
                }

                float age = now - slot.Start;
                float height = SlapRippleWave.HeightNow(slot.Height, age);
                if (age < 0f || age > SlapRippleConfig.Life() || (height < 2e-5f && age > 0.1f))
                {
                    slot.Active = false;
                    continue;
                }

                Vector3 worldPos = slot.Anchor.TransformPoint(slot.Local);
                Normal[i] = slot.Anchor.TransformDirection(slot.NormalLocal).normalized;
                float shade = Mathf.Clamp(SlapRippleConfig.Shade, 0f, 2f);
                Center[i] = new Vector4(worldPos.x, worldPos.y, worldPos.z, shade);

                float front = SlapRippleWave.Front(age);
                float wl = Mathf.Max(0.005f, SlapRippleConfig.Wavelength);
                float tr = Mathf.Max(0.005f, SlapRippleConfig.Train);
                Wave[i] = new Vector4(front, height, wl, tr);

                anyActive = true;
                anyStarted = true;
            }

            AnyActive = anyActive;
            AnyStarted = anyStarted;
        }
    }
}
