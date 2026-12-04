using System;
using Assets.TValle.BeachGirl.Sexual;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Sonidos.Modificadores
{
	[RequireComponent(typeof(SonidoDeRespiracion))]
	public class SonidoDeRespModDeIndexAlPiston : CustomMonobehaviour
	{
		private SonidoDeRespiracion m_SonidoDeRespiracion;

		private IBocaHole m_IBocaHole;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SonidoDeRespiracion = GetComponent<SonidoDeRespiracion>();
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SonidoDeRespiracion.updating += M_SonidoDeRespiracion_updating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_SonidoDeRespiracion)
			{
				m_SonidoDeRespiracion.updating -= M_SonidoDeRespiracion_updating;
			}
		}

		private void M_SonidoDeRespiracion_updating(SonidoDeRespiracion obj)
		{
			if (m_IBocaHole.isPenetrated)
			{
				obj.inhalacionIndex = (obj.exhalacionIndex = 1);
			}
			else
			{
				obj.inhalacionIndex = (obj.exhalacionIndex = 0);
			}
		}
	}
}
