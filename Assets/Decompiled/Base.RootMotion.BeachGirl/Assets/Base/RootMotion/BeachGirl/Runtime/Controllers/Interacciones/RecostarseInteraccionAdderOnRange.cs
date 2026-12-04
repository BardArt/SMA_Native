using System;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	[RequireComponent(typeof(EmulatedSphereTrigger))]
	public class RecostarseInteraccionAdderOnRange : InteraccionAdderOnRangeBase<FemaleAnimController>
	{
		private IRecostable m_recostable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_recostable = GetComponentInParent<IRecostable>();
			if (m_recostable == null)
			{
				throw new ArgumentNullException("m_recostable", "m_recostable null reference.");
			}
		}

		public override void DoUpdate()
		{
			Vector3 gotoWorldPositon = m_recostable.gotoWorldPositon;
			base.transform.SetPositionAndRotation(gotoWorldPositon, m_recostable.worldRotation);
			for (int i = 0; i < m_TriggerRanges.Length; i++)
			{
				m_TriggerRanges[i]?.transform.SetPositionAndRotation(gotoWorldPositon, m_recostable.worldRotation);
			}
			base.DoUpdate();
		}

		protected override void Add(FemaleAnimController interactable)
		{
			interactable.SetOnRecostableRange(m_recostable);
		}

		protected override void Remove(FemaleAnimController interactable)
		{
			interactable.SetOffRecostableRange(m_recostable);
		}

		protected override ICharacter GetCharacter(FemaleAnimController interactable)
		{
			return interactable?.character;
		}
	}
}
