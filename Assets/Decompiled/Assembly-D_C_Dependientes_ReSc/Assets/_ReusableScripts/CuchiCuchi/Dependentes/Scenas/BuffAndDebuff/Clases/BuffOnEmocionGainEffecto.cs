using Assets.Base.Plugins.Runtime;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnEmocionGainEffecto : Efecto<BuffOnEmocionGainEffecto, BuffOnEmocionGainArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento) || !(argument is BuffOnEmocionGainArg buffOnEmocionGainArg))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (!(emocionesHumanasBase == null))
			{
				Emotion emo = buffOnEmocionGainArg.emo;
				ReaccionHumana reaccion = emo.Parse();
				Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
				if (emocion == null)
				{
					Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
					return;
				}
				emocion.multiplicadorDeAumento.ObtenerModificadorNotNull(buffEvento.id).valor.valor = buffOnEmocionGainArg.gainMod;
				float num = ((!emo.IsGood()) ? 0.1f : 10f);
				buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(1f, 13f, MathfExtension.InverseLerpConMedio(1f / num, 1f, num, buffOnEmocionGainArg.gainMod * (float)stacks).InInOutOutPow(2f, 2f, 0.5f)));
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento) || !(argument is BuffOnEmocionGainArg buffOnEmocionGainArg))
			{
				return;
			}
			EmocionesHumanasBase emocionesHumanasBase = (affected as MonoBehaviour)?.GetComponentEnRoot<EmocionesHumanasBase>();
			if (!(emocionesHumanasBase == null))
			{
				Emotion emo = buffOnEmocionGainArg.emo;
				ReaccionHumana reaccion = emo.Parse();
				Emocion emocion = emocionesHumanasBase.ObtenerEmocion(reaccion);
				if (emocion == null)
				{
					Debug.LogError("no se puedo encontrar emo " + emo, caster as MonoBehaviour);
				}
				else if (!emocion.multiplicadorDeAumento.TryRemoverModificador(buffEvento.id))
				{
					Debug.LogError("no se puedo remover buff " + buffEvento.id + " no existia en modificables ", caster as MonoBehaviour);
				}
			}
		}
	}
}
