using System;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Sonidos
{
	[RequireComponent(typeof(SonidoDeRespiracion))]
	public class SonidosDeRespiracionTransforms : CustomUpdatedMonobehaviourBase
	{
		public Transform nariz;

		public Transform boca;

		private SonidoDeRespiracion m_SonidoDeRespiracion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SonidoDeRespiracion = GetComponent<SonidoDeRespiracion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (boca == null)
			{
				throw new ArgumentNullException("boca", "boca null reference.");
			}
			if (nariz == null)
			{
				throw new ArgumentNullException("nariz", "nariz null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SonidoDeRespiracion.sourceChanging += M_SonidoDeRespiracion_sourceChanging;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_SonidoDeRespiracion.sourceChanging -= M_SonidoDeRespiracion_sourceChanging;
		}

		private void M_SonidoDeRespiracion_sourceChanging(ModoDeRespiracion modo, TipoDeRespiracion tipo, int index, ref Transform parent, SonidoDeRespiracion sender)
		{
			switch (modo)
			{
			case ModoDeRespiracion.nasal:
				parent = nariz;
				break;
			case ModoDeRespiracion.boca:
				parent = boca;
				break;
			default:
				throw new ArgumentOutOfRangeException(modo.ToString());
			}
		}
	}
}
