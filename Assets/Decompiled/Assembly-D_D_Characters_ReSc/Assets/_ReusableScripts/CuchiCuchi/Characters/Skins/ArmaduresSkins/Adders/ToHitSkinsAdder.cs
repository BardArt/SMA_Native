using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins.Adders
{
	public abstract class ToHitSkinsAdder<T_Skins, T_toAdd> : BehaviourAdder where T_Skins : IHitSkinnedCharacter where T_toAdd : Component
	{
		private List<T_toAdd> m_added;

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			T_Skins componentEnRoot = this.GetComponentEnRoot<T_Skins>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("skins", "skins null reference.");
			}
			if (componentEnRoot.isStared)
			{
				FemaleSkinsStared(componentEnRoot);
				return;
			}
			CustomMonobehaviourEventHandler value = FemaleSkinsStared;
			componentEnRoot.stared += value;
		}

		private void FemaleSkinsStared(object sender)
		{
			if (((T_Skins)sender).usesHitSkins)
			{
				OnAddBehaviour();
			}
		}

		protected override void AddBehaviour()
		{
			T_Skins componentEnRoot = this.GetComponentEnRoot<T_Skins>();
			m_added = new List<T_toAdd>();
			for (int i = 0; i < componentEnRoot.hitSkins.Count; i++)
			{
				IHitSkin hitSkin = componentEnRoot.hitSkins[i];
				if (hitSkin != null && !IsIgnored(hitSkin))
				{
					List<T_toAdd> list = m_added;
					Rigidbody rigid = hitSkin.rigid;
					list.Add(((object)rigid != null) ? rigid.GetComponentNotNull<T_toAdd>() : null);
				}
			}
		}

		protected abstract bool IsIgnored(IHitSkin hitskin);
	}
}
