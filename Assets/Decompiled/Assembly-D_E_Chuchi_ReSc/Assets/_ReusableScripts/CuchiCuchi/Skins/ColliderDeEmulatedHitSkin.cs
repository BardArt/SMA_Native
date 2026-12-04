using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class ColliderDeEmulatedHitSkin : CustomUpdatedMonobehaviourBase
	{
		[ReadOnlyUI]
		[SerializeField]
		private EmulatedHitSkin m_owner;

		public EmulatedHitSkin owner => m_owner;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(EmulatedHitSkin owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_owner = owner;
			Initialize();
			ManualStart();
		}
	}
}
