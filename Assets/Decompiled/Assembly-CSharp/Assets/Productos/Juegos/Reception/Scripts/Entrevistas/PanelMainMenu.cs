using System;
using System.Collections;
using Assets.Base.Plugins.Runtime;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Eventos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders.Abstracts;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.General.UI;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Scenes;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	public class PanelMainMenu : PanelBaseSingleModel<EntrevistaMainMenuModelo>
	{
		private bool m_flagStart;

		private bool m_flagStartSingle;

		private bool m_flagStartDesinger;

		[SerializeField]
		private GameObject m_PcOverScreen;

		[SerializeField]
		private PanelNewGameMenu m_PanelNewGameMenu;

		[SerializeField]
		private ShadersWarmUpDialog m_ShadersWarmUpDialog;

		[SerializeField]
		private Canvas m_LanCanvas;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PcOverScreen.SetActive(value: false);
			SaveLoadCharacters.defaultProtraitTexture = Singleton<SMAGameController>.instance.defaultFemaleProtraitTexture;
			m_model.continueClicked += M_model_continueClicked;
			m_model.startClicked += M_model_startClicked;
			m_model.singleClicked += M_model_singleClicked;
			m_model.designerClicked += M_model_designerClicked;
			m_model.onWarmUpShaders += M_model_onWarmUpShaders;
			PlayerPrefs.SetString("SingleModelSelected", string.Empty);
			PlayerPrefs.SetString("SelectedNPCFromCampaing", string.Empty);
			PlayerPrefs.SetInt("ModoDeJuego", 0);
			m_LanCanvas.GetComponentInChildren<TMP_Dropdown>().onValueChanged.AddListener(RefreshPanelLanguage);
		}

		private void RefreshPanelLanguage(int dropdownValue)
		{
			StartCoroutine(RefreshPanelLanguageRutine());
		}

		private IEnumerator RefreshPanelLanguageRutine()
		{
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			Clear();
			while (Singleton<LocalizationLoader>.instance.isLoading)
			{
				yield return null;
			}
			yield return null;
			yield return null;
			CrearYDibujar();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_dibujarOnStart = false;
			if (Singleton<LocalizationLoader>.instance.isLoading)
			{
				StartCoroutine(WaitForLangRutine());
			}
			else
			{
				CrearYDibujar();
			}
		}

		private IEnumerator WaitForLangRutine()
		{
			while (Singleton<LocalizationLoader>.instance.isLoading)
			{
				yield return null;
			}
			CrearYDibujar();
		}

		private void M_model_onWarmUpShaders(EntrevistaMainMenuModelo obj)
		{
			m_ShadersWarmUpDialog?.DoWarmUp();
		}

		protected override void OnShowed()
		{
			base.OnShowed();
			m_PcOverScreen.SetActive(value: true);
			if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11 && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D12 && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Vulkan)
			{
				ErrorDialog errorDialog = Singleton<ModalWindow>.instance.MostrarErrorDialog();
				errorDialog.pregunta.text = "This game requires Direct3D11.";
				errorDialog.aceptar.onClick.AddListener(delegate
				{
					Application.Quit();
				});
			}
		}

		protected override void OnHided()
		{
			base.OnHided();
			m_PcOverScreen.SetActive(value: false);
		}

		private void M_model_singleClicked(EntrevistaMainMenuModelo obj)
		{
			m_flagStartSingle = true;
		}

		private void M_model_designerClicked(EntrevistaMainMenuModelo obj)
		{
			m_flagStartDesinger = true;
		}

		private void M_model_startClicked(EntrevistaMainMenuModelo obj)
		{
			m_flagStart = true;
		}

		private void Update()
		{
			if (m_flagStart)
			{
				m_flagStart = false;
				m_LanCanvas.gameObject.SetActive(value: false);
				m_PanelNewGameMenu.CrearYDibujar();
				m_PanelNewGameMenu.onPanelHidden -= M_PanelNewGameMenu_onPanelHidden;
				m_PanelNewGameMenu.onPanelHidden += M_PanelNewGameMenu_onPanelHidden;
			}
			else if (m_flagStartSingle)
			{
				m_flagStartSingle = false;
				m_LanCanvas.gameObject.SetActive(value: false);
				PortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarPortraitsDialog();
				diag.panelDePortraits.portraitsModel.staring += delegate(PortraitsModelBase<MultipleValorElemento<string, bool>> model)
				{
					if (model.protraitsDisponibles.ContieneIndex(model.currentSelected))
					{
						LoadSingle(diag, model);
					}
					else
					{
						Singleton<ModalWindow>.instance.Clear(diag);
					}
				};
				diag.panelDePortraits.portraitsModel.canceling += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
					m_LanCanvas.gameObject.SetActive(value: true);
				};
			}
			else
			{
				if (!m_flagStartDesinger)
				{
					return;
				}
				m_flagStartDesinger = false;
				m_LanCanvas.gameObject.SetActive(value: false);
				PortraitsDialog diag2 = Singleton<ModalWindow>.instance.MostrarPortraitsDialog();
				diag2.panelDePortraits.portraitsModel.bindig += delegate(BindableModel model)
				{
					((PortraitsModel)model).protraitsDisponibles.Insert(0, new MultipleValorElemento<string, bool>(string.Empty, Item2: false));
				};
				diag2.panelDePortraits.portraitsModel.staring += delegate(PortraitsModelBase<MultipleValorElemento<string, bool>> model)
				{
					if (model.protraitsDisponibles.ContieneIndex(model.currentSelected))
					{
						LoadDesinger(diag2, model);
					}
					else
					{
						Singleton<ModalWindow>.instance.Clear(diag2);
					}
				};
				diag2.panelDePortraits.portraitsModel.canceling += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag2);
					m_LanCanvas.gameObject.SetActive(value: true);
				};
			}
		}

		private void M_PanelNewGameMenu_onPanelHidden()
		{
			m_PanelNewGameMenu.onPanelHidden -= M_PanelNewGameMenu_onPanelHidden;
			m_LanCanvas.gameObject.SetActive(value: true);
		}

		[Obsolete("", true)]
		private void LoadStart(NewGameInputDialog inputDialog)
		{
			UnloadMainLoadEmptyEntrevista(null, delegate
			{
				string text = inputDialog.inputField.text;
				int nivelInicial = Mathf.Clamp(Mathf.RoundToInt(inputDialog.slider.value), 1, 10) - 1;
				Singleton<ModalWindow>.instance.ClearAll();
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidOperationException("nombre de jugador invalido");
				}
				Singleton<ConfiguracionGeneralUsuario>.instance.playerName = text;
				GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("UserName", crear: true).AddData("UserName", text);
				PiscinasDeEventosDeEntrevista.SetNivelInicial(nivelInicial);
			});
		}

		private void LoadSingle(PortraitsDialog dialog, PortraitsModelBase<MultipleValorElemento<string, bool>> model)
		{
			UnloadMainLoadSingleEntrevista(GlobalSingletonV2<MemoriaJson>.instance.LoadFromDiskMasReciente, delegate
			{
				string item = model.protraitsDisponibles[model.currentSelected].item1;
				Singleton<ModalWindow>.instance.ClearAll();
				if (string.IsNullOrWhiteSpace(item))
				{
					throw new InvalidOperationException("nombre de Modelo invalido");
				}
				PlayerPrefs.SetString("SingleModelSelected", item);
				PlayerPrefs.SetInt("ModoDeJuego", 1);
				try
				{
					Singleton<ConfiguracionGeneralUsuario>.instance.playerName = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("UserName", crear: true).FindData("UserName", "Mr fag");
				}
				catch (Exception exception)
				{
					Debug.LogError("Error cargando nombre de hero del savegame mas reciente", this);
					Debug.LogException(exception, this);
				}
			});
		}

		private void LoadDesinger(PortraitsDialog dialog, PortraitsModelBase<MultipleValorElemento<string, bool>> model)
		{
			UnloadMainLoadDesigner(null, delegate
			{
				string item = model.protraitsDisponibles[model.currentSelected].item1;
				Singleton<ModalWindow>.instance.ClearAll();
				PlayerPrefs.SetString("SingleModelSelected", item);
				try
				{
					Singleton<ConfiguracionGeneralUsuario>.instance.playerName = "Mr Floting Orbe";
				}
				catch (Exception exception)
				{
					Debug.LogError("Error cargando nombre de hero del savegame mas reciente", this);
					Debug.LogException(exception, this);
				}
			});
		}

		private void UnloadMainLoadEmptyEntrevista(Action extraFunction, Action extraFunction2)
		{
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 2;
			pedido.doLoadOrDoUnload = false;
			pedido.onPedidoFinalizado += delegate
			{
				extraFunction?.Invoke();
				extraFunction2?.Invoke();
				SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
				SceneLoader.Pedido pedido3 = SceneLoader.Pedido.@default;
				SceneLoader.Pedido pedido4 = SceneLoader.Pedido.@default;
				pedido2.scene.index = 10;
				pedido2.doLoadOrDoUnload = true;
				pedido3.scene.index = 3;
				pedido3.doLoadOrDoUnload = true;
				pedido4.scene.index = 4;
				pedido4.doLoadOrDoUnload = true;
				Singleton<SceneLoader>.instance.AddPedido(pedido2);
				Singleton<SceneLoader>.instance.AddPedido(pedido3);
				Singleton<SceneLoader>.instance.AddPedido(pedido4);
			};
			Singleton<SceneLoader>.instance.AddPedido(pedido);
		}

		private void UnloadMainLoadSingleEntrevista(Action extraFunction, Action extraFunction2)
		{
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 2;
			pedido.doLoadOrDoUnload = false;
			pedido.onPedidoFinalizado += delegate
			{
				extraFunction?.Invoke();
				extraFunction2?.Invoke();
				SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
				SceneLoader.Pedido pedido3 = SceneLoader.Pedido.@default;
				SceneLoader.Pedido pedido4 = SceneLoader.Pedido.@default;
				pedido2.scene.index = 10;
				pedido2.doLoadOrDoUnload = true;
				pedido3.scene.index = 3;
				pedido3.doLoadOrDoUnload = true;
				pedido4.scene.index = 6;
				pedido4.doLoadOrDoUnload = true;
				Singleton<SceneLoader>.instance.AddPedido(pedido2);
				Singleton<SceneLoader>.instance.AddPedido(pedido3);
				Singleton<SceneLoader>.instance.AddPedido(pedido4);
			};
			Singleton<SceneLoader>.instance.AddPedido(pedido);
		}

		private void UnloadMainLoadDesigner(Action extraFunction, Action extraFunction2)
		{
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 2;
			pedido.doLoadOrDoUnload = false;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
			pedido2.scene.index = 1;
			pedido2.doLoadOrDoUnload = false;
			pedido2.onPedidoFinalizado += delegate
			{
				extraFunction?.Invoke();
				extraFunction2?.Invoke();
				Type loaderType = GetLoaderDeNivelDeOficina.Designer(1);
				Singleton<ActividadesManager>.instance.StartActividad("Designer", loaderType);
			};
			Singleton<SceneLoader>.instance.AddPedido(pedido2);
		}

		private void UnloadMainLoadEmptyOfficeActivity(Action extraFunction, Action extraFunction2)
		{
			SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
			pedido.scene.index = 2;
			pedido.doLoadOrDoUnload = false;
			Singleton<SceneLoader>.instance.AddPedido(pedido);
			SceneLoader.Pedido pedido2 = SceneLoader.Pedido.@default;
			pedido2.scene.index = 1;
			pedido2.doLoadOrDoUnload = false;
			pedido2.onPedidoFinalizado += delegate
			{
				extraFunction?.Invoke();
				extraFunction2?.Invoke();
				Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
				Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType, delegate(IActividadLoader loaderInstance)
				{
					((ITValleActividadEnNuevoHorarioLoader)loaderInstance).flagDontChangeTime = true;
				});
			};
			Singleton<SceneLoader>.instance.AddPedido(pedido2);
		}

		private void M_model_continueClicked(EntrevistaMainMenuModelo obj)
		{
			UnloadMainLoadEmptyOfficeActivity(GlobalSingletonV2<MemoriaJson>.instance.LoadFromDiskDefaultFile, delegate
			{
				Singleton<ConfiguracionGeneralUsuario>.instance.playerName = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("UserName", crear: true).FindData("UserName", "Mr fag");
			});
		}
	}
}
