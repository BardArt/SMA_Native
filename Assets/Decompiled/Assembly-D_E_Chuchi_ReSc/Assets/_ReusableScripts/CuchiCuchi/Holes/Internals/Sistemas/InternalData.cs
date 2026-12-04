using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	internal class InternalData : IDisposable
	{
		public NativeArray<float3> internalLossyScale;

		private HoleInternal m_vag;

		private HoleInternal m_anus;

		public void Init(HoleInternal vag, HoleInternal anus)
		{
			m_vag = vag;
			m_anus = anus;
			internalLossyScale = new NativeArray<float3>(2, Allocator.Persistent);
		}

		public int IndexOf(Transform internalRoot)
		{
			if (internalRoot == m_vag.root)
			{
				return 0;
			}
			if (internalRoot == m_anus.root)
			{
				return 1;
			}
			return -1;
		}

		public void UpdateData()
		{
			internalLossyScale[0] = m_vag.root.lossyScale;
			internalLossyScale[1] = m_anus.root.lossyScale;
		}

		public void Dispose()
		{
			if (internalLossyScale.IsCreated)
			{
				internalLossyScale.Dispose();
			}
		}
	}
}
