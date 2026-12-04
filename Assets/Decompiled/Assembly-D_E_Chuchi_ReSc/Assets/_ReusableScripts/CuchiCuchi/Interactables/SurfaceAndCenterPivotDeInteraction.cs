using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	public class SurfaceAndCenterPivotDeInteraction : CustomMonobehaviour
	{
		[SerializeField]
		private Transform m_centerPivot;

		[SerializeField]
		private Transform m_interactionTargetPivot;

		[SerializeField]
		private Transform m_surfacePivot;

		[SerializeField]
		private Transform m_handnteractionTarget;

		public Transform centerPivot => m_centerPivot;

		public Transform interactionTargetPivot => m_interactionTargetPivot;

		public Transform surfacePivot => m_surfacePivot;

		public Transform handInteractionTarget => m_handnteractionTarget;

		public void CheckAndThorw()
		{
			if (m_centerPivot == null)
			{
				throw new ArgumentNullException("m_centerPivot", "m_centerPivot null reference.");
			}
			if (m_interactionTargetPivot == null)
			{
				throw new ArgumentNullException("m_interactionTargetPivot", "m_interactionTargetPivot null reference.");
			}
			if (m_surfacePivot == null)
			{
				throw new ArgumentNullException("m_surfacePivot", "m_surfacePivot null reference.");
			}
			if (m_handnteractionTarget == null)
			{
				throw new ArgumentNullException("m_handnteractionTarget", "m_handnteractionTarget null reference.");
			}
		}
	}
}
