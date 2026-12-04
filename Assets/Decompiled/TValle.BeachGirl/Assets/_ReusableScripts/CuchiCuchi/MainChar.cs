using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[RequireComponent(typeof(Character))]
	public class MainChar : AplicableBehaviour
	{
		private Character m_Character;

		public static Character current
		{
			get
			{
				if (!Singleton<CurrentMainChar>.IsInScene)
				{
					return null;
				}
				return Singleton<CurrentMainChar>.instance.main?.character;
			}
		}

		public static MainChar instance
		{
			get
			{
				if (!Singleton<CurrentMainChar>.IsInScene)
				{
					return null;
				}
				return Singleton<CurrentMainChar>.instance.main;
			}
		}

		public Character character => m_Character;

		public virtual float concentAura => Singleton<ConfiguracionGeneral>.instance.femaleGamePlay.heroConcentAuraAdicional;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponent<Character>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<CurrentMainChar>.instance.SetMain(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<CurrentMainChar>.IsInScene)
			{
				Singleton<CurrentMainChar>.instance.RemoveMain(this);
			}
		}
	}
}
