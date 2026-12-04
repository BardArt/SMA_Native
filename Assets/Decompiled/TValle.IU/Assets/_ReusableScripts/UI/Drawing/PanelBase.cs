using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing
{
	public abstract class PanelBase : AplicableBehaviour, IPanelOfModel
	{
		[SerializeField]
		protected bool m_negarSiEstaEnConversacion;

		[SerializeField]
		protected bool m_dibujarOnStart;

		[SerializeField]
		private bool m_canShow = true;

		[NonSerialized]
		private object m_lastModel;

		private GenericUserPanelBase m_userPanelV2;

		[SerializeField]
		private ModificableDeBool m_canShowModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		private Dictionary<string, float> m_scrollValuesDePanels = new Dictionary<string, float>();

		[NonSerialized]
		private object m_lastDrawnModel;

		private Coroutine m_ReEnableRaycasterRutine;

		public bool dibujando => isShowing;

		[Obsolete("", true)]
		public GenericUserPanelBase genericUserPanel => null;

		protected IUIPanel UIPanel => m_userPanelV2.panel;

		public bool canShow => m_canShowModificable.And(m_canShow);

		public ModificableDeBool canShowModificable => m_canShowModificable;

		public bool isShowing => m_userPanelV2?.isShowing == true;

		public bool isBinded => m_userPanelV2?.isBinded == true;

		GenericUserPanelBase IPanelOfModel.genericUserPanel
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public event Action<PanelBase> onHiddenBase;

		public event Action onPanelHidden;

		protected abstract object ObtenerModeloAUsar(bool esParaDibujar);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_userPanelV2 = GetComponent<GenericUserPanelBase>();
			m_userPanelV2.binding += M_userPanel_binding;
			m_userPanelV2.binded += M_userPanel_binded;
			m_userPanelV2.showed += M_userPanel_showed;
			m_userPanelV2.hided += M_userPanel_hided;
			m_userPanelV2.clearing += M_userPanel_clearing;
			m_userPanelV2.cleared += M_userPanel_cleared;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_dibujarOnStart)
			{
				CrearYDibujar();
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_userPanelV2 != null)
			{
				m_userPanelV2.binding -= M_userPanel_binding;
				m_userPanelV2.binded -= M_userPanel_binded;
				m_userPanelV2.showed -= M_userPanel_showed;
				m_userPanelV2.hided -= M_userPanel_hided;
				m_userPanelV2.cleared -= M_userPanel_cleared;
				m_userPanelV2.cleared -= M_userPanel_cleared;
			}
		}

		private void M_userPanel_binding(GenericUserPanelBase obj)
		{
			OnBinding();
			(ObtenerModeloAUsar(esParaDibujar: false) as IModeloBindableOnUIPanel)?.Bindig();
		}

		private void M_userPanel_binded(GenericUserPanelBase obj)
		{
			OnBinded();
			(ObtenerModeloAUsar(esParaDibujar: false) as IModeloBindableOnUIPanel)?.Binded(obj.panel);
		}

		private void M_userPanel_showed(GenericUserPanelBase obj)
		{
			OnShowed();
		}

		private void M_userPanel_hided(GenericUserPanelBase obj)
		{
			OnHided();
			this.onHiddenBase?.Invoke(this);
			this.onPanelHidden?.Invoke();
		}

		private void M_userPanel_clearing(GenericUserPanelBase obj)
		{
			OnClearing();
			(ObtenerModeloAUsar(esParaDibujar: false) as IModeloBindableOnUIPanel)?.Clearing();
		}

		private void M_userPanel_cleared(GenericUserPanelBase obj)
		{
			OnCleared();
			(ObtenerModeloAUsar(esParaDibujar: false) as IModeloBindableOnUIPanel)?.Cleared();
		}

		public void DisableRaycaster(float duration)
		{
			GraphicRaycaster componentInChildren = GetComponentInChildren<GraphicRaycaster>();
			if (!(componentInChildren != null))
			{
				return;
			}
			componentInChildren.enabled = false;
			if (duration > 0f)
			{
				if (m_ReEnableRaycasterRutine != null)
				{
					StopCoroutine(m_ReEnableRaycasterRutine);
				}
				m_ReEnableRaycasterRutine = StartCoroutine(ReEnableRaycasterRutine(duration, componentInChildren));
			}
		}

		public void EnableRaycaster()
		{
			if (m_ReEnableRaycasterRutine != null)
			{
				StopCoroutine(m_ReEnableRaycasterRutine);
			}
			GraphicRaycaster componentInChildren = GetComponentInChildren<GraphicRaycaster>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = true;
			}
		}

		private IEnumerator ReEnableRaycasterRutine(float duration, GraphicRaycaster raycaster)
		{
			yield return new WaitForSeconds(duration);
			if (raycaster != null)
			{
				raycaster.enabled = true;
			}
			m_ReEnableRaycasterRutine = null;
		}

		protected virtual void OnBinding()
		{
		}

		protected virtual void OnBinded()
		{
		}

		protected virtual void OnShowed()
		{
		}

		protected virtual void OnHided()
		{
		}

		protected virtual void OnClearing()
		{
		}

		protected virtual void OnCleared()
		{
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Dibujar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			CrearYDibujar();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar Modelo",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			ActualizarValoresDeModelo();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar Panel",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			ActualizarValoresDePanel();
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Clear",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
			Clear();
		}

		protected int? ClearSubModelo(object subModelo, IUIPanel panelDeSubModelo, IUIPanel parentPanel)
		{
			int? result = null;
			IModeloBindableOnUIPanel obj = subModelo as IModeloBindableOnUIPanel;
			obj?.Clearing();
			if (panelDeSubModelo?.transform?.gameObject != null)
			{
				result = panelDeSubModelo.transform.GetSiblingIndex();
				UnityEngine.Object.Destroy(panelDeSubModelo.transform.gameObject);
			}
			obj?.Cleared();
			return result;
		}

		protected void SaveScrollValue(string subPanelFieldName)
		{
			IUIPanel iUIPanel = null;
			if (UIPanel.elementoPorModelo.TryGetValue(subPanelFieldName, out var value))
			{
				iUIPanel = value as IUIPanel;
			}
			if (iUIPanel != null)
			{
				if (!m_scrollValuesDePanels.ContainsKey(subPanelFieldName))
				{
					m_scrollValuesDePanels.Add(subPanelFieldName, iUIPanel.scrollbar?.value ?? 1f);
				}
				else
				{
					m_scrollValuesDePanels[subPanelFieldName] = iUIPanel.scrollbar?.value ?? 1f;
				}
			}
		}

		protected void LoadScrollValue(string subPanelFieldName, int waitFrames)
		{
			IUIPanel subPane = null;
			if (UIPanel.elementoPorModelo.TryGetValue(subPanelFieldName, out var value))
			{
				subPane = value as IUIPanel;
			}
			StartCoroutine(LoadScrollValueRutine(subPane, subPanelFieldName, waitFrames));
		}

		private IEnumerator LoadScrollValueRutine(IUIPanel subPane, string subPanelFieldName, int waitFrames)
		{
			WaitForEndOfFrame w = new WaitForEndOfFrame();
			for (int i = 0; i < waitFrames; i++)
			{
				yield return w;
			}
			if (subPane != null && m_scrollValuesDePanels.TryGetValue(subPanelFieldName, out var value) && subPane.scrollbar != null)
			{
				subPane.scrollbar.value = value;
			}
		}

		protected void ReDrawSubModelo(object subModel, string subPanelFieldName, ref IUIPanel panelDeSubModelo, IUIPanel parentPanel, Transform targetPanel)
		{
			int? index = null;
			if (panelDeSubModelo != null)
			{
				index = ClearSubModelo(subModel, panelDeSubModelo, parentPanel);
			}
			if (subModel != null)
			{
				IModeloBindableOnUIPanel modeloBindableOnUIPanel = subModel as IModeloBindableOnUIPanel;
				DibujadorDynamico.ExtraData extraData = null;
				modeloBindableOnUIPanel?.Bindig();
				panelDeSubModelo = DibujadorDynamico.instance.DibujarPanel(subModel, targetPanel, ref extraData, null, null, index);
				if (panelDeSubModelo != null)
				{
					DibujadorDynamico.instance.AddBotones(subModel, panelDeSubModelo, ref extraData);
					DibujadorDynamico.instance.SetControlesAPanel(panelDeSubModelo, subModel, extraData);
					DibujadorDynamico.instance.BindSubPanel(panelDeSubModelo, parentPanel, subPanelFieldName);
					parentPanel.ReplaceElemento(panelDeSubModelo);
					modeloBindableOnUIPanel?.Binded(panelDeSubModelo);
				}
			}
		}

		public void Clear()
		{
			m_userPanelV2.Clear();
		}

		public void Show()
		{
			m_userPanelV2.Show();
		}

		public void Hide()
		{
			m_userPanelV2.Hide();
		}

		public void CrearYDibujar(DibujadorDynamico.ExtraData extraData = null)
		{
			if (m_negarSiEstaEnConversacion && DialogueManager.IsConversationActive)
			{
				Clear();
			}
			else if (m_canShowModificable.And(CanShow()))
			{
				if (isBinded)
				{
					Clear();
				}
				m_lastDrawnModel = ObtenerModeloAUsar(esParaDibujar: true);
				m_userPanelV2.Bind(m_lastDrawnModel, m_lastDrawnModel, extraData);
			}
		}

		public virtual bool CanShow()
		{
			return canShow;
		}

		public object CurrentModelObjectAndState(out bool changed)
		{
			object obj = ObtenerModeloAUsar(esParaDibujar: false);
			changed = m_lastModel != obj;
			m_lastModel = obj;
			return m_lastModel;
		}

		public object GetLastDrawModel()
		{
			return m_lastDrawnModel;
		}

		public void ActualizarValoresDeModelo()
		{
			if (isBinded)
			{
				m_userPanelV2.ActualizarValoresDeModelo();
			}
		}

		public void ActualizarValoresDeModelo(object Model)
		{
			if (isBinded)
			{
				m_userPanelV2.ActualizarValoresDeModelo(Model);
			}
		}

		public void ActualizarValoresDePanel()
		{
			if (isBinded)
			{
				m_userPanelV2.ActualizarValoresDePanel();
			}
		}
	}
}
