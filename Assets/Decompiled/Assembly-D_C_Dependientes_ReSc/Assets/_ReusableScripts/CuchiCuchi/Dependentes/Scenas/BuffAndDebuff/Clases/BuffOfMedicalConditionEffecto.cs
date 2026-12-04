using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.CondicionesMedicas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOfMedicalConditionEffecto : Efecto<BuffOfMedicalConditionEffecto, BuffOfMedicalConditionArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			AlteradoresDeAparienciaFemenina alteradoresDeAparienciaFemenina = (affected as MonoBehaviour)?.GetComponentEnRoot<AlteradoresDeAparienciaFemenina>();
			if (emocionesHumanasBase == null || alteradoresDeAparienciaFemenina == null)
			{
				return;
			}
			BuffOfMedicalConditionArg buffOfMedicalConditionArg = (BuffOfMedicalConditionArg)argument;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(ReaccionHumana.dolor);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + ReaccionHumana.dolor, caster as MonoBehaviour);
				return;
			}
			Alterador alterador = alteradoresDeAparienciaFemenina.Obtener(buffOfMedicalConditionArg.alteratorName);
			if (alterador == null)
			{
				Debug.LogError("no se puedo encontrar alterador " + buffOfMedicalConditionArg.alteratorName, caster as MonoBehaviour);
				return;
			}
			if (alterador.cantidadDeModificadores == 0)
			{
				Debug.LogError("alterador " + buffOfMedicalConditionArg.alteratorName + " no tiene modificadores", caster as MonoBehaviour);
				return;
			}
			List<float> list = new List<float>(alterador.cantidadDeModificadores);
			alterador.ExportarModificadores(list);
			float num = Mathf.Clamp01(list[0]);
			float b;
			float value;
			float value2;
			if (!buffOfMedicalConditionArg.esMedicalJob)
			{
				value = Mathf.Lerp(buffOfMedicalConditionArg.maxPainGain, 1f, 0.9f);
				value2 = Mathf.Lerp(buffOfMedicalConditionArg.maxPainExpandV2, 1f, 0.9f);
				b = Mathf.Lerp(buffOfMedicalConditionArg.maxPainIncreaseV2, 1f, 0.9f);
				value = Mathf.Clamp(value, 1E-09f, float.MaxValue);
				value2 = Mathf.Clamp(value2, 1E-09f, float.MaxValue);
				value2 = Mathf.Clamp(value2, 1E-09f, float.MaxValue);
			}
			else
			{
				value = Mathf.Clamp(buffOfMedicalConditionArg.maxPainGain, 1E-09f, float.MaxValue);
				b = Mathf.Clamp(buffOfMedicalConditionArg.maxPainIncreaseV2, 1E-09f, float.MaxValue);
				value2 = Mathf.Clamp(buffOfMedicalConditionArg.maxPainExpandV2, 1E-09f, float.MaxValue);
			}
			DateTime now = Singleton<TiempoDeJuego>.instance.now;
			float num2;
			if (!buffOfMedicalConditionArg.esModelo)
			{
				num2 = Mathf.Clamp(num, 0f, 0.7425f);
			}
			else if (now >= buffOfMedicalConditionArg.fechaDeTratamientoStart && now <= buffOfMedicalConditionArg.fechaDeTratamientoEnd)
			{
				float b2 = Mathf.Lerp(0.7425f, 0f, buffOfMedicalConditionArg.tratamientoEfectividad);
				float b3 = 1f * buffOfMedicalConditionArg.tratamientoRate;
				float x = Mathf.InverseLerp(0f, b3, (float)(Singleton<TiempoDeJuego>.instance.now - buffOfMedicalConditionArg.fechaDeTratamientoStart).TotalDays / 7f);
				num2 = Mathf.Lerp(num, b2, x.InPow(6f));
				num2 = Mathf.Clamp01(num2);
			}
			else
			{
				float b4 = 0.5f * buffOfMedicalConditionArg.contagioRate;
				float num3 = Mathf.InverseLerp(0f, b4, (float)(Singleton<TiempoDeJuego>.instance.now - buffOfMedicalConditionArg.fechaDeContagio).TotalDays / 365.2425f);
				num2 = Mathf.Clamp01(num + num3);
			}
			list[0] = num2;
			alterador.Modificar(list);
			float t = (buffOfMedicalConditionArg.lastSicknessLvl = AlteracionesDeCondicionesMedicas.GetSickessLvl(num2));
			float valor = Mathf.Lerp(1f, value, t);
			float valor2 = Mathf.Lerp(1f, b, t);
			float valor3 = Mathf.Lerp(1f, value2, t);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOfMedicalConditionArg.painData.Length; i++)
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg = buffOfMedicalConditionArg.painData[i];
				InterationReceivedType[] interationReceivedTypes = genericDataOfInteractionMultArg.interationReceivedTypes;
				foreach (InterationReceivedType interationReceivedType in interationReceivedTypes)
				{
					TriggeringBodyPart[] fromParts = genericDataOfInteractionMultArg.fromParts;
					foreach (TriggeringBodyPart fromPart in fromParts)
					{
						SensitiveBodyPart[] toParts = genericDataOfInteractionMultArg.toParts;
						foreach (SensitiveBodyPart toPart in toParts)
						{
							ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvancedNotNull = componentNotNull.GetModificadorAdvancedNotNull(interationReceivedType, fromPart, toPart);
							ModificadorDeFloat modificadorDeFloat = modificadorAdvancedNotNull.gainModificable.ObtenerModificadorNotNull(buffEvento.id);
							ModificadorDeFloat modificadorDeFloat2 = modificadorAdvancedNotNull.interPositionMinMaxModificable.ObtenerModificadorNotNull(buffEvento.id);
							ModificadorDeFloat modificadorDeFloat3 = modificadorAdvancedNotNull.interExpandModificable.ObtenerModificadorNotNull(buffEvento.id);
							modificadorDeFloat.valor.valor = valor;
							modificadorDeFloat2.valor.valor = valor2;
							modificadorDeFloat3.valor.valor = valor3;
						}
					}
				}
			}
			if (buffEvento is DisplayableBuff)
			{
				(buffEvento as DisplayableBuff).quality = ItemQuality.Doomed;
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (emocionesHumanasBase == null)
			{
				return;
			}
			BuffOfMedicalConditionArg buffOfMedicalConditionArg = (BuffOfMedicalConditionArg)argument;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(ReaccionHumana.dolor);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + ReaccionHumana.dolor, caster as MonoBehaviour);
				return;
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOfMedicalConditionArg.painData.Length; i++)
			{
				GenericDataOfInteractionMultArg genericDataOfInteractionMultArg = buffOfMedicalConditionArg.painData[i];
				InterationReceivedType[] interationReceivedTypes = genericDataOfInteractionMultArg.interationReceivedTypes;
				foreach (InterationReceivedType interationReceivedType in interationReceivedTypes)
				{
					SensitiveBodyPart[] toParts = genericDataOfInteractionMultArg.toParts;
					foreach (SensitiveBodyPart toPart in toParts)
					{
						TriggeringBodyPart[] fromParts = genericDataOfInteractionMultArg.fromParts;
						foreach (TriggeringBodyPart fromPart in fromParts)
						{
							ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvancedNotNull = componentNotNull.GetModificadorAdvancedNotNull(interationReceivedType, fromPart, toPart);
							if (modificadorAdvancedNotNull == null || !modificadorAdvancedNotNull.gainModificable.TryRemoverModificador(buffEvento.id) || !modificadorAdvancedNotNull.interExpandModificable.TryRemoverModificador(buffEvento.id))
							{
								Debug.LogError("no se puedo remover buff " + buffEvento.id + " no existia en modificables ", caster as MonoBehaviour);
							}
						}
					}
				}
			}
		}
	}
}
