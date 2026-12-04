using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises
{
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class PenisLinearChainRenderer : MonoBehaviour
	{
		private SkinnedMeshRenderer m_SkinnedMeshRenderer;

		public SkinnedMeshRenderer skinnedMeshRenderer => m_SkinnedMeshRenderer;

		private void Awake()
		{
			m_SkinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
		}
	}
}
