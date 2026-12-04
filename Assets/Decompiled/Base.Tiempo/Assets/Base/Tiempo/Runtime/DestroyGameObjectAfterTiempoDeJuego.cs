using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using UnityEngine;

namespace Assets.Base.Tiempo.Runtime
{
	public class DestroyGameObjectAfterTiempoDeJuego : CustomMonobehaviour
	{
		public float duration;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!Singleton<TiempoDeJuego>.IsInScene)
			{
				throw new InvalidOperationException();
			}
			Singleton<TiempoDeJuego>.instance.changed += Instance_changed;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<TiempoDeJuego>.IsInScene)
			{
				Singleton<TiempoDeJuego>.instance.changed -= Instance_changed;
			}
		}

		private void Instance_changed(DateTime last, DateTime current, TiempoDeJuego sender)
		{
			if (base.isActiveAndEnabled && (current - last).TotalSeconds >= (double)duration)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
