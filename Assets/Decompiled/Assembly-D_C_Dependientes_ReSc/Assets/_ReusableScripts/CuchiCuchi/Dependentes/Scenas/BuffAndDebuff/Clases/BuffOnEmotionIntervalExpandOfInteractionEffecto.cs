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
	public class BuffOnEmotionIntervalExpandOfInteractionEffecto : Efecto<BuffOnEmotionIntervalExpandOfInteractionEffecto, BuffOnEmotionIntervalExpandOfInteractionArg>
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
			BuffOnEmotionIntervalExpandOfInteractionArg buffOnEmotionIntervalExpandOfInteractionArg = (BuffOnEmotionIntervalExpandOfInteractionArg)argument;
			ReaccionHumana emo = buffOnEmotionIntervalExpandOfInteractionArg.emo;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(emo);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				return;
			}
			float num = Mathf.Clamp(buffOnEmotionIntervalExpandOfInteractionArg.expand, 1E-09f, float.MaxValue);
			if (buffOnEmotionIntervalExpandOfInteractionArg.changedByFatigue)
			{
				Character character = (affected as MonoBehaviour)?.GetComponentEnRoot<Character>();
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString, 1f);
				buffOnEmotionIntervalExpandOfInteractionArg.substractedByFatigue = 1f / Mathf.Lerp(1f, buffOnEmotionIntervalExpandOfInteractionArg.expand, applyableFatigueMod);
				num = buffOnEmotionIntervalExpandOfInteractionArg.expand * buffOnEmotionIntervalExpandOfInteractionArg.substractedByFatigue;
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOnEmotionIntervalExpandOfInteractionArg.data.Length; i++)
			{
				BuffOnEmotionIntervalExpandOfInteractionArg.Data data = buffOnEmotionIntervalExpandOfInteractionArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					componentNotNull.GetModificadorTradicionalNotNull(data.tipo, data.estimuladas[j], data.estiulante, data.direccion).interExpandModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = num;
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
			BuffOnEmotionIntervalExpandOfInteractionArg buffOnEmotionIntervalExpandOfInteractionArg = (BuffOnEmotionIntervalExpandOfInteractionArg)argument;
			ReaccionHumana emo = buffOnEmotionIntervalExpandOfInteractionArg.emo;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(emo);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				return;
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOnEmotionIntervalExpandOfInteractionArg.data.Length; i++)
			{
				BuffOnEmotionIntervalExpandOfInteractionArg.Data data = buffOnEmotionIntervalExpandOfInteractionArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional modificadorTradicional = componentNotNull.GetModificadorTradicional(data.tipo, data.estimuladas[j], data.estiulante, data.direccion);
					if (modificadorTradicional == null || !modificadorTradicional.interExpandModificable.TryRemoverModificador(buffEvento.id))
					{
						Debug.LogError("no se puedo remover buff " + buffEvento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
				}
			}
		}
	}
}
