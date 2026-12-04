using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class ColliderDeEmulatedMaleHitSkin : CustomMonobehaviour
	{
		[ReadOnlyUI]
		[SerializeField]
		private EmulatedMaleHitSkin m_owner;

		public EmulatedMaleHitSkin owner => m_owner;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(EmulatedMaleHitSkin owner)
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
