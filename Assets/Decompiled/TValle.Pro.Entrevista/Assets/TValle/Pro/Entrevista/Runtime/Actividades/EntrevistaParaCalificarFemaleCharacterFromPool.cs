using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas;
using Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class EntrevistaParaCalificarFemaleCharacterFromPool : EntrevistaFemaleCharacterFromPoolOrMemOrDisk
	{
		public StringKeyFloatValueDictionary flagScoreAparienciaCurrentFemaleV2
		{
			get
			{
				if (!Singleton<PiscinaDeCampaingActual>.IsInScene)
				{
					return null;
				}
				return Singleton<PiscinaDeCampaingActual>.instance.flagScoreAparienciaCurrentFemaleV2;
			}
		}

		public StringKeyFloatValueDictionary flagScorePersonalidadCurrentFemaleV2
		{
			get
			{
				if (!Singleton<PiscinaDeCampaingActual>.IsInScene)
				{
					return null;
				}
				return Singleton<PiscinaDeCampaingActual>.instance.flagScorePersonalidadCurrentFemaleV2;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!Singleton<PanelDeEntrevistaCalificacionGetter>.IsInScene)
			{
				Debug.LogError("scene with PanelDeEntrevistaCalificacion is not loaded", this);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			if (flagScoreAparienciaCurrentFemaleV2 == null || flagScorePersonalidadCurrentFemaleV2 == null)
			{
				return null;
			}
			if (flagScoreAparienciaCurrentFemaleV2.Count == 0 || flagScorePersonalidadCurrentFemaleV2.Count == 0)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				text = "Calificar",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			CalificarCurrentFemale();
		}
	}
}
