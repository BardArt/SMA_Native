using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.AI.Tiempo.Runtime
{
	[RequireComponent(typeof(Emocion))]
	public class EmocionChangePorTiempoDeJuego : CustomMonobehaviour
	{
		private Emocion m_target;

		public float changePorSegundo;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_target = GetComponent<Emocion>();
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
			if (changePorSegundo != 0f && base.isActiveAndEnabled)
			{
				TimeSpan timeSpan = current - last;
				m_target.ChangeValueNextUpdateModified((float)timeSpan.TotalSeconds * changePorSegundo);
			}
		}
	}
}
