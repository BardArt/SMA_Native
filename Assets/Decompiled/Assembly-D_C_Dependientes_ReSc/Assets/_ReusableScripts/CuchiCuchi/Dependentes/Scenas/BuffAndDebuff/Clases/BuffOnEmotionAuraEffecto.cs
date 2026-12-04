using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnEmotionAuraEffecto : ByInteraccionEnScenaEffecto<BuffOnEmotionAuraEffecto, BuffOnEmotionAuraArg>
	{
		protected override void OnApply(object affected, BuffOnEmotionAuraArg argument, object buff, object caster)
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
			Emotion emotion = argument.buffOn.emotion;
			ReaccionHumana reacc = emotion.Parse();
			EmocionAuraProducer.Aura auraNotNull = emocionesHumanasBase.GetComponentNotNull<EmocionAuraProducer>().GetAuraNotNull(reacc);
			switch (argument.buffOn.modifier)
			{
			case SimpleEmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat3 = auraNotNull.sumadorDeValor.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat3.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -100f, 100f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -100f, 0f, 100f, modificadorDeFloat3.valor.valor, 3f, emotion.IsGood());
					argument.actualValue = modificadorDeFloat3.valor.valor;
					break;
				}
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat2 = auraNotNull.multiplicadorDeValor.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.333f, 3f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.333f, 1f, 3f, modificadorDeFloat2.valor.valor, 3f, emotion.IsGood());
					argument.actualValue = modificadorDeFloat2.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case SimpleEmotionModifier.gain:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					Debug.LogError("esto puede da;ar una personaje si este valro es negativo, nunca sumaria placer porejecplo, a no se q fuera una cantiodad muy grande de placer");
					break;
				case Operation.mult:
				{
					float num = ((emotion == Emotion.pleasure) ? 2f : 10f);
					float num2 = ((emotion == Emotion.pleasure) ? 0.5f : 0.1f);
					ModificadorDeFloat modificadorDeFloat = auraNotNull.multiplicadorDeAumento.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, num2, num, 0.25f);
					UpdateQualityAndVisibility(buffEvento, num2, 1f, num, modificadorDeFloat.valor.valor, 3f, emotion.IsGood());
					argument.actualValue = modificadorDeFloat.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
			}
		}

		protected override void OnStay(object affected, BuffOnEmotionAuraArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnEmotionAuraArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (emocionesHumanasBase == null)
			{
				return;
			}
			ReaccionHumana reacc = argument.buffOn.emotion.Parse();
			EmocionAuraProducer.Aura auraNotNull = emocionesHumanasBase.GetComponentNotNull<EmocionAuraProducer>().GetAuraNotNull(reacc);
			switch (argument.buffOn.modifier)
			{
			case SimpleEmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					if (!auraNotNull.sumadorDeValor.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				case Operation.mult:
					if (!auraNotNull.multiplicadorDeValor.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case SimpleEmotionModifier.gain:
				switch (argument.buffOn.operation)
				{
				case Operation.mult:
					if (!auraNotNull.multiplicadorDeAumento.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				case Operation.add:
					break;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
			}
		}
	}
}
