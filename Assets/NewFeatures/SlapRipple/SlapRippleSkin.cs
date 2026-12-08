using System.Collections.Generic;
using Kalagaan;
using UnityEngine;

namespace Assets.NewFeatures.SlapRipple
{
    public sealed class SlapRippleSkin : MonoBehaviour
    {
        public static readonly List<SlapRippleSkin> Live = new List<SlapRippleSkin>();

        private VertExmotionBase vtm;
        private SkinnedMeshRenderer skin;
        private SlapRippleBody body;
        private ComputeBuffer dist;
        private ComputeBuffer gain;
        private int bufferCount;
        private readonly int[] captured = new int[SlapRippleConfig.Slots];
        private Vector4[] readback;

        public SlapRippleBody Body => body;
        public int VertexCount => bufferCount;
        public int LastDispatchFrame { get; private set; } = -1;
        public int Captures { get; private set; }
        public int Clears { get; private set; }
        public string Note { get; private set; } = "waiting for a ripple";

        public void Init(VertExmotionBase source)
        {
            vtm = source;
            skin = GetComponent<SkinnedMeshRenderer>();
            vtm.ClaudeAfterVertexDeform += Deform;
            Live.Add(this);
        }

        public void Bind(SlapRippleBody owner)
        {
            body = owner;
        }

        private void EnsureBuffers(int count)
        {
            if (dist != null && bufferCount == count)
                return;

            dist?.Release();
            gain?.Release();

            dist = new ComputeBuffer(count, 16);
            gain = new ComputeBuffer(count, 16);

            Vector4[] init = new Vector4[count];
            gain.SetData(init);

            Vector4 minusOne = new Vector4(-1f, -1f, -1f, -1f);
            for (int i = 0; i < count; i++)
            {
                init[i] = minusOne;
            }
            dist.SetData(init);

            bufferCount = count;
            for (int i = 0; i < captured.Length; i++)
            {
                captured[i] = 0;
            }
        }

        private void Deform(GraphicsBuffer buffer, int count)
        {
            if (!isActiveAndEnabled || !SlapRippleConfig.Enabled || body == null || !body.AnyActive)
                return;

            ComputeShader shader = SlapRippleSystem.Shader;
            if (shader == null || skin == null)
                return;

            if (buffer == null || count <= 0 || buffer.stride < 24)
            {
                Note = "vertex layout has no normal";
                return;
            }

            body.Advance();
            if (!body.AnyStarted)
                return;

            EnsureBuffers(count);

            Transform space = skin.rootBone != null ? skin.rootBone : transform;
            shader.SetMatrix("_WorldToBuffer", space.worldToLocalMatrix);
            shader.SetMatrix("_BufferToWorld", space.localToWorldMatrix);
            shader.SetInt("_VertexCount", count);
            shader.SetInt("_Stride", buffer.stride);

            int groups = (count + 63) >> 6;
            bool anyDispatched = false;

            for (int i = 0; i < body.Slots.Length; i++)
            {
                SlapRippleBody.Slot slot = body.Slots[i];
                if (!slot.Active || !slot.Started)
                    continue;

                anyDispatched = true;
                if (captured[i] == slot.Serial)
                    continue;

                float captureWin = Mathf.Max(0.02f, SlapRippleConfig.CaptureWindow);
                bool shouldCapture = (Time.time - slot.Start) <= captureWin;

                Vector4 center = body.Center[i];
                float radius = shouldCapture ? Mathf.Clamp(SlapRippleConfig.Reach, 0.03f, 0.6f) : 0f;
                shader.SetVector("_HitPointRadius", new Vector4(center.x, center.y, center.z, radius));

                Vector3 norm = body.Normal[i];
                shader.SetVector("_HitNormal", new Vector4(norm.x, norm.y, norm.z, 0f));
                shader.SetInt("_Slot", i);

                int captureKernel = SlapRippleSystem.CaptureKernel;
                shader.SetBuffer(captureKernel, "_VertexBuffer", buffer);
                shader.SetBuffer(captureKernel, "_Dist", dist);
                shader.SetBuffer(captureKernel, "_Gain", gain);
                shader.Dispatch(captureKernel, groups, 1, 1);

                captured[i] = slot.Serial;
                if (shouldCapture)
                    Captures++;
                else
                    Clears++;
            }

            if (anyDispatched)
            {
                shader.SetVectorArray("_Wave", body.Wave);
                shader.SetVectorArray("_Center", body.Center);

                int applyKernel = SlapRippleSystem.ApplyKernel;
                shader.SetBuffer(applyKernel, "_VertexBuffer", buffer);
                shader.SetBuffer(applyKernel, "_Dist", dist);
                shader.SetBuffer(applyKernel, "_Gain", gain);
                shader.Dispatch(applyKernel, groups, 1, 1);

                LastDispatchFrame = Time.frameCount;
                Note = "ready";
            }
        }

        public void CountCaptured(int[] perSlot)
        {
            for (int i = 0; i < perSlot.Length; i++)
            {
                perSlot[i] = 0;
            }

            if (gain == null)
                return;

            if (readback == null || readback.Length != bufferCount)
                readback = new Vector4[bufferCount];

            gain.GetData(readback);
            for (int i = 0; i < readback.Length; i++)
            {
                for (int s = 0; s < perSlot.Length && s < SlapRippleConfig.Slots; s++)
                {
                    if (readback[i][s] > 0f)
                        perSlot[s]++;
                }
            }
        }

        private void OnDestroy()
        {
            if (vtm != null)
                vtm.ClaudeAfterVertexDeform -= Deform;

            dist?.Release();
            dist = null;
            gain?.Release();
            gain = null;

            Live.Remove(this);
        }
    }
}
