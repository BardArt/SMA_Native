using System;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Users;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using Assets._ReusableScripts.Globales.Mapas;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Constraints.Bocas
{
	public class NarizStretchToPhysicsConstraintsAdder : ConstraintsAdder
	{
		public StretchToPhysicsUserForSkeleton tip;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig
		{
			forwardAxis = Vector3.forward
		};

		public StretchToConfig stretchToConfig = new StretchToConfig
		{
			upwardAxis = Vector3.up,
			maxScale = new float2(3f, 3f)
		};

		protected override void OnInit()
		{
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string tavoNarizSkinStretched = instance.TavoNarizSkinStretched;
			string tavoNarizSkinTip = instance.TavoNarizSkinTip;
			CreateAndInitConstraint(ref tip, tavoNarizSkinStretched, tavoNarizSkinTip, stretchToConfig, dampedTrackConfig);
		}

		private void CreateAndInitConstraint(ref StretchToPhysicsUserForSkeleton constraint, string constrained, string target, StretchToConfig stretchToConfig, DampedTrackConfig dampedTrackConfig)
		{
			if (constraint != null)
			{
				throw new NotSupportedException();
			}
			Create(ref constraint, constrained);
			constraint.stretchToConfig = stretchToConfig;
			constraint.dampedTrackConfig = dampedTrackConfig;
			constraint.Init(constrainedSkeleton, constrained, target);
		}
	}
}
