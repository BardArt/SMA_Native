using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	public class SurfacePivotDeInteraction : CustomMonobehaviour
	{
		[SerializeField]
		private Transform m_superficiePivot;

		[SerializeField]
		private Transform m_handInteractionPivot;

		[SerializeField]
		private Transform m_handnteractionTarget;

		public Transform superficiePivot => m_superficiePivot;

		public Transform handnteractionPivot => m_handInteractionPivot;

		public Transform handnteractionTarget => m_handnteractionTarget;
	}
}
