using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	public class PanelInfoCampaing : PanelBaseSingleModel<EntrevistaInfoCampaing>
	{
		protected override void OnBinding()
		{
			base.OnBinding();
			SMAGameplayController instance = Singleton<SMAGameplayController>.instance;
			if (!instance.CampaingExiste())
			{
				Debug.LogError("se intento cargar panel de info campaña actual, pero no existe una campaña actual", this);
				Clear();
				return;
			}
			int currentIndexDePhasesDeCampaing = instance.GetCurrentIndexDePhasesDeCampaing();
			int cantidadMaximaDeNextPhasesDeCampaing = instance.GetCantidadMaximaDeNextPhasesDeCampaing();
			SMAGameplayController.CampaingType currentCampaingType = instance.GetCurrentCampaingType();
			int modelsCountInCurrentCampaing = instance.GetModelsCountInCurrentCampaing();
			int interviwedModelsCountInCurrentCampaing = instance.GetInterviwedModelsCountInCurrentCampaing();
			int num = cantidadMaximaDeNextPhasesDeCampaing - currentIndexDePhasesDeCampaing;
			m_model.info.campaing = TextoLocalizadoAttribute.Localizado<SMAGameplayController.CampaingType, DescripcionLocalizadoAttribute>(currentCampaingType, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura);
			m_model.info.models = $"{interviwedModelsCountInCurrentCampaing} out of {modelsCountInCurrentCampaing} models has been interviewed.";
			if (num > 1)
			{
				m_model.info.phases = $"Phase {currentIndexDePhasesDeCampaing + 1} of the campaign is underway, and there are a total of {cantidadMaximaDeNextPhasesDeCampaing} more phases to come.";
			}
			else if (num == 1)
			{
				m_model.info.phases = $"Phase {currentIndexDePhasesDeCampaing + 1} of the campaign is underway, and there is one more phase to come.";
			}
			else
			{
				m_model.info.phases = $"Phase {currentIndexDePhasesDeCampaing + 1} of the campaign is underway, and there will be no more phases after this.";
			}
			m_model.profile.profile = new MultipleValorElemento<string, bool>(Singleton<SimplifiedAutoRatings>.instance.autoRatingProfile.nombre, Item2: false);
			m_model.canGoNextPhase = num > 0;
			m_model.profile.onPortraitLoad += Profile_onPortraitLoad;
		}

		protected override void OnShowed()
		{
			base.OnShowed();
			m_model.onGoNextPhase += M_model_onGoNextPhase;
		}

		protected override void OnHided()
		{
			base.OnHided();
			m_model.onGoNextPhase -= M_model_onGoNextPhase;
			m_model.profile.onPortraitLoad -= Profile_onPortraitLoad;
		}

		private void Profile_onPortraitLoad(string profileName, ref Texture2D image)
		{
			image = Singleton<SimplifiedAutoRatings>.instance.LoadProfilePictureFromMemory();
		}

		private void M_model_onGoNextPhase()
		{
			Clear();
			Singleton<SMAGameplayController>.instance.GoNextCampaingPhase();
		}
	}
}
