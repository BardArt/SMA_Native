using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Clases
{
	public abstract class InputProxyGrupoFinal
	{
		protected ConfiguracionGeneralDeMouse m_mouseConfigInstance;

		protected SMAActions m_actions;

		private IActivableInput m_proxy;

		[SerializeField]
		private bool m_activo = true;

		public virtual bool activo
		{
			get
			{
				if (m_activo)
				{
					return m_proxy.activado;
				}
				return false;
			}
			set
			{
				m_activo = value;
			}
		}

		public void Init(IActivableInput proxy)
		{
			if (proxy == null)
			{
				throw new ArgumentNullException("proxy", "proxy null reference.");
			}
			Singleton<ConfiguracionGeneralDeMouse>.TryIniciar();
			m_mouseConfigInstance = Singleton<ConfiguracionGeneralDeMouse>.instance;
			m_proxy = proxy;
			m_actions = Singleton<SMAInputSytem>.instance.controls;
		}
	}
}
