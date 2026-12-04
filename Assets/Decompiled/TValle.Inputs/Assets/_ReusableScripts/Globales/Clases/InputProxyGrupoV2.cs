using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Clases
{
	public abstract class InputProxyGrupoV2
	{
		protected ConfiguracionGeneralDeMouse m_mouseConfigInstance;

		protected SMAActions m_actions;

		private IActivableInput m_proxy;

		private TipoDeInput m_tipo;

		[SerializeField]
		private bool m_activo = true;

		public TipoDeInput tipo
		{
			get
			{
				return m_tipo;
			}
			set
			{
				m_tipo = value;
			}
		}

		public bool activo
		{
			get
			{
				switch (m_tipo)
				{
				case TipoDeInput.movement:
					if (m_activo)
					{
						return m_proxy.movementActivado;
					}
					return false;
				case TipoDeInput.view:
					if (m_activo)
					{
						return m_proxy.viewActivado;
					}
					return false;
				case TipoDeInput.action:
					if (m_activo)
					{
						return m_proxy.actionActivado;
					}
					return false;
				case TipoDeInput.UI:
					if (m_activo)
					{
						return m_proxy.UIActivado;
					}
					return false;
				default:
					throw new ArgumentOutOfRangeException(m_tipo.ToString());
				}
			}
			set
			{
				m_activo = value;
			}
		}

		public void Init(IActivableInput proxy, TipoDeInput tipo)
		{
			if (proxy == null)
			{
				throw new ArgumentNullException("proxy", "proxy null reference.");
			}
			Singleton<ConfiguracionGeneralDeMouse>.TryIniciar();
			m_mouseConfigInstance = Singleton<ConfiguracionGeneralDeMouse>.instance;
			m_proxy = proxy;
			m_tipo = tipo;
			m_actions = Singleton<SMAInputSytem>.instance.controls;
		}
	}
}
