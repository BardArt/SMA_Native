using System;
using System.Collections.Generic;
using System.Linq;
using Assets.CustomPoses;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Controlladores.Gestos;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Mapas;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using TValleCustomClases;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.AI.Reactores
{
	public class ReactorAutoPoseOnPhotoshoot : ReactorACalculoDeEstimulo<ICalculoDeEstimuloVisual>
	{
		[SerializeField]
		private bool m_activo;

		private Character m_character;

		private ConsentNecesario m_consent;

		private InteraccionesBasicasDeFemale m_interacciones;

		private InteraccionDeCharacterFemenino m_customInteraccionA;

		private InteraccionDeCharacterFemenino m_customInteraccionB;

		private FemaleCharacterModelo m_modelo;

		private LookAtControllerV2 m_controllerLookAt;

		private ControlladorDeGestosDeModelaje m_controllerGestos;

		private PeticionEstadoDeInteraccionesConAI m_PeticionDePose;

		[Header("Auto Poses Info")]
		[SerializeField]
		private AutoModelingCollections.TipoDePose m_tipoDePose;

		[SerializeField]
		private AutoPoseMap m_current;

		[SerializeField]
		private List<AutoPoseMap> m_historialList = new List<AutoPoseMap>();

		private HashSet<AutoPoseMap> m_historial = new HashSet<AutoPoseMap>();

		private CoolDown m_posesCoolDown = new CoolDown();

		private CoolDown m_gestosCoolDown = new CoolDown();

		private CoolDown m_lookAtCoolDown = new CoolDown();

		public bool activo
		{
			get
			{
				return m_activo;
			}
			set
			{
				m_activo = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<Character>();
			m_interacciones = m_character.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
			m_consent = this.GetComponentEnRoot<ConsentNecesario>();
			m_modelo = this.GetComponentEnRoot<FemaleCharacterModelo>();
			m_controllerLookAt = this.GetComponentEnRoot<LookAtControllerV2>();
			m_controllerGestos = this.GetComponentEnRoot<ControlladorDeGestosDeModelaje>();
			m_PeticionDePose = this.GetComponentEnRoot<PeticionEstadoDeInteraccionesConAI>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_customInteraccionA = m_interacciones.Obtener(InteraccionPrimariaName.customA.GetInteractionID());
			m_customInteraccionB = m_interacciones.Obtener(InteraccionPrimariaName.customB.GetInteractionID());
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloVisual calculo)
		{
			if (!m_activo)
			{
				return false;
			}
			if (calculo.estimulanteParte != ParteQuePuedeEstimular.propSexToy)
			{
				return false;
			}
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			if (!m_consent.EsConsentidoConJerarquia(calculo))
			{
				return false;
			}
			return true;
		}

		public override void ApplyCoolDown()
		{
			base.ApplyCoolDown();
			m_posesCoolDown.ApplyNextRandomMod(5.5f, 0.1f);
			m_gestosCoolDown.ApplyNextRandomMod(3f, 0.33f);
			m_lookAtCoolDown.ApplyNextRandomMod(1.25f, 0.33f);
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloVisual calculo)
		{
			ParteDelCuerpoHumano value = calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor);
			if (ParteDelCuerpoHumanoHelper.partesDeInteraccionSenosSet.Contains((int)value))
			{
				m_tipoDePose = AutoModelingCollections.TipoDePose.dePechos;
			}
			else if (ParteDelCuerpoHumanoHelper.partesDeTraseroSet.Contains((int)value))
			{
				m_tipoDePose = AutoModelingCollections.TipoDePose.deTrasero;
			}
			else if (ParteDelCuerpoHumanoHelper.partesDeEntrepiernaSet.Contains((int)value))
			{
				m_tipoDePose = AutoModelingCollections.TipoDePose.deEntrepierna;
			}
			else
			{
				m_tipoDePose = AutoModelingCollections.TipoDePose.deRostro;
			}
			if (!Singleton<InteraccionesEnScena>.IsInScene)
			{
				return false;
			}
			if (!Singleton<ActividadesManager>.IsInScene)
			{
				return false;
			}
			Actividad current = Singleton<ActividadesManager>.instance.current;
			if (current == null)
			{
				return false;
			}
			if (current.mainNonPlayerCharacter == null || current.mainPlayerCharacter == null)
			{
				return false;
			}
			Guid iD_Unico = current.mainPlayerCharacter.ID_Unico;
			Guid iD_Unico2 = current.mainNonPlayerCharacter.ID_Unico;
			ICharactersSceneInteractions takingPlaceInteractions = Singleton<InteraccionesEnScena>.instance.GetTakingPlaceInteractions(iD_Unico, iD_Unico2);
			foreach (AllTocuhInterationReceivedType item in typeof(AllTocuhInterationReceivedType).GetEnumValoresLimpiosObject())
			{
				if (takingPlaceInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, (InterationReceivedType)item, Emotion.All, reachedMaxValue: false))
				{
					return false;
				}
			}
			foreach (IntercouseInterationReceivedType item2 in typeof(IntercouseInterationReceivedType).GetEnumValoresLimpiosObject())
			{
				if (takingPlaceInteractions.PeekIsValid(TriggeringBodyPart.All, SensitiveBodyPart.All, (InterationReceivedType)item2, Emotion.All, reachedMaxValue: false))
				{
					return false;
				}
			}
			bool flag = false;
			if (!m_posesCoolDown.IsOn() && GoNextPose(m_tipoDePose))
			{
				m_posesCoolDown.ApplyNextRandomMod(5.5f, 0.1f);
				flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
			}
			if (!m_gestosCoolDown.IsOn() && GoNextGesto())
			{
				m_gestosCoolDown.ApplyNextRandomMod(3f, 0.33f);
				flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
			}
			if (!m_lookAtCoolDown.IsOn() && GoNextLookAt(calculo.estimulo.transformEstimulante))
			{
				m_lookAtCoolDown.ApplyNextRandomMod(1.25f, 0.33f);
				flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
			}
			return flag;
		}

		public bool GoNextPose(AutoModelingCollections.TipoDePose tipoDePose)
		{
			float modelingExp = m_modelo.GetModelingExp();
			if (modelingExp >= 2f)
			{
				AutoPoseMap nextPose = GetNextPose(tipoDePose);
				return ExecutePose(nextPose);
			}
			if (modelingExp >= 1f)
			{
				float x = Mathf.InverseLerp(2f, 1f, modelingExp);
				x = Mathf.Lerp(0f, 0.1f, x.InPow(2f));
				return GoNextPoseBlending(tipoDePose, modelingExp, x);
			}
			float x2 = Mathf.InverseLerp(1f, 0f, modelingExp);
			x2 = Mathf.Lerp(0.1f, 0.5f, x2.OutPow(2f));
			return GoNextPoseBlending(tipoDePose, modelingExp, x2);
		}

		public bool GoNextGesto()
		{
			float modelingExp = m_modelo.GetModelingExp();
			float duracion = Mathf.Lerp(10f, 30f, Mathf.InverseLerp(0f, 2f, modelingExp));
			int modelingExpInt = m_modelo.GetModelingExpInt();
			ControlladorDeGestosDeModelaje.TipoDeExpresion tipoDeExpresion = (ControlladorDeGestosDeModelaje.TipoDeExpresion)typeof(ControlladorDeGestosDeModelaje.TipoDeExpresion).GetEnumRandom();
			if (tipoDeExpresion == ControlladorDeGestosDeModelaje.TipoDeExpresion.angry)
			{
				tipoDeExpresion = ControlladorDeGestosDeModelaje.TipoDeExpresion.naughty;
			}
			return m_controllerGestos.Gestuar(tipoDeExpresion, duracion, modelingExpInt);
		}

		public bool GoNextLookAt(Transform lookAt)
		{
			if (lookAt != null)
			{
				float modelingExp = m_modelo.GetModelingExp();
				float duracion = Mathf.Lerp(10f, 30f, Mathf.InverseLerp(0f, 2f, modelingExp));
				float t = Mathf.InverseLerp(0f, 3f, modelingExp);
				float a = Mathf.Lerp(0.6666f, 1f, t);
				float b = Mathf.Lerp(0.888f, 1f, t);
				float weigth = Mathf.Lerp(a, b, UnityEngine.Random.value);
				float weigthOjos = Mathf.Lerp(a, b, UnityEngine.Random.value.OutPow(2f));
				LookAtControllerV2.LookAtType evade;
				LookAtControllerV2.LookAtType evadeEyes;
				if (!(UnityEngine.Random.value < 0.25f))
				{
					evade = ((!(UnityEngine.Random.value < 0.25f)) ? ((LookAtControllerV2.LookAtType)typeof(LookAtControllerV2.LookAtType).GetEnumRandom()) : LookAtControllerV2.LookAtType.fijamente);
					evadeEyes = ((!(UnityEngine.Random.value < 0.25f)) ? ((LookAtControllerV2.LookAtType)typeof(LookAtControllerV2.LookAtType).GetEnumRandom()) : LookAtControllerV2.LookAtType.fijamente);
				}
				else
				{
					evade = LookAtControllerV2.LookAtType.fijamente;
					evadeEyes = LookAtControllerV2.LookAtType.fijamente;
				}
				int prioridad = int.MaxValue;
				ControllerPrioridadConfig priConfig = ControllerPrioridadConfig.prioridad;
				return m_controllerLookAt.Mirar(weigth, weigthOjos, lookAt, evade, evadeConstantemente: true, evadeEyes, evadeConstantementeEyes: true, 0.333f, prioridad, duracion, priConfig);
			}
			return false;
		}

		public void GoNext(AutoModelingCollections.TipoDePose tipoDePose, bool gestuar, Transform lookAt = null)
		{
			GoNextPose(tipoDePose);
			if (gestuar)
			{
				GoNextGesto();
			}
			GoNextLookAt(lookAt);
		}

		private bool GoNextPoseBlending(AutoModelingCollections.TipoDePose tipo, float modelEXP, float blendToB)
		{
			AutoPoseMap nextPose = GetNextPose(tipo);
			AutoPoseMap nextPose2 = GetNextPose(tipo);
			return ExecutePose(nextPose, nextPose2, blendToB);
		}

		private bool ExecutePose(AutoPoseMap map)
		{
			if (map != null)
			{
				string data = map.data;
				m_interacciones.ObtenerNextCustom(out var nextCustom, out var puedeUsarseTransicion);
				int interactionID = nextCustom.GetInteractionID();
				SaveLoadCustomPoses.LoadSavedData(m_character, data, nextCustom.GetInteractionID(), null, null);
				m_PeticionDePose.IDFlag = interactionID;
				m_PeticionDePose.RegistrarToggle(MainChar.current, unaSolaVez: true, ParteQuePuedeEstimular.boca, fueConsentido: true, ejecutarAnimacionForzando: true, null, CambiaPoseActual: true, puedeUsarseTransicion);
				return true;
			}
			Debug.LogError("No se pudo executar pose , era null");
			return false;
		}

		private bool ExecutePose(AutoPoseMap a, AutoPoseMap b, float blendToDataB)
		{
			if (blendToDataB <= 0f)
			{
				return ExecutePose(a);
			}
			if (a != null && b != null)
			{
				if (a == b)
				{
					Debug.LogError("No se pudo executar pose multiple con blend, ya q son iguales");
					return ExecutePose(a);
				}
				m_interacciones.ObtenerNextCustom(out var nextCustom, out var puedeUsarseTransicion);
				int interactionID = nextCustom.GetInteractionID();
				string data = a.data;
				string data2 = b.data;
				SaveLoadCustomPoses.LoadSavedDataCombined(m_character, data, data2, blendToDataB, interactionID, null, null);
				m_PeticionDePose.IDFlag = interactionID;
				m_PeticionDePose.RegistrarToggle(MainChar.current, unaSolaVez: true, ParteQuePuedeEstimular.boca, fueConsentido: true, ejecutarAnimacionForzando: true, null, CambiaPoseActual: true, puedeUsarseTransicion);
				return true;
			}
			Debug.LogError("No se pudo executar pose multiple con blend, ya q uno de los dos era null");
			if (a != null)
			{
				return ExecutePose(a);
			}
			if (b != null)
			{
				return ExecutePose(b);
			}
			return false;
		}

		private AutoPoseMap GetNextPose(AutoModelingCollections.TipoDePose tipo)
		{
			AutoPoseMap autoPoseMap = Singleton<AutoModelingCollections>.instance.Next(m_character, m_current, tipo, m_historial);
			if (autoPoseMap != null)
			{
				m_current = autoPoseMap;
				if (m_historial.Add(autoPoseMap))
				{
					m_historialList.Add(autoPoseMap);
				}
			}
			else
			{
				Debug.LogError("AutoModelingCollections retorno una pose nula");
			}
			if (m_historialList.Count > 15)
			{
				int num = m_historialList.Count - 15;
				for (int i = 0; i < num; i++)
				{
					m_historial.Remove(m_historialList[0]);
					m_historialList.RemoveAt(0);
				}
			}
			return autoPoseMap;
		}

		private InteraccionDeCharacterFemenino GetInter(InteraccionPrimariaName interName)
		{
			return interName switch
			{
				InteraccionPrimariaName.customA => m_customInteraccionA, 
				InteraccionPrimariaName.customB => m_customInteraccionB, 
				_ => throw new ArgumentOutOfRangeException(interName.ToString()), 
			};
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}
	}
}
