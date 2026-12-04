using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnEmotionIntervalIncreaseOfInteractionEffecto : Efecto<BuffOnEmotionIntervalIncreaseOfInteractionEffecto, BuffOnEmotionIntervalIncreaseOfInteractionArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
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
			BuffOnEmotionIntervalIncreaseOfInteractionArg buffOnEmotionIntervalIncreaseOfInteractionArg = (BuffOnEmotionIntervalIncreaseOfInteractionArg)argument;
			ReaccionHumana emo = buffOnEmotionIntervalIncreaseOfInteractionArg.emo;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(emo);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				return;
			}
			float num = Mathf.Clamp(buffOnEmotionIntervalIncreaseOfInteractionArg.increase, 1E-09f, float.MaxValue);
			if (buffOnEmotionIntervalIncreaseOfInteractionArg.changedByFatigue)
			{
				Character character = (affected as MonoBehaviour)?.GetComponentEnRoot<Character>();
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString, 1f);
				buffOnEmotionIntervalIncreaseOfInteractionArg.substractedByFatigue = 1f / Mathf.Lerp(1f, buffOnEmotionIntervalIncreaseOfInteractionArg.increase, applyableFatigueMod);
				num = buffOnEmotionIntervalIncreaseOfInteractionArg.increase * buffOnEmotionIntervalIncreaseOfInteractionArg.substractedByFatigue;
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOnEmotionIntervalIncreaseOfInteractionArg.data.Length; i++)
			{
				BuffOnEmotionIntervalIncreaseOfInteractionArg.Data data = buffOnEmotionIntervalIncreaseOfInteractionArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional modificadorTradicionalNotNull = componentNotNull.GetModificadorTradicionalNotNull(data.tipo, data.estimuladas[j], data.estiulante, data.direccion);
					(buffOnEmotionIntervalIncreaseOfInteractionArg.tipo switch
					{
						BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.minMax => modificadorTradicionalNotNull.interPositionMinMaxModificable.ObtenerModificadorNotNull(buffEvento.id), 
						BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.min => modificadorTradicionalNotNull.interPositionMinModificable.ObtenerModificadorNotNull(buffEvento.id), 
						BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.max => modificadorTradicionalNotNull.interPositionMaxModificable.ObtenerModificadorNotNull(buffEvento.id), 
						_ => throw new ArgumentOutOfRangeException(buffOnEmotionIntervalIncreaseOfInteractionArg.tipo.ToString()), 
					}).valor.valor = num;
				}
			}
			(buffEvento as DisplayableBuff)?.UpdateQualityAndVisibility(0.2f, 1f, 5f, num, 2f, emo.EsPositiva());
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				Debug.LogError("no se puedo encontrar BuffEvento ", caster as MonoBehaviour);
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (emocionesHumanasBase == null)
			{
				Debug.LogError("no se puedo encontrar EmocionesHumanasBase ", caster as MonoBehaviour);
				return;
			}
			BuffOnEmotionIntervalIncreaseOfInteractionArg buffOnEmotionIntervalIncreaseOfInteractionArg = (BuffOnEmotionIntervalIncreaseOfInteractionArg)argument;
			ReaccionHumana emo = buffOnEmotionIntervalIncreaseOfInteractionArg.emo;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(emo);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				return;
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOnEmotionIntervalIncreaseOfInteractionArg.data.Length; i++)
			{
				BuffOnEmotionIntervalIncreaseOfInteractionArg.Data data = buffOnEmotionIntervalIncreaseOfInteractionArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional modificadorTradicional = componentNotNull.GetModificadorTradicional(data.tipo, data.estimuladas[j], data.estiulante, data.direccion);
					ModificableDeFloat modificableDeFloat = buffOnEmotionIntervalIncreaseOfInteractionArg.tipo switch
					{
						BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.minMax => modificadorTradicional?.interPositionMinMaxModificable, 
						BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.min => modificadorTradicional?.interPositionMinModificable, 
						BuffOnEmotionIntervalIncreaseOfInteractionArg.Tipo.max => modificadorTradicional?.interPositionMaxModificable, 
						_ => throw new ArgumentOutOfRangeException(buffOnEmotionIntervalIncreaseOfInteractionArg.tipo.ToString()), 
					};
					if (modificadorTradicional == null || !modificableDeFloat.TryRemoverModificador(buffEvento.id))
					{
						Debug.LogError("no se puedo remover buff " + buffEvento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
				}
			}
		}
	}
}
