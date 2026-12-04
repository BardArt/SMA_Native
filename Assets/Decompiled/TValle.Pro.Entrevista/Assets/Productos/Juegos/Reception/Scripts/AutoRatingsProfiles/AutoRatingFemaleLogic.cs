using System;
using System.Collections.Generic;
using Assets.Base.Genetica.Runtime.NPCs;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	public class AutoRatingFemaleLogic : AplicableCustomMonobehaviour, ICharacterAutoRateable
	{
		private ICharacter m_character;

		[ReadOnlyUI]
		[SerializeField]
		private InterpretadorDeFemales m_InterpretadorDeFemales;

		[SerializeField]
		private StringKeyFloatValueDictionary m_aparienciaAutoRating = new StringKeyFloatValueDictionary();

		[SerializeField]
		private StringKeyFloatValueDictionary m_personalidadAutoRating = new StringKeyFloatValueDictionary();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_InterpretadorDeFemales = m_character.GetComponentInChildren<InterpretadorDeFemales>();
			if (m_InterpretadorDeFemales == null)
			{
				throw new ArgumentNullException("m_InterpretadorDeFemales", "m_InterpretadorDeFemales null reference.");
			}
		}

		public object DoAutoRating(out IReadOnlyDictionary<string, float> aparienciaRatingResult, out IReadOnlyDictionary<string, float> personalidadRatingResult)
		{
			aparienciaRatingResult = null;
			personalidadRatingResult = null;
			if (!Singleton<SimplifiedAutoRatings>.instance.AutoRatingSeAplica())
			{
				return null;
			}
			m_aparienciaAutoRating.Clear();
			m_personalidadAutoRating.Clear();
			m_InterpretadorDeFemales.Interpretar();
			AutoRatingProfile result = Singleton<SimplifiedAutoRatings>.instance.Score(ref m_InterpretadorDeFemales.interpretacion, m_aparienciaAutoRating, m_personalidadAutoRating);
			aparienciaRatingResult = m_aparienciaAutoRating;
			personalidadRatingResult = m_personalidadAutoRating;
			return result;
		}

		public void DoAutoRating()
		{
			EntrevistaParaCalificarFemaleCharacterFromPool entrevistaParaCalificarFemaleCharacterFromPool = (EntrevistaParaCalificarFemaleCharacterFromPool)Actividad.running;
			if (entrevistaParaCalificarFemaleCharacterFromPool != null)
			{
				if (!entrevistaParaCalificarFemaleCharacterFromPool.femaleCharacterCanBeRated)
				{
					return;
				}
				if (entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresApariencia.mapaDeValores != null)
				{
					entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresApariencia.Save();
				}
				if (entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresPersonalidad.mapaDeValores != null)
				{
					entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresPersonalidad.Save();
				}
			}
			if ((AutoRatingProfile)DoAutoRating(out var _, out var _) == null || !(entrevistaParaCalificarFemaleCharacterFromPool != null))
			{
				return;
			}
			foreach (KeyValuePair<string, float> item in m_aparienciaAutoRating)
			{
				entrevistaParaCalificarFemaleCharacterFromPool.flagScoreAparienciaCurrentFemaleV2.AddOrReplase(item.Key, item.Value);
			}
			foreach (KeyValuePair<string, float> item2 in m_personalidadAutoRating)
			{
				entrevistaParaCalificarFemaleCharacterFromPool.flagScorePersonalidadCurrentFemaleV2.AddOrReplase(item2.Key, item2.Value);
			}
			entrevistaParaCalificarFemaleCharacterFromPool.CalificarCurrentFemale();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Do Auto Rating",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			DoAutoRating(out var _, out var _);
		}
	}
}
