using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnEmotionGainOfInteractionEffecto : Efecto<BuffOnEmotionGainOfInteractionEffecto, BuffOnEmotionGainOfInteractionArg>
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
			BuffOnEmotionGainOfInteractionArg buffOnEmotionGainOfInteractionArg = (BuffOnEmotionGainOfInteractionArg)argument;
			ReaccionHumana emo = buffOnEmotionGainOfInteractionArg.emo;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(emo);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				return;
			}
			float num = Mathf.Clamp(buffOnEmotionGainOfInteractionArg.gain, 1E-09f, float.MaxValue);
			if (buffOnEmotionGainOfInteractionArg.changedByFatigue)
			{
				Character character = (affected as MonoBehaviour)?.GetComponentEnRoot<Character>();
				float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, character.ID_UnicoString, 1f);
				buffOnEmotionGainOfInteractionArg.substractedByFatigue = 1f / Mathf.Lerp(1f, buffOnEmotionGainOfInteractionArg.gain, applyableFatigueMod);
				num = buffOnEmotionGainOfInteractionArg.gain * buffOnEmotionGainOfInteractionArg.substractedByFatigue;
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOnEmotionGainOfInteractionArg.data.Length; i++)
			{
				BuffOnEmotionGainOfInteractionArg.Data data = buffOnEmotionGainOfInteractionArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano = data.estimuladas[j];
					componentNotNull.GetModificadorTradicionalNotNull(data.tipo, parteDelCuerpoHumano, data.estiulante, data.direccion).gainModificable.ObtenerModificadorNotNull(buffEvento.id).valor.valor = num;
				}
			}
			(buffEvento as DisplayableBuff)?.UpdateQualityAndVisibility(0.1f, 1f, 10f, num, 3f, emo.EsPositiva());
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
			BuffOnEmotionGainOfInteractionArg buffOnEmotionGainOfInteractionArg = (BuffOnEmotionGainOfInteractionArg)argument;
			ReaccionHumana emo = buffOnEmotionGainOfInteractionArg.emo;
			Emocion emocion = emocionesHumanasBase.ObtenerEmocion(emo);
			if (emocion == null)
			{
				Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				return;
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion componentNotNull = emocion.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			for (int i = 0; i < buffOnEmotionGainOfInteractionArg.data.Length; i++)
			{
				BuffOnEmotionGainOfInteractionArg.Data data = buffOnEmotionGainOfInteractionArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano = data.estimuladas[j];
					ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional modificadorTradicional = componentNotNull.GetModificadorTradicional(data.tipo, parteDelCuerpoHumano, data.estiulante, data.direccion);
					if (modificadorTradicional == null || !modificadorTradicional.gainModificable.TryRemoverModificador(buffEvento.id))
					{
						Debug.LogError("no se puedo remover buff " + buffEvento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
				}
			}
		}
	}
}
