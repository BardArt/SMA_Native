using System;
using Assets.TValle.BeachGirl;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnEmotionEffecto : ByInteraccionEnScenaEffecto<BuffOnEmotionEffecto, BuffOnEmotionArg>
	{
		protected override void OnApply(object affected, BuffOnEmotionArg argument, object buff, object caster)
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
			ReaccionHumana reaccion = emotion.Parse();
			bool notInverted = (!(emocionesHumanasBase.owner is IMaleCharacter) || emotion != Emotion.pleasure) && emotion.IsGood();
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emotion, caster as MonoBehaviour);
				return;
			}
			switch (argument.buffOn.modifier)
			{
			case EmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat4 = emocion.sumadorDeValor.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat4.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -100f, 100f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -100f, 0f, 100f, modificadorDeFloat4.valor.valor, 3f, notInverted);
					argument.actualValue = modificadorDeFloat4.valor.valor;
					break;
				}
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat3 = emocion.multiplicadorDeValor.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat3.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.333f, 3f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.333f, 1f, 3f, modificadorDeFloat3.valor.valor, 3f, notInverted);
					argument.actualValue = modificadorDeFloat3.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case EmotionModifier.minValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat2 = emocion.minimoLimiteValorSumado.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -100f, 99f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -100f, 0f, 99f, modificadorDeFloat2.valor.valor, 3f, notInverted);
					argument.actualValue = modificadorDeFloat2.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				case Operation.mult:
					break;
				}
				break;
			case EmotionModifier.maxValue:
			{
				Operation operation = argument.buffOn.operation;
				if (operation != Operation.add && operation != Operation.mult)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			}
			case EmotionModifier.gain:
				switch (argument.buffOn.operation)
				{
				case Operation.mult:
				{
					float num = ((emotion == Emotion.pleasure) ? 2f : 10f);
					float num2 = ((emotion == Emotion.pleasure) ? 0.5f : 0.1f);
					ModificadorDeFloat modificadorDeFloat = emocion.multiplicadorDeAumento.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, num2, num, 0.25f);
					UpdateQualityAndVisibility(buffEvento, num2, 1f, num, modificadorDeFloat.valor.valor, 3f, notInverted);
					argument.actualValue = modificadorDeFloat.valor.valor;
					break;
				}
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

		protected override void OnStay(object affected, BuffOnEmotionArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnEmotionArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				Debug.LogError("no se puedo remover buff, buff no es valido ", caster as MonoBehaviour);
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (emocionesHumanasBase == null)
			{
				return;
			}
			Emotion emotion = argument.buffOn.emotion;
			ReaccionHumana reaccion = emotion.Parse();
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emotion, caster as MonoBehaviour);
				return;
			}
			switch (argument.buffOn.modifier)
			{
			case EmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					if (!emocion.sumadorDeValor.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				case Operation.mult:
					if (!emocion.multiplicadorDeValor.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case EmotionModifier.minValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					if (!emocion.minimoLimiteValorSumado.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				case Operation.mult:
					break;
				}
				break;
			case EmotionModifier.maxValue:
			{
				Operation operation = argument.buffOn.operation;
				if (operation != Operation.add && operation != Operation.mult)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			}
			case EmotionModifier.gain:
				switch (argument.buffOn.operation)
				{
				case Operation.mult:
					if (!emocion.multiplicadorDeAumento.TryRemoverModificador(evento.id))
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
