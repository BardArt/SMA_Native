using System;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles.UI
{
	[Obsolete("use simplified version", true)]
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class PanelProfilesDeGrupos : PanelBaseSingleModel<PortraitsDeGruposModel>
	{
		private AutoRatingProfilesDeGruposPanel m_currentPanel;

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

		protected override void OnBinded()
		{
			base.OnBinded();
			m_currentPanel = (AutoRatingProfilesDeGruposPanel)base.UIPanel;
			LoadPerfilesDeGrupos();
			m_model.onRemover += M_model_onRemover;
			m_model.onEditar += M_model_onEditar;
			m_model.onCambiar += M_model_onCambiar;
			m_currentPanel.onCreate += M_currentPanel_onCreate;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			if (m_model != null)
			{
				m_model.onRemover -= M_model_onRemover;
				m_model.onEditar -= M_model_onEditar;
				m_model.onCambiar -= M_model_onCambiar;
			}
			if (m_currentPanel != null)
			{
				m_currentPanel.onCreate -= M_currentPanel_onCreate;
			}
		}

		public void LoadPerfilesDeGrupos()
		{
			AutoRatings instance = Singleton<AutoRatings>.instance;
			for (int i = 0; i < 10; i++)
			{
				LoadGrupo(instance.GetGrupo(i));
			}
		}

		private void LoadGrupo(AutoRatings.GrupoProfilePar grupo)
		{
			try
			{
				GrupoProfile grupo2 = m_currentPanel.GetGrupo(grupo.grupoIndex);
				if (grupo.IsValid())
				{
					SaveLoadProfilePortraits.Cargar(grupo.profile.nombre, out var _, out var _);
					grupo2.DoLoad(grupo.profile.nombre, (!Singleton<AutoRatings>.instance.GrupoEsDesblokeado(grupo.grupoIndex)) ? GrupoProfile.LoadingMode.locked : GrupoProfile.LoadingMode.none);
				}
				else
				{
					grupo2.DoLoad(string.Empty, (!Singleton<AutoRatings>.instance.GrupoEsDesblokeado(grupo.grupoIndex)) ? GrupoProfile.LoadingMode.locked : GrupoProfile.LoadingMode.none);
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				Singleton<ModalWindow>.instance.AcumularErrores(ex.Message);
			}
		}

		private void M_model_onCambiar(int grupoIndex, object grupo, object panel, PortraitsDeGruposModel sender)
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
					LoadPortraitFromDisk(grupoIndex, grupo, panel, sender, model);
				}
			};
		}

		private void M_model_onEditar(int grupoIndex, object grupo, object panel, PortraitsDeGruposModel sender)
		{
			Hide();
			GrupoProfile grupo2 = m_currentPanel.GetGrupo(grupoIndex);
			Singleton<AutoRatings>.instance.OpenEditor(grupo2.portraitDeGrupo.nombreDeProtrait).onHiddenBase += EditorPanel_onHiddenBase;
		}

		private void M_currentPanel_onCreate(object obj)
		{
			Hide();
			Singleton<AutoRatings>.instance.OpenEditor().onHiddenBase += EditorPanel_onHiddenBase;
		}

		private void EditorPanel_onHiddenBase(PanelBase obj)
		{
			obj.onHiddenBase -= EditorPanel_onHiddenBase;
			Show();
			LoadPerfilesDeGrupos();
		}

		private void M_model_onRemover(int grupoIndex, object grupo, object panel, PortraitsDeGruposModel sender)
		{
			Singleton<AutoRatings>.instance.RemoveProfile(grupoIndex, saveToMemory: true);
			m_currentPanel.GetGrupo(grupoIndex).DoLoad(string.Empty, (!Singleton<AutoRatings>.instance.GrupoEsDesblokeado(grupoIndex)) ? GrupoProfile.LoadingMode.locked : GrupoProfile.LoadingMode.none);
		}

		private void LoadPortraitFromDisk(int grupoIndex, object grupo, object panel, PortraitsDeGruposModel sender, InterpretationPortraitsModel model)
		{
			MultipleValorElemento<string, bool> multipleValorElemento = model.disponibles[model.currentSelected];
			SaveLoadProfilePortraits.Cargar(multipleValorElemento.item1, out var image, out var extradata);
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
					Singleton<AutoRatings>.instance.ChangeProfile(grupoIndex, autoRatingWraper.modo, multipleValorElemento.item1, ref autoRatingWraper.simple, ref autoRatingWraper.completa, saveToMemory: true);
					m_currentPanel.GetGrupo(grupoIndex).DoLoad(multipleValorElemento.item1, (!Singleton<AutoRatings>.instance.GrupoEsDesblokeado(grupoIndex)) ? GrupoProfile.LoadingMode.locked : GrupoProfile.LoadingMode.none);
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
	}
}
