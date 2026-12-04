using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnEmotionTowardCharacterEffecto : ByInteraccionEnScenaEffecto<BuffOnEmotionTowardCharacterEffecto, BuffOnEmotionTowardCharacterArg>
	{
		protected override void OnApply(object affected, BuffOnEmotionTowardCharacterArg argument, object buff, object caster)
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
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emotion, caster as MonoBehaviour);
				return;
			}
			EmocionHacia.Hacia haciaNotNull = emocion.GetComponentNotNull<EmocionHacia>().GetHaciaNotNull(argument.buffOn.towardID);
			switch (argument.buffOn.modifier)
			{
			case EmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat4 = haciaNotNull.sumadorDeValor.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat4.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -100f, 100f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -100f, 0f, 100f, modificadorDeFloat4.valor.valor, 2f, emotion.IsGood());
					argument.actualValue = modificadorDeFloat4.valor.valor;
					break;
				}
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat3 = haciaNotNull.multiplicadorDeValor.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat3.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.333f, 3f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.333f, 1f, 3f, modificadorDeFloat3.valor.valor, 3f, emotion.IsGood());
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
					ModificadorDeFloat modificadorDeFloat2 = haciaNotNull.minimoLimiteValor.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -100f, 99f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -100f, 0f, 99f, modificadorDeFloat2.valor.valor, 2f, emotion.IsGood());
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
					ModificadorDeFloat modificadorDeFloat = haciaNotNull.multiplicadorDeAumento.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.1f, 10f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.1f, 1f, 10f, modificadorDeFloat.valor.valor, 3f, emotion.IsGood());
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

		protected override void OnStay(object affected, BuffOnEmotionTowardCharacterArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnEmotionTowardCharacterArg argument, object buff, object caster)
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
			Emotion emotion = argument.buffOn.emotion;
			ReaccionHumana reaccion = emotion.Parse();
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emotion, caster as MonoBehaviour);
				return;
			}
			EmocionHacia.Hacia haciaNotNull = emocion.GetComponentNotNull<EmocionHacia>().GetHaciaNotNull(argument.buffOn.towardID);
			switch (argument.buffOn.modifier)
			{
			case EmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					if (!haciaNotNull.sumadorDeValor.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				case Operation.mult:
					if (!haciaNotNull.multiplicadorDeValor.TryRemoverModificador(evento.id))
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
					if (!haciaNotNull.minimoLimiteValor.TryRemoverModificador(evento.id))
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
					if (!haciaNotNull.multiplicadorDeAumento.TryRemoverModificador(evento.id))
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
