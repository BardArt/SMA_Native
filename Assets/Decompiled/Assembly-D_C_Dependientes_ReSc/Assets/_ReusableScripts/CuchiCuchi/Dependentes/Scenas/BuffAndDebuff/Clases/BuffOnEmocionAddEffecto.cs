using Assets.Base.Plugins.Runtime;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnEmocionAddEffecto : Efecto<BuffOnEmocionAddEffecto, BuffOnEmocionAddArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento) || !(argument is BuffOnEmocionAddArg buffOnEmocionAddArg))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (!(emocionesHumanasBase == null))
			{
				Emotion emo = buffOnEmocionAddArg.emo;
				ReaccionHumana reaccion = emo.Parse();
				Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
				if (emocion == null)
				{
					Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
					return;
				}
				emocion.sumadorDeValor.ObtenerModificadorNotNull(buffEvento.id).valor.valor = buffOnEmocionAddArg.add;
				float num = ((!emo.IsGood()) ? (-100f) : 100f);
				buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(1f, 13f, MathfExtension.InverseLerpConMedio(0f - num, 0f, num, buffOnEmocionAddArg.add * (float)stacks).InInOutOutPow(2f, 2f, 0.5f)));
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento) || !(argument is BuffOnEmocionAddArg buffOnEmocionAddArg))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (!(emocionesHumanasBase == null))
			{
				Emotion emo = buffOnEmocionAddArg.emo;
				ReaccionHumana reaccion = emo.Parse();
				Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
				if (emocion == null)
				{
					Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				}
				else if (!emocion.sumadorDeValor.TryRemoverModificador(buffEvento.id))
				{
					Debug.LogError("no se puedo remover buff " + buffEvento.id + " no existia en modificables ", caster as MonoBehaviour);
				}
			}
		}
	}
}
