using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.TValle.IU.Runtime.Drawing.Abstracts
{
	public abstract class GenericUserPanelBase : AplicableBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		public bool showCursor = true;

		public bool ignorePointerEnter;

		public bool disablePlayerInputs;

		private object m_Model;

		private object m_buttonModel;

		[SerializeField]
		[ReadOnlyUI]
		private IUIPanel m_panel;

		[SerializeField]
		[ReadOnlyUI]
		private List<BotonElementBase> m_botones;

		[SerializeReference]
		private ModificadorDeBool m_cursorHideMod;

		[SerializeReference]
		private ModificadorDeBool m_cursorOverPanel;

		[SerializeReference]
		private ModificadorDeBool m_playerInputMod;

		public bool isBinded => m_Model != null;

		public object model => m_Model;

		public object buttonModel => m_buttonModel;

		public IReadOnlyList<BotonElementBase> botones => m_botones;

		public IUIPanel panel => m_panel;

		public bool panelExiste => (UnityEngine.Object)m_panel != null;

		public bool isShowing
		{
			get
			{
				if (panelExiste && isBinded)
				{
					return m_panel?.transform?.gameObject?.activeInHierarchy == true;
				}
				return false;
			}
		}

		public abstract Transform target { get; }

		public event Action<GenericUserPanelBase> binding;

		public event Action<GenericUserPanelBase> binded;

		public event Action<GenericUserPanelBase> showed;

		public event Action<GenericUserPanelBase> hided;

		public event Action<GenericUserPanelBase> clearing;

		public event Action<GenericUserPanelBase> cleared;

		public bool Bind(object modelo, object buttonModelo = null, DibujadorDynamico.ExtraData extraData = null)
		{
			if (isBinded)
			{
				throw new InvalidOperationException();
			}
			if (modelo == null)
			{
				throw new ArgumentNullException("modelo", "modelo null reference.");
			}
			Binding();
			this.binding?.Invoke(this);
			m_Model = modelo;
			m_buttonModel = buttonModelo;
			if (modelo is ICustomDrawingModel)
			{
				m_panel = ((ICustomDrawingModel)modelo).Draw(target);
			}
			else
			{
				m_panel = DibujadorDynamico.instance.DibujarPanel(modelo, target, ref extraData);
			}
			if (m_panel == null)
			{
				Clear();
				return false;
			}
			if (buttonModelo != null)
			{
				m_botones = DibujadorDynamico.instance.AddBotones(buttonModelo, m_panel, ref extraData);
			}
			else
			{
				DibujadorDynamico.instance.HideBotonesDePanel(m_panel);
			}
			if (modelo is ICustomDrawingModel)
			{
				((ICustomDrawingModel)modelo).SetControlesAPanel(m_panel, Clear, Hide);
			}
			else
			{
				DibujadorDynamico.instance.SetControlesAPanel(m_panel, modelo, extraData, Clear, Hide);
			}
			DibujadorDynamico.instance.BindPanel(m_panel, modelo);
			m_cursorHideMod = Singleton<ConfiguracionGeneralDeMouse>.instance.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
			m_cursorOverPanel = Singleton<ConfiguracionGeneralDeInputs>.instance.cursorOverUIElement.ObtenerModificadorNotNull(this);
			m_playerInputMod = Singleton<PlayerInputProxy>.instance.activoModificableOverallAND.ObtenerModificadorNotNull(this);
			Binded();
			this.binded?.Invoke(this);
			Show();
			return true;
		}

		protected abstract void Binding();

		protected abstract void Binded();

		public void ActualizarValoresDeModelo()
		{
			ActualizarValoresDeModelo(m_Model);
		}

		public void ActualizarValoresDeModelo(object Model)
		{
			if (!isBinded)
			{
				throw new InvalidOperationException();
			}
			if (Model is ICustomDrawingModel)
			{
				((ICustomDrawingModel)Model).SetValoresAModelo(m_panel);
			}
			else
			{
				DibujadorDynamico.instance.SetValoresAModelo(Model, m_panel);
			}
		}

		public void ActualizarValoresDePanel()
		{
			if (!isBinded)
			{
				throw new InvalidOperationException();
			}
			if (m_Model is ICustomDrawingModel)
			{
				((ICustomDrawingModel)m_Model).SetValoresAPanel(m_panel, silenced: true);
			}
			else
			{
				DibujadorDynamico.instance.SetValoresAPanel(m_panel, m_Model, silenced: true);
			}
		}

		void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
		{
			if (m_cursorOverPanel != null)
			{
				m_cursorOverPanel.valor.valor = !ignorePointerEnter;
			}
		}

		void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
		{
			if (m_cursorOverPanel != null)
			{
				m_cursorOverPanel.valor.valor = false;
			}
		}

		public virtual void Show()
		{
			m_panel?.transform.gameObject.SetActive(value: true);
			if (m_cursorHideMod != null)
			{
				m_cursorHideMod.valor.valor = !showCursor;
			}
			if (m_playerInputMod != null)
			{
				m_playerInputMod.valor.valor = !disablePlayerInputs;
			}
			Showed();
			this.showed?.Invoke(this);
		}

		public virtual void Hide()
		{
			m_panel?.transform.gameObject.SetActive(value: false);
			if (m_cursorHideMod != null)
			{
				m_cursorHideMod.valor.valor = true;
			}
			if (m_cursorOverPanel != null)
			{
				m_cursorOverPanel.valor.valor = false;
			}
			if (m_playerInputMod != null)
			{
				m_playerInputMod.valor.valor = true;
			}
			Hided();
			this.hided?.Invoke(this);
		}

		protected virtual void Showed()
		{
		}

		protected virtual void Hided()
		{
		}

		public void Clear()
		{
			if (isShowing)
			{
				Hide();
			}
			bool flag = false;
			if (panelExiste)
			{
				Clearing();
				this.clearing?.Invoke(this);
				UnityEngine.Object.Destroy(m_panel.transform.gameObject);
				flag = true;
			}
			m_panel = null;
			foreach (BotonElementBase botone in m_botones)
			{
				if (botone != null)
				{
					UnityEngine.Object.Destroy(botone.gameObject);
				}
			}
			m_botones.Clear();
			m_Model = null;
			m_buttonModel = null;
			m_cursorHideMod?.TryRemoverDeOwner();
			m_cursorHideMod = null;
			m_playerInputMod?.TryRemoverDeOwner();
			m_playerInputMod = null;
			m_cursorOverPanel?.TryRemoverDeOwner();
			m_cursorOverPanel = null;
			if (flag)
			{
				Cleared();
				this.cleared?.Invoke(this);
			}
		}

		protected abstract void Clearing();

		protected abstract void Cleared();

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Clear();
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Show",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			Show();
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Hide",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			Hide();
		}
	}
}
