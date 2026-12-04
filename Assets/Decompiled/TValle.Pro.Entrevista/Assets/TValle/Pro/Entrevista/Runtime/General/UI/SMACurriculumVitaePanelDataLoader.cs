using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Paneles;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI
{
	[RequireComponent(typeof(CurriculumVitaePanel))]
	public class SMACurriculumVitaePanelDataLoader : CustomMonobehaviour
	{
		private CurriculumVitaePanel m_panel;

		public CurriculumVitaePanel panel => m_panel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_panel = GetComponent<CurriculumVitaePanel>();
			m_panel.loading += M_panel_loading;
			m_panel.load += M_panel_load;
			m_panel.clearing += M_panel_clearing1;
			m_panel.onAction += M_panel_onAction;
			m_panel.clearing += M_panel_clearing;
		}

		private void M_panel_loading(ref CurriculumVitaeModelo modelo, CurriculumVitaePanel sender)
		{
		}

		private void M_panel_load(ref CurriculumVitaeModelo modelo, CurriculumVitaePanel sender)
		{
			LoadInfoToPanel(panel?.target as FemaleChar, modelo, puedeUpdatePortrait: true, out var modelAsNoPortrait);
			if (modelAsNoPortrait)
			{
				StartCoroutine(WaitForMeshCorutineV2(modelo));
			}
		}

		public static void LoadInfoToPanel(FemaleChar character, CurriculumVitaeModelo modelo, bool puedeUpdatePortrait, out bool modelAsNoPortrait)
		{
			modelAsNoPortrait = false;
			if (character == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			IFemaleCharInfo componentInChildren = character.GetComponentInChildren<IFemaleCharInfo>();
			Personalidad componentInChildren2 = character.GetComponentInChildren<Personalidad>(includeInactive: true);
			MemoriaDeIntereaccionesDeCharacter componentInChildren3 = character.GetComponentInChildren<MemoriaDeIntereaccionesDeCharacter>(includeInactive: true);
			FemaleCharacterModelo componentInChildren4 = character.GetComponentInChildren<FemaleCharacterModelo>(includeInactive: true);
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("IFemaleCharInfo", "IFemaleCharInfo null reference.");
			}
			if (componentInChildren3 == null)
			{
				throw new ArgumentNullException("memoria", "memoria null reference.");
			}
			componentInChildren.ActualizarInfo();
			List<int> list = typeof(Personalidad.Tipo).GetEnumValoresInt().ToList();
			Personalidad.Tipo tipo = componentInChildren2.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: true, list, seleccionEsParaIgnorar: false, forzarActualizacion: true);
			list.Remove((int)tipo);
			Personalidad.Tipo valor = componentInChildren2.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: true, list, seleccionEsParaIgnorar: false, forzarActualizacion: true);
			float eroticModelingScore;
			float lingerieModelingScore;
			float modelingScore;
			TraitHumano? traitHumano = (componentInChildren2.InterestedInEroticModeling(out eroticModelingScore) ? new TraitHumano?(TraitHumano.gustoPorModelajeHerotico) : (componentInChildren2.InterestedInLingerieModeling(out lingerieModelingScore) ? new TraitHumano?(TraitHumano.gustoPorModelajeUnderwear) : ((!componentInChildren2.InterestedInModeling(out modelingScore)) ? ((TraitHumano?)null) : new TraitHumano?(TraitHumano.gustoPorModelaje))));
			componentInChildren2.GetPreferredTreatmentForClientsWeights(out var nonSexual, out var softCore, out var hardcore);
			TraitHumano? traitHumano2 = ((hardcore > 0f) ? new TraitHumano?(TraitHumano.gustoPorTratoExplicitoDeClientes) : ((softCore > 0f) ? new TraitHumano?(TraitHumano.gustoPorTratoEspecialDeClientes) : ((!(nonSexual > 0f)) ? ((TraitHumano?)null) : new TraitHumano?(TraitHumano.gustoPorTratoDeClientes))));
			float w;
			Personalidad.TipoSexual valor2 = componentInChildren2.ObtenerMayorSexual(out w);
			if (modelo.portrait.imagen == null)
			{
				modelo.portrait.imagen = MemoriaDeSMAModelosFemeninas.GetPortrait(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
				if (modelo.portrait.imagen == null)
				{
					modelAsNoPortrait = true;
				}
			}
			if (puedeUpdatePortrait)
			{
				modelo.accion1Label = "Update Portrait".GetLocalizedText();
			}
			else
			{
				modelo.accion1Label = string.Empty;
			}
			modelo.accion1ConfirmacionPregunta = null;
			modelo.info.name = character.nombre;
			modelo.info.lastName = character.apellido;
			modelo.info.age = componentInChildren.age.ToString();
			modelo.info.sex = "Female".GetLocalizedText();
			modelo.info.fatigue = (MemoriaDeNpc.GetFatigue(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString, 0f) / 100f).ToString("P0");
			float modelingExp = componentInChildren4.GetModelingExp();
			bool flag = MemoriaDeSMAModelosFemeninas.AceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			bool flag2 = MemoriaDeSMAModelosFemeninas.AceptoModelar(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			bool flag3 = MemoriaDeSMAModelosFemeninas.AceptoLingerie(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			bool flag4 = MemoriaDeSMAModelosFemeninas.AceptoErotico(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString);
			modelo.info.modelLvl = new LevelParData(4, flag ? (modelingExp + 1f) : 0f, new string[4]
			{
				"She understands that she will be photographed.".GetLocalizedText(),
				"She can be promoted to Professional Model. Once promoted, she will pose for the camera.".GetLocalizedText(),
				"She can be promoted to Lingerie Model. Once promoted, she will pose for the camera in underwear and lingerie.".GetLocalizedText(),
				"She can be promoted to Erotic Model. Once promoted, she will pose for the camera in suggestive poses without clothing.".GetLocalizedText()
			}, new Color[4]
			{
				new Color(0.4353f, 0.6588f, 0.7882f, 1f),
				new Color(0.5451f, 0.4824f, 0.6588f, 1f),
				new Color(0.7882f, 0.5098f, 0.6078f, 1f),
				new Color(0.9098f, 0.3647f, 0.6196f, 1f)
			});
			float tiempoTotal;
			float num = GeDuracionConOtros(componentInChildren3, InterationReceivedType.penetration, TriggeringBodyPart.penis, out tiempoTotal);
			float tiempoTotal2;
			float num2 = GeDuracionConOtros(componentInChildren3, InterationReceivedType.fingering, TriggeringBodyPart.finger, out tiempoTotal2);
			GeDuracionConOtros(componentInChildren3, InterationReceivedType.propped, TriggeringBodyPart.toy, out var tiempoTotal3);
			GeDuracionConOtros(componentInChildren3, InterationReceivedType.propped, TriggeringBodyPart.tool, out var tiempoTotal4);
			GeDuracionConOtros(componentInChildren3, InterationReceivedType.propped, TriggeringBodyPart.toyApplicator, out var _);
			float num3 = num + num2 * 0.25f;
			num3 = ((num3 < 0f) ? 0f : num3);
			float value = MathfExtension.DiminishingReturnAdd(num3, 300f, 1f);
			float rep = Mathf.InverseLerp(0f, 300f, value);
			modelo.info.rep = rep;
			float value2 = MathfExtension.DiminishingReturnAdd(tiempoTotal + tiempoTotal2 * 0.1f + tiempoTotal3 * 0.2f + tiempoTotal4 * 0.1f, 600f, 1f);
			float t = Mathf.InverseLerp(0f, 600f, value2);
			int num4 = Mathf.FloorToInt(Mathf.Lerp(0f, 5f, t));
			switch (num4)
			{
			case 0:
				modelo.info.sexualExperience = "Very Low".GetLocalizedText();
				break;
			case 1:
				modelo.info.sexualExperience = "Low".GetLocalizedText();
				break;
			case 2:
				modelo.info.sexualExperience = "Avarage".GetLocalizedText();
				break;
			case 3:
				modelo.info.sexualExperience = "High".GetLocalizedText();
				break;
			case 4:
				modelo.info.sexualExperience = "Very High".GetLocalizedText();
				break;
			default:
				throw new ArgumentOutOfRangeException(num4.ToString());
			}
			if (flag4)
			{
				modelo.info.modelingType = "Erotic Model".GetLocalizedText();
			}
			else if (flag3)
			{
				modelo.info.modelingType = "Lingerie Model".GetLocalizedText();
			}
			else if (flag2)
			{
				modelo.info.modelingType = "Professional Model".GetLocalizedText();
			}
			else if (flag)
			{
				modelo.info.modelingType = "Promotional Model".GetLocalizedText();
			}
			else
			{
				modelo.info.modelingType = "None".GetLocalizedText();
			}
			if (!traitHumano.HasValue && !traitHumano2.HasValue)
			{
				modelo.info.interests = "None".GetLocalizedText();
			}
			else
			{
				if (traitHumano.HasValue)
				{
					modelo.info.interests = TextoLocalizadoAttribute.Localizado(traitHumano.Value, "US").FirstLetterOrDefaultToUpperCaseOthersToLower();
				}
				if (traitHumano2.HasValue)
				{
					if (traitHumano.HasValue)
					{
						modelo.info.interests += ", ";
					}
					modelo.info.interests += TextoLocalizadoAttribute.Localizado(traitHumano2.Value, "US").FirstLetterOrDefaultToUpperCaseOthersToLower();
				}
			}
			modelo.info.height = Mathf.RoundToInt(character.estatura * 100f) + " cm";
			modelo.info.chest = componentInChildren.chest + "(" + componentInChildren.cup + " " + "Cup".GetLocalizedText() + ") cm";
			modelo.info.waist = componentInChildren.waist + " cm";
			modelo.info.hips = componentInChildren.hips + " cm";
			modelo.info.mostNotablePersonalityTrait = TextoLocalizadoAttribute.Localizado(tipo, "US");
			modelo.info.secondMostNotablePersonalityTrait = TextoLocalizadoAttribute.Localizado(valor, "US");
			modelo.info.sexualDerivation = TextoLocalizadoAttribute.Localizado(valor2, "US") + "(" + "Under Development".GetLocalizedText() + ")";
			static float GeDuracionConOtros(MemoriaDeIntereaccionesDeCharacter memoria, InterationReceivedType interaccion, TriggeringBodyPart penetrador, out float reference)
			{
				memoria.GetRegistro(MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.allTime, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, penetrador, SensitiveBodyPart.vag, interaccion, Emotion.pleasure, triggerMaxValue: false, out var registro);
				memoria.GetRegistro(Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid(), MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.allTime, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, penetrador, SensitiveBodyPart.vag, interaccion, Emotion.pleasure, triggerMaxValue: false, out var registro2);
				memoria.GetRegistro(MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.allTime, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, penetrador, SensitiveBodyPart.anus, interaccion, Emotion.pleasure, triggerMaxValue: false, out var registro3);
				memoria.GetRegistro(Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid(), MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.allTime, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, penetrador, SensitiveBodyPart.anus, interaccion, Emotion.pleasure, triggerMaxValue: false, out var registro4);
				memoria.GetRegistro(MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.allTime, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, penetrador, SensitiveBodyPart.throat, interaccion, Emotion.pleasure, triggerMaxValue: false, out var registro5);
				memoria.GetRegistro(Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid(), MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.allTime, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, penetrador, SensitiveBodyPart.throat, interaccion, Emotion.pleasure, triggerMaxValue: false, out var registro6);
				float num5 = registro.duration - registro2.duration;
				float num6 = registro3.duration - registro4.duration;
				float num7 = registro5.duration - registro6.duration;
				reference = registro.duration + registro3.duration * 1.25f + registro5.duration * 0.5f;
				return num5 + num6 + num7;
			}
		}

		private void M_panel_onAction(int actionIndex, CurriculumVitaeModelo modelo, CurriculumVitaePanel sender)
		{
			if (actionIndex == 0)
			{
				StartCoroutine(WaitForMeshCorutineV2(modelo));
			}
			if (actionIndex == 1)
			{
				throw new InvalidOperationException();
			}
		}

		private void M_panel_clearing1(ref CurriculumVitaeModelo modelo, CurriculumVitaePanel sender)
		{
			if (modelo.portrait.imagen != null)
			{
				UnityEngine.Object.Destroy(modelo.portrait.imagen);
			}
		}

		private void UpdatPortrait(CurriculumVitaeModelo modelo)
		{
			SelfPortraitCamera componentInChildren = (panel?.target as FemaleChar).GetComponentInChildren<SelfPortraitCamera>();
			modelo.portrait.imagen = componentInChildren?.TakeFemalePortrait();
		}

		private IEnumerator WaitForMeshCorutineV2(CurriculumVitaeModelo modelo)
		{
			yield return new WaitForEndOfFrame();
			UpdatPortrait(modelo);
			m_panel.UpdatePortraitPanel();
		}

		private void M_panel_clearing(ref CurriculumVitaeModelo modelo, CurriculumVitaePanel sender)
		{
		}
	}
}
