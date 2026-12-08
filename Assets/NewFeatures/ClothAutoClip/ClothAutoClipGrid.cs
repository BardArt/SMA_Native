using System;
using UnityEngine;

namespace Assets.NewFeatures.ClothAutoClip
{
    internal sealed class ClothAutoClipGrid : IDisposable
    {
        public const int GridSize = 65536;
        private const int SamplePointStride = 32; // 2 * float4 in ClothAutoClip.compute
        private const int GridNodeStride = 8;     // uint2

        private const int InitialMaxSamples = 65536;

        public ComputeBuffer CellHead { get; private set; }
        public ComputeBuffer Counters { get; private set; }
        public ComputeBuffer SamplePool { get; private set; }
        public ComputeBuffer Nodes { get; private set; }

        public ComputeBuffer RawDelta { get; private set; }
        public ComputeBuffer WeldRaw { get; private set; }
        public ComputeBuffer WeldDeltaA { get; private set; }
        public ComputeBuffer WeldDeltaB { get; private set; }

        public int MaxSamples { get; private set; }
        public int MaxNodes => MaxSamples;
        private int m_rawCapacity;
        private int m_weldCapacity;

        public ClothAutoClipGrid()
        {
            CellHead = new ComputeBuffer(GridSize, 4);
            Counters = new ComputeBuffer(4, 4);
            AllocateSamplePool(InitialMaxSamples);
        }

        public void EnsureSampleCapacity(int estimatedSamples)
        {
            if (estimatedSamples <= MaxSamples)
            {
                return;
            }

            int nextSamples = Mathf.NextPowerOfTwo(Mathf.Max(estimatedSamples, InitialMaxSamples));
            AllocateSamplePool(nextSamples);
        }

        public void EnsureScratchCapacity(int vertexCount, int weldCount)
        {
            if (vertexCount > m_rawCapacity)
            {
                RawDelta?.Release();
                m_rawCapacity = Mathf.NextPowerOfTwo(Mathf.Max(vertexCount, 4096));
                RawDelta = new ComputeBuffer(m_rawCapacity, 16);
            }

            if (weldCount > m_weldCapacity)
            {
                WeldRaw?.Release();
                WeldDeltaA?.Release();
                WeldDeltaB?.Release();
                m_weldCapacity = Mathf.NextPowerOfTwo(Mathf.Max(weldCount, 4096));
                WeldRaw = new ComputeBuffer(m_weldCapacity, 16);
                WeldDeltaA = new ComputeBuffer(m_weldCapacity, 16);
                WeldDeltaB = new ComputeBuffer(m_weldCapacity, 16);
            }
        }

        private void AllocateSamplePool(int maxSamples)
        {
            SamplePool?.Release();
            Nodes?.Release();
            MaxSamples = maxSamples;
            SamplePool = new ComputeBuffer(MaxSamples, SamplePointStride);
            Nodes = new ComputeBuffer(MaxSamples, GridNodeStride);
        }

        public void Dispose()
        {
            CellHead?.Release();
            CellHead = null;
            Counters?.Release();
            Counters = null;
            SamplePool?.Release();
            SamplePool = null;
            Nodes?.Release();
            Nodes = null;
            RawDelta?.Release();
            RawDelta = null;
            WeldRaw?.Release();
            WeldRaw = null;
            WeldDeltaA?.Release();
            WeldDeltaA = null;
            WeldDeltaB?.Release();
            WeldDeltaB = null;
            MaxSamples = 0;
            m_rawCapacity = 0;
            m_weldCapacity = 0;
        }
    }
}
