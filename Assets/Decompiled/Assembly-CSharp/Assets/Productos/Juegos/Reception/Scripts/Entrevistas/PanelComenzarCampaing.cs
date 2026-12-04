using System;
using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	public class PanelComenzarCampaing : PanelBaseSingleModel<EntrevistaStartCampaing>
	{
		protected override void OnBinding()
		{
			base.OnBinding();
			m_model.info.currentMoney = (CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<CharacterWallet>()?.Current("fiat")).GetValueOrDefault();
		}

		protected override void OnShowed()
		{
			base.OnShowed();
			m_model.onCancel += M_model_onCancel;
			m_model.onStart += M_model_onStart;
			m_model.profile.onNew += Profile_onNew;
			m_model.profile.onCambiar += Profile_onCambiar;
			m_model.profile.onEditar += Profile_onEditar;
			m_model.info.onNoEnoughMoney += Info_onNoEnoughMoney;
		}

		protected override void OnHided()
		{
			base.OnHided();
			m_model.onCancel -= M_model_onCancel;
			m_model.onStart -= M_model_onStart;
			m_model.profile.onNew -= Profile_onNew;
			m_model.profile.onCambiar -= Profile_onCambiar;
			m_model.profile.onEditar -= Profile_onEditar;
			m_model.info.onNoEnoughMoney -= Info_onNoEnoughMoney;
		}

		private void M_model_onCancel()
		{
			Clear();
		}

		private void Profile_onEditar(GrupoProfileIndependiente obj)
		{
			Hide();
			Singleton<SimplifiedAutoRatings>.instance.OpenEditor(obj.portraitDeGrupo.nombreDeProtrait).onHiddenBase += EditorPanel_onHiddenBase;
		}

		private void EditorPanel_onHiddenBase(PanelBase obj)
		{
			obj.onHiddenBase -= EditorPanel_onHiddenBase;
			Show();
			LoadPerfil();
		}

		private void Profile_onCambiar(GrupoProfileIndependiente obj)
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
					MultipleValorElemento<string, bool> multipleValorElemento = model.disponibles[model.currentSelected];
					m_model.profile.profile.item1 = multipleValorElemento.item1;
					LoadPerfil();
				}
			};
		}

		private void Profile_onNew(GrupoProfileIndependiente obj)
		{
			Hide();
			Singleton<SimplifiedAutoRatings>.instance.OpenEditor().onHiddenBase += EditorPanel_onHiddenBase;
		}

		private void M_model_onStart()
		{
			if (!m_model.IsValid())
			{
				throw new InvalidOperationException();
			}
			SMAGameplayController.CampaingType type;
			if (m_model.info.profesionals)
			{
				type = SMAGameplayController.CampaingType.professional;
			}
			else if (m_model.info.amateur)
			{
				type = SMAGameplayController.CampaingType.amateur;
			}
			else
			{
				if (!m_model.info.allPublic)
				{
					throw new InvalidOperationException();
				}
				type = SMAGameplayController.CampaingType.free;
			}
			string item = m_model.profile.profile.item1;
			float costMoney = m_model.info.costMoney;
			Clear();
			Singleton<SMAGameplayController>.instance.StartCampaing(type, item, costMoney);
		}

		private void Info_onNoEnoughMoney()
		{
			Singleton<MainCanvas>.instance.MostrartMsg("", "Insufficient Funds", 1f, waitInFront: false);
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			m_model = new EntrevistaStartCampaing();
		}

		private void LoadPerfil()
		{
			try
			{
				GrupoProfileIndependiente obj = (GrupoProfileIndependiente)((IUIPanel)m_model.panel.elementoPorModelo["profile"]).elementoPorModelo["profile"];
				if (m_model.profile.profile.item1 == null)
				{
					m_model.profile.profile.item1 = string.Empty;
				}
				obj.SetValor(m_model.profile.profile.item1, silenced: false);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				Singleton<ModalWindow>.instance.AcumularErrores(ex.Message);
			}
		}
	}
}
