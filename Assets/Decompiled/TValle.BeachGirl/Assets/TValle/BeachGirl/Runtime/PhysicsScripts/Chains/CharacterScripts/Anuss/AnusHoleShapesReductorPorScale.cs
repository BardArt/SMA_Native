using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Anuss
{
	[RequireComponent(typeof(AnusHole))]
	public class AnusHoleShapesReductorPorScale : HoleShapesReductorPorScale
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			SetYieldStart();
		}

		protected override IReadOnlyList<string> GetHoleShapeNames()
		{
			return m_holeShapesController.nombresDeAnus;
		}
	}
}
