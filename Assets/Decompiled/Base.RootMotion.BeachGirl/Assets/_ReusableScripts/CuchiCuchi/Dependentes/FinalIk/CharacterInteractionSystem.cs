using System;
using Assets.FinalIk;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[Obsolete("TODO: tiene q ser compatible con varios Full IKs", true)]
	public class CharacterInteractionSystem : CustomUpdatedMonobehaviourBase
	{
		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Animator componentInChildren = GetComponentInParent<ICharacter>().GetComponentInChildren<Animator>();
			FinalIKUtils.InitHandPoser(componentInChildren, Side.L);
			FinalIKUtils.InitHandPoser(componentInChildren, Side.R);
		}
	}
}
