using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.CondicionesMedicas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.BuffAndDebuff
{
	public class InitialMedicalConditionsBuff : CustomMonobehaviour
	{
		public const string condicionMedicaBuffMapID = "Tvalle.Buff.MedicalCondition";

		private BuffDeCharacter m_BuffDeCharacter;

		private AlteracionesDeCondicionesMedicas m_alteradores;

		private Personalidad m_personalidad;

		[SerializeField]
		private List<DisplayableBuff> m_buffs = new List<DisplayableBuff>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_BuffDeCharacter = this.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				throw new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference.");
			}
			m_alteradores = this.GetComponentEnRoot<AlteracionesDeCondicionesMedicas>();
			if (m_alteradores == null)
			{
				throw new ArgumentNullException("m_alteradores", "m_alteradores null reference.");
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_BuffDeCharacter.isStared || !m_alteradores.instanciado || !m_personalidad.isStared)
			{
				yield return null;
			}
			float num = m_personalidad.GetTraitScore(TraitHumano.estadoFisico).GetWeigthDeScore() + m_personalidad.GetTraitScore(TraitHumano.vagEndurance).GetWeigthDeScore() + m_personalidad.GetTraitScore(TraitHumano.anusEndurance).GetWeigthDeScore() + m_personalidad.GetTraitScore(TraitHumano.bocaEndurance).GetWeigthDeScore();
			num /= 4f;
			num = 1f - num;
			float rate = MathfExtension.LerpConMedio(0.5f, 1f, 2f, num);
			bool isModel = MemoriaDeSMAModelosFemeninas.IsNPCHired(GlobalSingletonV2<MemoriaJson>.instance, m_personalidad.character.ID_UnicoString);
			List<Alterador> list = new List<Alterador>();
			m_alteradores.ObtenerAlteradores(list);
			for (int i = 0; i < list.Count; i++)
			{
				Alterador alterador = list[i];
				BuffAndDebuffGeneratorHelper.AddOrUpdateBuff<DisplayableBuff, BuffOfMedicalConditionArg>(m_BuffDeCharacter, "Tvalle.Buff.MedicalCondition", this, UpdateArgumentDataHandler, UpdateBuffConfigHandler, alterador.nombre);
				void UpdateArgumentDataHandler(BuffOfMedicalConditionArg argument, bool justInstantiated)
				{
					if (justInstantiated)
					{
						argument.fechaDeContagio = Singleton<TiempoDeJuego>.instance.now;
						argument.fechaDeTratamientoStart = DateTime.MinValue;
						argument.fechaDeTratamientoEnd = DateTime.MinValue;
					}
					argument.painData = LoadData(alterador.nombre, out var painGainT, out var painIncreaseT, out var painExpandT);
					float maxPainGain = MathfExtension.LerpConMedio(1f, 2f, 4f, painGainT);
					float maxPainIncreaseV = MathfExtension.LerpConMedio(1f, 0.5f, 0.25f, painIncreaseT);
					float maxPainExpandV = MathfExtension.LerpConMedio(1f, 1.1f, 1.2f, painExpandT);
					argument.alteratorName = alterador.nombre;
					argument.contagioRate = rate;
					argument.tratamientoRate = 1f;
					argument.tratamientoEfectividad = 1f;
					argument.maxPainGain = maxPainGain;
					argument.maxPainIncreaseV2 = maxPainIncreaseV;
					argument.maxPainExpandV2 = maxPainExpandV;
					argument.esModelo = isModel;
					argument.esSecretaria = false;
					argument.esAsistente = false;
					argument.esMedicalJob = Actividad.running?.ID == "tvalle.jobs.standardizedpatient";
				}
			}
			static void UpdateBuffConfigHandler(DisplayableBuff buff, bool justInstantiated)
			{
			}
		}

		private static GenericDataOfInteractionMultArg[] LoadData(string nombre, out float painGainT, out float painIncreaseT, out float painExpandT)
		{
			List<GenericDataOfInteractionMultArg> list = new List<GenericDataOfInteractionMultArg>();
			switch (nombre)
			{
			case "Sick_Amigdalitis_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg13 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg13.interationReceivedTypes = new InterationReceivedType[2]
				{
					InterationReceivedType.caress,
					InterationReceivedType.manipulateBody
				};
				genericDataOfInteractionMultArg13.fromParts = TriggeringBodyPartHelper.canTouchParts.ToArray();
				genericDataOfInteractionMultArg13.toParts = new SensitiveBodyPart[1] { SensitiveBodyPart.neck };
				list.Add(genericDataOfInteractionMultArg13);
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg14 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg14.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg14.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg14.toParts = new SensitiveBodyPart[1] { SensitiveBodyPart.throatBottom };
				list.Add(genericDataOfInteractionMultArg14);
				painGainT = 0.5f;
				painIncreaseT = (painExpandT = 1f);
				break;
			}
			case "Sick_Constripacion_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg11 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg11.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.caress };
				genericDataOfInteractionMultArg11.fromParts = TriggeringBodyPartHelper.canTouchParts.ToArray();
				genericDataOfInteractionMultArg11.toParts = new SensitiveBodyPart[3]
				{
					ParteDelCuerpoHumano.vientre.GetPart(),
					ParteDelCuerpoHumano.hombligo.GetPart(),
					ParteDelCuerpoHumano.abdomen.GetPart()
				};
				list.Add(genericDataOfInteractionMultArg11);
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg12 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg12.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg12.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg12.toParts = new SensitiveBodyPart[1] { SensitiveBodyPart.anusBottom };
				list.Add(genericDataOfInteractionMultArg12);
				painGainT = 0.6f;
				painIncreaseT = (painExpandT = 1f);
				break;
			}
			case "Sick_ColonIrritable_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg9 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg9.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.caress };
				genericDataOfInteractionMultArg9.fromParts = TriggeringBodyPartHelper.canTouchParts.ToArray();
				genericDataOfInteractionMultArg9.toParts = new SensitiveBodyPart[3]
				{
					ParteDelCuerpoHumano.vientre.GetPart(),
					ParteDelCuerpoHumano.hombligo.GetPart(),
					ParteDelCuerpoHumano.abdomen.GetPart()
				};
				list.Add(genericDataOfInteractionMultArg9);
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg10 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg10.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg10.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg10.toParts = new SensitiveBodyPart[1] { SensitiveBodyPart.anusBottom };
				list.Add(genericDataOfInteractionMultArg10);
				painGainT = 0.6f;
				painIncreaseT = (painExpandT = 1f);
				break;
			}
			case "Sick_FibrocysticBreast_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg8 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg8.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.caress };
				genericDataOfInteractionMultArg8.fromParts = TriggeringBodyPartHelper.canTouchParts.ToArray();
				genericDataOfInteractionMultArg8.toParts = new SensitiveBodyPart[2]
				{
					ParteDelCuerpoHumano.senos.GetPart(),
					ParteDelCuerpoHumano.pezones.GetPart()
				};
				list.Add(genericDataOfInteractionMultArg8);
				painGainT = 0.333f;
				painIncreaseT = (painExpandT = 1f);
				break;
			}
			case "Sick_Fiebre_":
				painGainT = 0f;
				painIncreaseT = (painExpandT = 0f);
				break;
			case "Sick_MucosalVascularProminence_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg7 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg7.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg7.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg7.toParts = new SensitiveBodyPart[2]
				{
					SensitiveBodyPart.anus,
					SensitiveBodyPart.anusWalls
				};
				list.Add(genericDataOfInteractionMultArg7);
				painGainT = 0.3f;
				painIncreaseT = (painExpandT = 0.5f);
				break;
			}
			case "Sick_VaginalCyst_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg6 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg6.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg6.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg6.toParts = new SensitiveBodyPart[2]
				{
					SensitiveBodyPart.vag,
					SensitiveBodyPart.vagWalls
				};
				list.Add(genericDataOfInteractionMultArg6);
				painGainT = 0.5f;
				painIncreaseT = (painExpandT = 0.5f);
				break;
			}
			case "Sick_Hemorroides_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg4 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg4.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.caress };
				genericDataOfInteractionMultArg4.fromParts = TriggeringBodyPartHelper.canTouchParts.ToArray();
				genericDataOfInteractionMultArg4.toParts = new SensitiveBodyPart[1] { SensitiveBodyPart.anus };
				list.Add(genericDataOfInteractionMultArg4);
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg5 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg5.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg5.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg5.toParts = new SensitiveBodyPart[2]
				{
					SensitiveBodyPart.anus,
					SensitiveBodyPart.anusWalls
				};
				list.Add(genericDataOfInteractionMultArg5);
				painGainT = 1f;
				painIncreaseT = (painExpandT = 1f);
				break;
			}
			case "Sick_NabothianCysts_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg3 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg3.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg3.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg3.toParts = new SensitiveBodyPart[1] { SensitiveBodyPart.vagBottom };
				list.Add(genericDataOfInteractionMultArg3);
				painGainT = 0.5f;
				painIncreaseT = (painExpandT = 0.5f);
				break;
			}
			case "Sick_MucosalIrregularity_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg2 = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg2.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg2.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg2.toParts = new SensitiveBodyPart[2]
				{
					SensitiveBodyPart.anusWalls,
					SensitiveBodyPart.anusBottom
				};
				list.Add(genericDataOfInteractionMultArg2);
				painGainT = 0.5f;
				painIncreaseT = (painExpandT = 0.5f);
				break;
			}
			case "Sick_FornixSwelling_":
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg = new GenericDataOfInteractionMultArg();
				genericDataOfInteractionMultArg.interationReceivedTypes = new InterationReceivedType[1] { InterationReceivedType.penetration };
				genericDataOfInteractionMultArg.fromParts = TriggeringBodyPartHelper.canPenetrateParts.ToArray();
				genericDataOfInteractionMultArg.toParts = new SensitiveBodyPart[1] { SensitiveBodyPart.vagBottom };
				list.Add(genericDataOfInteractionMultArg);
				painGainT = 0.5f;
				painIncreaseT = (painExpandT = 0.5f);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(nombre.ToString());
			}
			return list.ToArray();
		}
	}
}
