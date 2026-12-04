using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Clases
{
	[Obsolete]
	public abstract class InputProxyGrupo
	{
		private ConfiguracionGeneralDeMouse m_mouseConfigInstance;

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
		}

		protected virtual float GetAxisRaw(string name, float defaultValue, bool isMouse)
		{
			if (!isMouse)
			{
				if (!activo)
				{
					return Mathf.Clamp(defaultValue, -1f, 1f);
				}
				return Mathf.Clamp(defaultValue + Input.GetAxisRaw(name), -1f, 1f);
			}
			if (!activo)
			{
				return defaultValue;
			}
			return defaultValue + Input.GetAxisRaw(name);
		}

		protected virtual float GetAxis(string name, float defaultValue, bool isMouse)
		{
			if (!isMouse)
			{
				if (!activo)
				{
					return Mathf.Clamp(defaultValue, -1f, 1f);
				}
				return Mathf.Clamp(defaultValue + Input.GetAxis(name), -1f, 1f);
			}
			if (!activo)
			{
				return defaultValue;
			}
			return defaultValue + (m_mouseConfigInstance.cursorJustEntered ? 0f : Input.GetAxis(name));
		}

		protected virtual bool IsHeldDown(string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetButton(name);
			}
			return true;
		}

		protected virtual bool IsHeldDown(KeyCode key, string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue && !Input.GetKey(key))
			{
				return Input.GetButton(name);
			}
			return true;
		}

		protected virtual bool IsHeldDown(int button, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetMouseButton(button);
			}
			return true;
		}

		protected virtual bool IsHeldDown(int button, string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue && !Input.GetMouseButton(button))
			{
				return Input.GetButton(name);
			}
			return true;
		}

		protected virtual bool Released(string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetButtonUp(name);
			}
			return true;
		}

		protected virtual bool Released(KeyCode key, string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue && !Input.GetKeyUp(key))
			{
				return Input.GetButtonUp(name);
			}
			return true;
		}

		protected virtual bool Released(int button, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetMouseButtonUp(button);
			}
			return true;
		}

		protected virtual bool Released(int button, string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue && !Input.GetMouseButtonUp(button))
			{
				return Input.GetButtonUp(name);
			}
			return true;
		}

		protected virtual bool Pressed(string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetButtonDown(name);
			}
			return true;
		}

		protected virtual bool Pressed(KeyCode key, string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue && !Input.GetKeyDown(key))
			{
				return Input.GetButtonDown(name);
			}
			return true;
		}

		protected virtual bool Pressed(int button, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetMouseButtonDown(button);
			}
			return true;
		}

		protected virtual bool Pressed(int button, string name, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue && !Input.GetMouseButtonDown(button))
			{
				return Input.GetButtonDown(name);
			}
			return true;
		}

		protected virtual bool GetKeyUp(KeyCode key, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetKeyUp(key);
			}
			return true;
		}

		protected virtual bool GetKeyDown(KeyCode key, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetKeyDown(key);
			}
			return true;
		}

		protected virtual bool GetKey(KeyCode key, bool defaultValue)
		{
			if (!activo)
			{
				return defaultValue;
			}
			if (!defaultValue)
			{
				return Input.GetKey(key);
			}
			return true;
		}
	}
}
