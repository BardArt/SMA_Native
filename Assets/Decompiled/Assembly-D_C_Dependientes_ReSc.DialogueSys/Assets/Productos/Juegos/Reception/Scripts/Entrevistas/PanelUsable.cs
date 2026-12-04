using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(IPanelOfModel))]
	public class PanelUsable : CustomUpdatedMonobehaviourBase, IUsable, IActivableModificable, IActivable
	{
		[SerializeField]
		private ModificableDeBool m_activadoModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private bool m_puedeUsarse = true;

		[SerializeField]
		private string m_panelName;

		[SerializeField]
		private string m_overrideUseMessage;

		[SerializeField]
		private float m_maxUseDistance = 2f;

		[ReadOnlyUI]
		[SerializeField]
		private string m_name;

		[SerializeField]
		private int m_prioridad;

		private IPanelOfModel m_PanelOfModel;

		public int prioridad => m_prioridad;

		public ModificableDeBool activadoModificable => m_activadoModificable;

		public bool activado
		{
			get
			{
				return m_activadoModificable.And(m_puedeUsarse);
			}
			set
			{
				m_puedeUsarse = value;
			}
		}

		public IPanelOfModel PanelOfModel => m_PanelOfModel;

		public float maxUseDistance => m_maxUseDistance;

		public string overrideUseMessage => m_overrideUseMessage;

		public bool puedeUsarse
		{
			get
			{
				if (activado && !m_PanelOfModel.isShowing)
				{
					return m_PanelOfModel.CanShow();
				}
				return false;
			}
			set
			{
				activado = value;
			}
		}

		public bool UseMessages => false;

		public event Action<Transform> onUsado;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PanelOfModel = GetComponent<IPanelOfModel>();
			UpdateName();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.changed += Idioma_changed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<ConfiguracionGeneralDeIdioma>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.changed -= Idioma_changed;
			}
		}

		private void Idioma_changed(ConfiguracionGeneralDeIdioma.Config.Idioma config, string last, string current)
		{
			UpdateName();
		}

		public void UpdateName()
		{
			if (string.IsNullOrEmpty(m_panelName))
			{
				m_name = base.name;
			}
			else
			{
				m_name = m_panelName;
			}
			if (Application.isPlaying)
			{
				m_name = m_name.GetLocalizedText();
			}
		}

		public string GetName()
		{
			if (!Application.isPlaying)
			{
				UpdateName();
			}
			return m_name;
		}

		public void OnUsado(Transform actor)
		{
			if (m_PanelOfModel.CurrentModelObjectAndState(out var changed) != null)
			{
				if (changed)
				{
					m_PanelOfModel.Clear();
				}
				if (!m_PanelOfModel.isBinded)
				{
					m_PanelOfModel.CrearYDibujar();
				}
				else
				{
					m_PanelOfModel.Show();
				}
				this.onUsado?.Invoke(actor);
			}
		}

		GameObject IUsable.gameObject => base.gameObject;

		void IUsable.SendMessage(string methodName)
		{
			SendMessage(methodName);
		}

		void IUsable.SendMessage(string methodName, object value)
		{
			SendMessage(methodName, value);
		}

		void IUsable.SendMessage(string methodName, SendMessageOptions options)
		{
			SendMessage(methodName, options);
		}

		void IUsable.SendMessage(string methodName, object value, SendMessageOptions options)
		{
			SendMessage(methodName, value, options);
		}

		void IUsable.SendMessageUpwards(string methodName)
		{
			SendMessageUpwards(methodName);
		}

		void IUsable.SendMessageUpwards(string methodName, object value)
		{
			SendMessageUpwards(methodName, value);
		}

		void IUsable.SendMessageUpwards(string methodName, SendMessageOptions options)
		{
			SendMessageUpwards(methodName, options);
		}

		void IUsable.SendMessageUpwards(string methodName, object value, SendMessageOptions options)
		{
			SendMessageUpwards(methodName, value, options);
		}

		void IUsable.BroadcastMessage(string methodName)
		{
			BroadcastMessage(methodName);
		}

		void IUsable.BroadcastMessage(string methodName, object parameter)
		{
			BroadcastMessage(methodName, parameter);
		}

		void IUsable.BroadcastMessage(string methodName, SendMessageOptions options)
		{
			BroadcastMessage(methodName, options);
		}

		void IUsable.BroadcastMessage(string methodName, object parameter, SendMessageOptions options)
		{
			BroadcastMessage(methodName, parameter, options);
		}

		bool IUsable.enabled => base.enabled;
	}
}
