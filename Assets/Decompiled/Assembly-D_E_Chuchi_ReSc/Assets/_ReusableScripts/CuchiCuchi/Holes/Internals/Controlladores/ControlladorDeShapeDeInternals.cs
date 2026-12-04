using System;
using Assets.Base.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores
{
	public abstract class ControlladorDeShapeDeInternals : ControllerGenericoDeShapesKey
	{
		private SkinnedMeshRenderer m_internalsRenderer;

		public SkinnedMeshRenderer internalsRenderer => m_internalsRenderer;

		protected override void AwakeUnityEvent()
		{
			HoleInternal componentInParent = GetComponentInParent<HoleInternal>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("internals", "internals null reference.");
			}
			m_internalsRenderer = componentInParent.GetComponentInChildren<SkinnedMeshRenderer>();
			base.AwakeUnityEvent();
		}

		protected override SkinnedMeshRenderer GetRenderer()
		{
			return m_internalsRenderer;
		}
	}
}
