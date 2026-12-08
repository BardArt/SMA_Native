using System;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles.UI
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class PanelEditorDeAutoRatingProfiles : PanelBaseSingleModel<AutoRatingProfileModel>
	{
		[SerializeField]
		private AutoRatingWraper m_Wraper = new AutoRatingWraper();

		private AutoRatingProfilesEditor m_currentPanel;

		[Obsolete("", true)]
		private AutoRatingProfilePreview m_AutoRatingProfilePreview;

		private bool m_flagUserCanceloElCompletoToSimpleModeAccion;

		private bool m_flagUserIsLoading;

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

		protected override void OnShowed()
		{
			base.OnShowed();
			m_currentPanel.portrait.texture = Singleton<AutoRatingProfilePreview>.instance.renderTexture;
		}

		protected override void OnBinding()
		{
			base.OnBinding();
			ClearAll();
			Singleton<AutoRatingProfilePreview>.instance.Mostrar();
			ResetInterpretacion();
		}

		protected override void OnBinded()
		{
			base.OnBinded();
			m_currentPanel = (AutoRatingProfilesEditor)base.UIPanel;
			m_model.fieldsDeModo = GetModeloDeModo(m_model.modo);
			ReDrawInterpretacionPanel(m_model.fieldsDeModo);
			m_currentPanel.onSave += PanelEditor_onSave;
			m_currentPanel.onLoad += M_currentPanel_onLoad;
			m_currentPanel.onReset += M_currentPanel_onReset;
			m_currentPanel.onModeChanged += M_currentPanel_onModeChanged;
			m_model.onChanged += M_model_onChanged;
		}

		protected override void OnHided()
		{
			base.OnHided();
			if (m_model != null)
			{
				m_model.onChanged -= M_model_onChanged;
			}
			if (m_currentPanel != null)
			{
				m_currentPanel.onSave -= PanelEditor_onSave;
				m_currentPanel.onLoad -= M_currentPanel_onLoad;
				m_currentPanel.onReset -= M_currentPanel_onReset;
				m_currentPanel.onModeChanged -= M_currentPanel_onModeChanged;
			}
			ClearAll();
		}

		private void ResetInterpretacion()
		{
			m_model.fieldsDeModo = null;
			m_Wraper.modo = (m_model.modo = 0);
			m_Wraper.completa = MapaSingleton<MapaSingletonDefaultInterpretacion>.instance.interpretacion;
			m_Wraper.simple = InterpretacionSimple.@default;
			m_Wraper.simple.ConvertirA(ref m_Wraper.completa);
		}

		private void ClearAll()
		{
			ClearInterpretacionPanel();
			m_currentPanel = null;
			m_Wraper.simple = default(InterpretacionSimple);
			m_Wraper.completa = default(InterpretacionCompletaDeFemale);
			if (Singleton<AutoRatingProfilePreview>.IsInScene)
			{
				Singleton<AutoRatingProfilePreview>.instance.Ocultar();
			}
		}

		private void ReDrawInterpretacionPanel(object subModel)
		{
			ClearInterpretacionPanel();
			if (subModel != null)
			{
				Transform parentPara = base.UIPanel.GetParentPara(0);
				DibujadorDynamico.ExtraData extraData = null;
				IUIPanel panel = DibujadorDynamico.instance.DibujarPanel(m_model.fieldsDeModo, parentPara, ref extraData, m_model.GetType().GetField("fieldsDeModo"));
				DibujadorDynamico.instance.SetValoresAPanel(m_currentPanel, m_model, silenced: true);
				DibujadorDynamico.instance.AddListinersToPanel(m_currentPanel, m_model, extraData.todosLosDibujados);
				DibujadorDynamico.instance.AddBotones(m_model.fieldsDeModo, panel, ref extraData);
				DibujadorDynamico.instance.SetControlesAPanel(panel, m_model.fieldsDeModo, extraData, Clear, Hide);
				DibujadorDynamico.instance.BindSubPanel(panel, base.UIPanel, "fieldsDeModo");
				ActualizarPreview(m_currentPanel.currentMode);
			}
		}

		private void ClearInterpretacionPanel()
		{
			GameObject gameObject = m_currentPanel?.GetParentPara(0)?.GetComponentInChildren<IUIPanel>()?.transform?.gameObject;
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private void M_model_onChanged(IUIElementoConValor arg1, AutoRatingProfileModel arg2)
		{
			SavePanelValuesAModelo(m_currentPanel.currentMode);
			ActualizarPreview(m_currentPanel.currentMode);
		}

		private void M_currentPanel_onModeChanged(int arg1, AutoRatingProfilesEditor arg2)
		{
			if (m_flagUserCanceloElCompletoToSimpleModeAccion)
			{
				m_flagUserCanceloElCompletoToSimpleModeAccion = false;
				return;
			}
			int num = arg1 switch
			{
				0 => 1, 
				1 => 0, 
				_ => throw new ArgumentOutOfRangeException(m_currentPanel.currentMode.ToString()), 
			};
			if (!m_flagUserIsLoading && num == 1 && arg1 == 0)
			{
				ConfirmarChangeModeCompleteToSimple(num, arg1);
				return;
			}
			m_flagUserIsLoading = false;
			changeMode(num, arg1);
		}

		private void changeMode(int last, int arg1)
		{
			SavePanelValuesAModelo(last);
			m_model.fieldsDeModo = GetModeloDeModo(arg1);
			ActualizarPreview(arg1);
			SavePanelValuesAModelo(arg1);
			ReDrawInterpretacionPanel(m_model.fieldsDeModo);
			LoadPanelValuesDesdeModelo(arg1);
		}

		private void ConfirmarChangeModeCompleteToSimple(int last, int arg1)
		{
			ConfirmacionMiembros dialog = Singleton<ModalWindow>.instance.MostrarConfirmacion();
			dialog.pregunta.text = "<B>Warning</B>: switching from <B>Complete</B> to <B>Simple</B> mode will wipe out all changes made in <B>Complete</B> mode. Do you still want to go back to <B>Simple</B> mode?";
			dialog.aceptar.onClick.AddListener(delegate
			{
				Singleton<ModalWindow>.instance.Clear(dialog);
				changeMode(last, arg1);
			});
			dialog.cancelar.onClick.AddListener(delegate
			{
				m_flagUserCanceloElCompletoToSimpleModeAccion = true;
				Singleton<ModalWindow>.instance.Clear(dialog);
				m_currentPanel.currentMode = 1;
			});
			dialog.noMostrarOtraVezToggle.interactable = false;
		}

		private void PanelEditor_onSave(string arg1, AutoRatingProfilesEditor arg2)
		{
			if (string.IsNullOrWhiteSpace(arg1))
			{
				ErrorDialog dialog = Singleton<ModalWindow>.instance.MostrarErrorDialog();
				dialog.pregunta.text = "Please set a valid File Name.";
				dialog.aceptar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog);
				});
				return;
			}
			SavePanelValuesAModelo(m_model.modo);
			m_Wraper.modo = m_model.modo;
			RenderTexture renderTexture = Singleton<AutoRatingProfilePreview>.instance.renderTexture;
			bool linear = !GraphicsFormatUtility.IsSRGBFormat(renderTexture.graphicsFormat);
			Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, mipChain: false, linear);
			try
			{
				RenderTexture.active = renderTexture;
				texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
				texture2D.Apply();
				string s = JsonUtility.ToJson(m_Wraper);
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				SaveLoadProfilePortraits.Guardar(arg1, texture2D, bytes);
			}
			finally
			{
				UnityEngine.Object.Destroy(texture2D);
			}
			TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
			temporalInfoDialog.duration = 0.5f;
			temporalInfoDialog.info.text = "Saved...";
		}

		private void M_currentPanel_onLoad(string arg1, AutoRatingProfilesEditor arg2)
		{
			InterpretationPortraitsDialog portraits = Singleton<ModalWindow>.instance.MostrarInterpretationProfilePortraitsDialog();
			portraits.panelDePortraits.portraitsModel.canceling += delegate
			{
				Singleton<ModalWindow>.instance.Clear(portraits);
			};
			portraits.panelDePortraits.portraitsModel.staring += delegate(InterpretationPortraitsModel model)
			{
				Singleton<ModalWindow>.instance.Clear(portraits);
				if (model.disponibles.ContieneIndex(model.currentSelected))
				{
					LoadPortraitFromDisk(model);
				}
			};
		}

		private void LoadPortraitFromDisk(InterpretationPortraitsModel model)
		{
			m_flagUserIsLoading = true;
			LoadProfile(model.disponibles[model.currentSelected].item1);
		}

		public void LoadProfile(string profileName)
		{
			SaveLoadProfilePortraits.Cargar(profileName, out var image, out var extradata);
			m_currentPanel.SetFileName(profileName);
			try
			{
				if (extradata == null || extradata.Length == 0)
				{
					ErrorDialog modal = Singleton<ModalWindow>.instance.MostrarErrorDialog();
					modal.pregunta.text = "Invalid Portrait File";
					modal.aceptar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(modal);
					});
					return;
				}
				string json = Encoding.UTF8.GetString(extradata);
				try
				{
					AutoRatingWraper autoRatingWraper = JsonUtility.FromJson<AutoRatingWraper>(json);
					m_model.modo = (m_Wraper.modo = autoRatingWraper.modo);
					m_Wraper.simple = autoRatingWraper.simple;
					m_Wraper.completa = autoRatingWraper.completa;
					m_model.fieldsDeModo = GetModeloDeModo(m_Wraper.modo);
					if (m_currentPanel.currentMode != m_Wraper.modo)
					{
						m_currentPanel.currentMode = m_Wraper.modo;
					}
					else
					{
						ReDrawInterpretacionPanel(m_model.fieldsDeModo);
					}
				}
				catch (Exception ex)
				{
					ErrorDialog modal2 = Singleton<ModalWindow>.instance.MostrarErrorDialog();
					modal2.pregunta.text = "Invalid Portrait File: " + ex.Message;
					modal2.aceptar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(modal2);
					});
				}
			}
			finally
			{
				UnityEngine.Object.Destroy(image);
			}
		}

		private void M_currentPanel_onReset(string arg1, AutoRatingProfilesEditor arg2)
		{
			ResetInterpretacion();
			m_model.fieldsDeModo = GetModeloDeModo(0);
			if (m_currentPanel != null)
			{
				if (m_currentPanel.currentMode != 0)
				{
					m_currentPanel.currentMode = 0;
				}
				else
				{
					ReDrawInterpretacionPanel(m_model.fieldsDeModo);
				}
			}
			m_currentPanel.SetFileName(string.Empty);
		}

		private void ActualizarPreview(int mode)
		{
			LoaderInterpretacionDeApariencia loaderInterpretacionDeApariencia = Singleton<AutoRatingProfilePreview>.instance.loaderInterpretacionDeApariencia;
			if (loaderInterpretacionDeApariencia == null)
			{
				return;
			}
			if (mode != 0)
			{
				if (mode != 1)
				{
					throw new ArgumentOutOfRangeException(m_currentPanel.currentMode.ToString());
				}
			}
			else
			{
				m_Wraper.simple.ConvertirA(ref m_Wraper.completa);
			}
			loaderInterpretacionDeApariencia.LoadInterpretacion(ref m_Wraper.completa);
			Singleton<AutoRatingProfilePreview>.instance.TakeFrame();
		}

		private object GetModeloDeModo(int modo)
		{
			return modo switch
			{
				0 => m_Wraper.simple, 
				1 => m_Wraper.completa, 
				_ => throw new ArgumentOutOfRangeException(m_currentPanel.currentMode.ToString()), 
			};
		}

		private void SavePanelValuesAModelo(int mode)
		{
			if (m_currentPanel == null)
			{
				return;
			}
			DibujadorDynamico.instance.SetValoresAModelo(m_model, m_currentPanel);
			m_model.modo = mode;
			switch (mode)
			{
			case 0:
				if (m_model.fieldsDeModo != null && m_model.fieldsDeModo is InterpretacionSimple)
				{
					m_Wraper.simple = (InterpretacionSimple)m_model.fieldsDeModo;
				}
				break;
			case 1:
				if (m_model.fieldsDeModo != null && m_model.fieldsDeModo is InterpretacionCompletaDeFemale)
				{
					m_Wraper.completa = (InterpretacionCompletaDeFemale)m_model.fieldsDeModo;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_currentPanel.currentMode.ToString());
			}
		}

		private void LoadPanelValuesDesdeModelo(int mode)
		{
			if (!(m_currentPanel == null))
			{
				switch (mode)
				{
				case 0:
					m_model.fieldsDeModo = m_Wraper.simple;
					break;
				case 1:
					m_model.fieldsDeModo = m_Wraper.completa;
					break;
				default:
					throw new ArgumentOutOfRangeException(m_currentPanel.currentMode.ToString());
				}
				DibujadorDynamico.instance.SetValoresAPanel(m_currentPanel, m_model, silenced: true);
			}
		}
	}
}
