using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class TvalleGPUKernel
	{
		private bool m_isInit;

		private int m_kernel;

		protected ComputeShader m_cs;

		private int[] m_TGS;

		public int id => m_kernel;

		public virtual void Init(ComputeShader cs, string name)
		{
			if (!m_isInit)
			{
				m_cs = cs;
				m_kernel = cs.FindKernel(name);
				cs.GetKernelThreadGroupSizes(m_kernel, out var x, out var y, out var z);
				m_TGS = new int[3]
				{
					(int)x,
					(int)y,
					(int)z
				};
				m_isInit = true;
			}
		}

		public void Dispatch(int UnityCount)
		{
			m_cs.Dispatch(id, Mathf.FloorToInt(UnityCount / m_TGS[0]) + 1, m_TGS[1], m_TGS[2]);
		}

		public void SetBuffer(string name, ComputeBuffer buff)
		{
			m_cs.SetBuffer(id, name, buff);
		}

		public void SetBuffer(string name, GraphicsBuffer buff)
		{
			m_cs.SetBuffer(id, name, buff);
		}
	}
}
