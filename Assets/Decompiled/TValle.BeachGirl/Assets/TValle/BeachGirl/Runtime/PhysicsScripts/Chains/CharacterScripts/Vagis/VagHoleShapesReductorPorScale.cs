using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Vagis
{
	[RequireComponent(typeof(VagHole))]
	public class VagHoleShapesReductorPorScale : HoleShapesReductorPorScale
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			SetYieldStart();
		}

		protected override IReadOnlyList<string> GetHoleShapeNames()
		{
			return m_holeShapesController.nombresDeVag;
		}
	}
}
