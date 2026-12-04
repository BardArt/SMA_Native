using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using TMPro;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Globales
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class PanelGameOptions : PanelBaseSingleModel<Options>
	{
		public GraphicsModel currentGraphicsModel;

		public InputsModel currentInputsModel;

		public KeyBindsModel currentKeyBindsModel;

		public AudioModel currentAudioModel;

		public GameplayModel currentGameplayModel;

		public GuideModel currentGuideModel;

		public SupportModel currentSupportModel;

		public TroubleshootingModel currentTroubleshootingModel;

		public CheatsModel currentCheatsModel;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_waitingConfirmation;

		private IUIPanel m_currentConfigPanel;

		private SeccionesDeConfiguracion.Sections? m_currentSection;

		public event Action<PanelGameOptions> onGoingBackToMainMenu;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (Singleton<ConfiguracionGeneralDeGraficos>.instance.primeraVez)
			{
				CrearYDibujar();
				SeccionesDeConfiguracion_opccionClicked(m_model.seccionesDeConfiguracion, SeccionesDeConfiguracion.Sections.graphics);
			}
		}

		public override bool CanShow()
		{
			if (base.CanShow())
			{
				if (!Singleton<ModalWindow>.IsInScene)
				{
					return true;
				}
				return !Singleton<ModalWindow>.instance.isShowing;
			}
			return false;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_model.seccionesDeConfiguracion.opccionClicked += SeccionesDeConfiguracion_opccionClicked;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_model != null)
			{
				m_model.seccionesDeConfiguracion.opccionClicked -= SeccionesDeConfiguracion_opccionClicked;
			}
		}

		protected override void OnBinding()
		{
			base.OnBinding();
			ClearAll();
		}

		protected override void OnHided()
		{
			base.OnHided();
			ClearAll();
		}

		private void ClearAll()
		{
			ClearConfigPanel();
			m_currentSection = null;
			m_waitingConfirmation = false;
		}

		private void Quit()
		{
			Application.Quit();
		}

		public void MainMenuGO()
		{
			this.onGoingBackToMainMenu?.Invoke(this);
		}

		private void SeccionesDeConfiguracion_opccionClicked(SeccionesDeConfiguracion arg1, SeccionesDeConfiguracion.Sections arg2)
		{
			if (!m_waitingConfirmation && (!m_currentSection.HasValue || m_currentSection != arg2))
			{
				switch (arg2)
				{
				case SeccionesDeConfiguracion.Sections.exit:
					Invoke("Quit", 0f);
					return;
				case SeccionesDeConfiguracion.Sections.mainMenu:
					Invoke("MainMenuGO", 0f);
					return;
				}
				m_currentSection = arg2;
				IUIPanel iUIPanel = base.UIPanel?.elementoPorModelo["seccionesDeConfiguracion"] as IUIPanel;
				TextMeshProUGUI textMeshProUGUI = ((arg2 switch
				{
					SeccionesDeConfiguracion.Sections.graphics => iUIPanel?.elementoPorModelo["Graphics"], 
					SeccionesDeConfiguracion.Sections.inputs => iUIPanel?.elementoPorModelo["Inputs"], 
					SeccionesDeConfiguracion.Sections.audio => iUIPanel?.elementoPorModelo["Audio"], 
					SeccionesDeConfiguracion.Sections.gameplay => iUIPanel?.elementoPorModelo["Gameplay"], 
					SeccionesDeConfiguracion.Sections.guide => iUIPanel?.elementoPorModelo["Gudie"], 
					SeccionesDeConfiguracion.Sections.support => iUIPanel?.elementoPorModelo["Support"], 
					SeccionesDeConfiguracion.Sections.troubleshooting => iUIPanel?.elementoPorModelo["Troubleshooting"], 
					SeccionesDeConfiguracion.Sections.cheats => iUIPanel?.elementoPorModelo["Cheats"], 
					SeccionesDeConfiguracion.Sections.mainMenu => iUIPanel?.elementoPorModelo["GoBack"], 
					SeccionesDeConfiguracion.Sections.exit => iUIPanel?.elementoPorModelo["Exit"], 
					SeccionesDeConfiguracion.Sections.keyboardMouse => iUIPanel?.elementoPorModelo["KeyboardMouse"], 
					_ => throw new ArgumentOutOfRangeException(arg2.ToString()), 
				}) as IUIElementoConLabel)?.label;
				(base.UIPanel as IUIPanelConTituloDinamico).title.label.text = (m_model.title = textMeshProUGUI.text);
				object currentForCurrentSection = GetCurrentForCurrentSection();
				ReDraw(currentForCurrentSection);
			}
		}

		public void ReDraw(object currentConfigModel)
		{
			if (currentConfigModel == null)
			{
				ClearConfigPanel();
			}
			else
			{
				ReDrawConfigPanel(currentConfigModel);
			}
		}

		private object GetCurrentForCurrentSection()
		{
			if (!m_currentSection.HasValue)
			{
				return null;
			}
			switch (m_currentSection.Value)
			{
			case SeccionesDeConfiguracion.Sections.graphics:
				return currentGraphicsModel = GraphicsModel.FromCurrentConfig();
			case SeccionesDeConfiguracion.Sections.inputs:
				return currentInputsModel = InputsModel.FromCurrentConfig();
			case SeccionesDeConfiguracion.Sections.keyboardMouse:
				return currentKeyBindsModel = KeyBindsModel.FromCurrentConfig();
			case SeccionesDeConfiguracion.Sections.audio:
				return currentAudioModel = AudioModel.FromCurrentConfig();
			case SeccionesDeConfiguracion.Sections.gameplay:
				return currentGameplayModel = GameplayModel.FromCurrentConfig();
			case SeccionesDeConfiguracion.Sections.guide:
				return currentGuideModel = new GuideModel();
			case SeccionesDeConfiguracion.Sections.support:
				return currentSupportModel = new SupportModel();
			case SeccionesDeConfiguracion.Sections.troubleshooting:
			{
				TroubleshootingModel troubleshootingModel = (currentTroubleshootingModel = new TroubleshootingModel());
				troubleshootingModel.onLoggerOpened += T_onLoggerOpened;
				return troubleshootingModel;
			}
			case SeccionesDeConfiguracion.Sections.cheats:
				return currentCheatsModel = CheatsModel.FromCurrentConfig();
			default:
				throw new ArgumentOutOfRangeException(m_currentSection.Value.ToString());
			}
		}

		private void T_onLoggerOpened(TroubleshootingModel obj)
		{
			Hide();
		}

		private object GetDefaultForCurrentSection()
		{
			if (!m_currentSection.HasValue)
			{
				return null;
			}
			return m_currentSection.Value switch
			{
				SeccionesDeConfiguracion.Sections.graphics => currentGraphicsModel = GraphicsModel.FromDefaultConfig(), 
				SeccionesDeConfiguracion.Sections.inputs => currentInputsModel = InputsModel.FromDefaultConfig(), 
				SeccionesDeConfiguracion.Sections.keyboardMouse => currentKeyBindsModel = KeyBindsModel.FromDefaultConfig(), 
				SeccionesDeConfiguracion.Sections.audio => currentAudioModel = AudioModel.FromDefaultConfig(), 
				SeccionesDeConfiguracion.Sections.gameplay => currentGameplayModel = GameplayModel.FromDefaultConfig(), 
				SeccionesDeConfiguracion.Sections.guide => currentGuideModel = new GuideModel(), 
				SeccionesDeConfiguracion.Sections.support => currentSupportModel = new SupportModel(), 
				SeccionesDeConfiguracion.Sections.troubleshooting => currentTroubleshootingModel = new TroubleshootingModel(), 
				SeccionesDeConfiguracion.Sections.cheats => currentCheatsModel = CheatsModel.FromDefaultConfig(), 
				_ => throw new ArgumentOutOfRangeException(m_currentSection.Value.ToString()), 
			};
		}

		private object GetFromDiskForCurrentSection()
		{
			if (!m_currentSection.HasValue)
			{
				return null;
			}
			return m_currentSection.Value switch
			{
				SeccionesDeConfiguracion.Sections.graphics => currentGraphicsModel = GraphicsModel.FromDiskConfig(), 
				SeccionesDeConfiguracion.Sections.inputs => currentInputsModel = InputsModel.FromDiskConfig(), 
				SeccionesDeConfiguracion.Sections.keyboardMouse => currentKeyBindsModel = KeyBindsModel.FromDiskConfig(), 
				SeccionesDeConfiguracion.Sections.audio => currentAudioModel = AudioModel.FromDiskConfig(), 
				SeccionesDeConfiguracion.Sections.gameplay => currentGameplayModel = GameplayModel.FromDiskConfig(), 
				SeccionesDeConfiguracion.Sections.guide => currentGuideModel = new GuideModel(), 
				SeccionesDeConfiguracion.Sections.support => currentSupportModel = new SupportModel(), 
				SeccionesDeConfiguracion.Sections.troubleshooting => currentTroubleshootingModel = new TroubleshootingModel(), 
				SeccionesDeConfiguracion.Sections.cheats => currentCheatsModel = CheatsModel.FromDiskConfig(), 
				_ => throw new ArgumentOutOfRangeException(m_currentSection.Value.ToString()), 
			};
		}

		private void ClearConfigPanel()
		{
			IModeloBindableOnUIPanel obj = m_model.configuraciones as IModeloBindableOnUIPanel;
			obj?.Clearing();
			if (m_model.configuraciones != null && m_model.configuraciones is IConfiguracionDeUsuarioModelo)
			{
				IConfiguracionDeUsuarioModelo obj2 = (IConfiguracionDeUsuarioModelo)m_model.configuraciones;
				obj2.applying -= ModeloDeConfig_applying;
				obj2.reseting -= ModeloDeConfig_reseting;
				obj2.canceling -= ModeloDeConfig_canceling;
			}
			if (m_currentConfigPanel?.transform?.gameObject != null)
			{
				UnityEngine.Object.Destroy(m_currentConfigPanel.transform.gameObject);
				m_currentConfigPanel = null;
			}
			m_model.configuraciones = null;
			obj?.Cleared();
		}

		private void ReDrawConfigPanel(object subModel)
		{
			ClearConfigPanel();
			if (subModel == null)
			{
				return;
			}
			m_model.configuraciones = subModel;
			IModeloBindableOnUIPanel modeloBindableOnUIPanel = m_model.configuraciones as IModeloBindableOnUIPanel;
			IUIPanel uIPanel = base.UIPanel;
			Transform parentPara = uIPanel.GetParentPara(1);
			DibujadorDynamico.ExtraData extraData = null;
			modeloBindableOnUIPanel?.Bindig();
			m_currentConfigPanel = DibujadorDynamico.instance.DibujarPanel(m_model.configuraciones, parentPara, ref extraData);
			if (m_currentConfigPanel != null)
			{
				DibujadorDynamico.instance.AddBotones(m_model.configuraciones, m_currentConfigPanel, ref extraData);
				DibujadorDynamico.instance.BindSubPanel(m_currentConfigPanel, uIPanel, "configuraciones");
				modeloBindableOnUIPanel?.Binded(m_currentConfigPanel);
				if (m_model.configuraciones != null && m_model.configuraciones is IConfiguracionDeUsuarioModelo)
				{
					IConfiguracionDeUsuarioModelo obj = (IConfiguracionDeUsuarioModelo)m_model.configuraciones;
					obj.applying += ModeloDeConfig_applying;
					obj.reseting += ModeloDeConfig_reseting;
					obj.canceling += ModeloDeConfig_canceling;
				}
			}
		}

		private void ModeloDeConfig_reseting(IConfigModel obj)
		{
			object defaultForCurrentSection = GetDefaultForCurrentSection();
			ReDraw(defaultForCurrentSection);
			if (defaultForCurrentSection is IConfigModel)
			{
				(defaultForCurrentSection as IConfigModel).isDirty = true;
			}
		}

		private void ModeloDeConfig_canceling(IConfigModel obj)
		{
			object currentForCurrentSection = GetCurrentForCurrentSection();
			ReDraw(currentForCurrentSection);
			if (currentForCurrentSection is IConfigModel)
			{
				(currentForCurrentSection as IConfigModel).isDirty = false;
			}
		}

		private void ModeloDeConfig_applying(IConfigModel obj)
		{
			if (obj is IConfiguracionDeUsuarioModelo configuracionDeUsuarioModelo)
			{
				switch (configuracionDeUsuarioModelo.tipo)
				{
				case SeccionesDeConfiguracion.Sections.graphics:
					DibujadorDynamico.instance.SetValoresAModelo(currentGraphicsModel, obj.panel);
					GraphicsModel.SendToConfig(currentGraphicsModel);
					EsperarConfirmacionDeResolucion();
					break;
				case SeccionesDeConfiguracion.Sections.inputs:
					DibujadorDynamico.instance.SetValoresAModelo(currentInputsModel, obj.panel);
					InputsModel.SendToConfig(currentInputsModel);
					Singleton<ConfiguracionGeneralDeInputs>.instance.SaveToDisk();
					ModeloDeConfig_canceling(obj);
					break;
				case SeccionesDeConfiguracion.Sections.keyboardMouse:
					DibujadorDynamico.instance.SetValoresAModelo(currentKeyBindsModel, obj.panel);
					KeyBindsModel.SendToConfig(currentKeyBindsModel);
					Singleton<ConfiguracionGeneralDeInputs>.instance.SaveToDisk();
					ModeloDeConfig_canceling(obj);
					break;
				case SeccionesDeConfiguracion.Sections.audio:
					DibujadorDynamico.instance.SetValoresAModelo(currentAudioModel, obj.panel);
					AudioModel.SendToConfig(currentAudioModel);
					Singleton<ConfiguracionGeneralDeAudio>.instance.SaveToDisk();
					ModeloDeConfig_canceling(obj);
					break;
				case SeccionesDeConfiguracion.Sections.gameplay:
					DibujadorDynamico.instance.SetValoresAModelo(currentGameplayModel, obj.panel);
					GameplayModel.SendToConfig(currentGameplayModel);
					Singleton<ConfiguracionGeneralDeGamePlay>.instance.SaveToDisk();
					ModeloDeConfig_canceling(obj);
					break;
				case SeccionesDeConfiguracion.Sections.guide:
					DibujadorDynamico.instance.SetValoresAModelo(currentGuideModel, obj.panel);
					ModeloDeConfig_canceling(obj);
					break;
				case SeccionesDeConfiguracion.Sections.support:
					DibujadorDynamico.instance.SetValoresAModelo(currentSupportModel, obj.panel);
					ModeloDeConfig_canceling(obj);
					break;
				case SeccionesDeConfiguracion.Sections.troubleshooting:
					DibujadorDynamico.instance.SetValoresAModelo(currentTroubleshootingModel, obj.panel);
					ModeloDeConfig_canceling(obj);
					break;
				case SeccionesDeConfiguracion.Sections.cheats:
					DibujadorDynamico.instance.SetValoresAModelo(currentCheatsModel, obj.panel);
					CheatsModel.SendToConfig(currentCheatsModel);
					Singleton<ConfiguracionGeneralDeCheats>.instance.SaveToDisk();
					ModeloDeConfig_canceling(obj);
					break;
				default:
					throw new ArgumentOutOfRangeException(configuracionDeUsuarioModelo.tipo.ToString());
				}
			}
		}

		private void EsperarConfirmacionDeResolucion()
		{
			m_waitingConfirmation = true;
			ConfirmacionResolutionMiembros confirmacionResolutionMiembros = Singleton<ModalWindow>.instance.MostrarConfirmacionResoulution();
			confirmacionResolutionMiembros.aceptar.onClick.AddListener(OnAceptarResolution);
			confirmacionResolutionMiembros.cancelar.onClick.AddListener(OnCancelResolution);
			confirmacionResolutionMiembros.textCountDown._onZero += TextCountDown__onZero;
		}

		private void OnAceptarResolution()
		{
			m_waitingConfirmation = false;
			try
			{
				Singleton<ConfiguracionGeneralDeGraficos>.instance.SaveToDisk();
				ModeloDeConfig_canceling(currentGraphicsModel);
			}
			finally
			{
				DejarDeEsperarConfirmacionDeResolucion();
			}
		}

		private void OnCancelResolution()
		{
			m_waitingConfirmation = false;
			try
			{
				object fromDiskForCurrentSection = GetFromDiskForCurrentSection();
				ReDraw(fromDiskForCurrentSection);
				currentGraphicsModel.isDirty = false;
				GraphicsModel.SendToConfig(currentGraphicsModel);
			}
			finally
			{
				DejarDeEsperarConfirmacionDeResolucion();
			}
		}

		private void TextCountDown__onZero()
		{
			OnCancelResolution();
		}

		private void DejarDeEsperarConfirmacionDeResolucion()
		{
			Singleton<ModalWindow>.instance.ClearAll();
		}
	}
}
