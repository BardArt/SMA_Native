using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class PenetradorRenderers : MonoBehaviour
	{
		[SerializeField]
		private Renderer m_main;

		[SerializeField]
		private Renderer[] m_all;

		public Renderer main => m_main;

		public IReadOnlyList<Renderer> all => m_all;
	}
}
