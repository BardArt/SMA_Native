using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[RequireComponent(typeof(Character))]
	public class TargetChar : CustomUpdatedMonobehaviourBase
	{
		private Character m_Character;

		public static Character current
		{
			get
			{
				if (!Singleton<CurrentTargetChar>.IsInScene)
				{
					return null;
				}
				return Singleton<CurrentTargetChar>.instance.main?.character;
			}
		}

		public static TargetChar instance
		{
			get
			{
				if (!Singleton<CurrentTargetChar>.IsInScene)
				{
					return null;
				}
				return Singleton<CurrentTargetChar>.instance.main;
			}
		}

		public Character character => m_Character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponent<Character>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<CurrentTargetChar>.instance.SetMain(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<CurrentTargetChar>.IsInScene)
			{
				Singleton<CurrentTargetChar>.instance.RemoveMain(this);
			}
		}
	}
}
