using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Mensajes
{
	[RequireComponent(typeof(MensajesDeEventosController))]
	public class MensajesDeEventos : Singleton<MensajesDeEventos>
	{
		public enum Tipo
		{
			main
		}

		private MensajesDeEventosController m_broadcaster;

		public static MensajesDeEventosController broadcaster => Singleton<MensajesDeEventos>.instance.m_broadcaster;

		protected override void InitData(bool esEditorTime)
		{
			m_broadcaster = GetComponent<MensajesDeEventosController>();
			if (m_broadcaster == null)
			{
				throw new ArgumentNullException("m_broadcaster", "m_broadcaster null reference.");
			}
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			m_broadcaster?.ManualAwake();
		}
	}
}
