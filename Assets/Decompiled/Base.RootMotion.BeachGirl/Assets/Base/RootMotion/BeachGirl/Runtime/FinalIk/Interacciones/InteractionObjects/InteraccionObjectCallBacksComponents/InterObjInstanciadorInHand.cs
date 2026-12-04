using System;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.Interacciones.InteractionObjects.InteraccionObjectCallBacksComponents
{
	public class InterObjInstanciadorInHand : InterObjInstanciador
	{
		public Side hand;

		private ICharacter m_character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override Transform GetParent()
		{
			return hand switch
			{
				Side.L => m_character.bodyAnimator.GetBoneTransform(HumanBodyBones.LeftHand), 
				Side.R => m_character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand), 
				_ => throw new ArgumentOutOfRangeException(hand.ToString()), 
			};
		}
	}
}
