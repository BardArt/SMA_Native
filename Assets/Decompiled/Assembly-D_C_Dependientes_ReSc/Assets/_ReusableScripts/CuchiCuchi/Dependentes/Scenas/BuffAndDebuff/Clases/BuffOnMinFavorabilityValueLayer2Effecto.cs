using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnMinFavorabilityValueLayer2Effecto : Efecto<BuffOnMinFavorabilityValueLayer2Effecto, BuffOnMinFavorabilityValueLayer2Arg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			BuffEvento buffEvento = (BuffEvento)buff;
			BuffOnMinFavorabilityValueLayer2Arg buffOnMinFavorabilityValueLayer2Arg = (BuffOnMinFavorabilityValueLayer2Arg)argument;
			buffOnMinFavorabilityValueLayer2Arg.flagUpdateNonLocalizedTextV2 = true;
			ConsentToHero consentToHero = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentToHero>();
			if (!(consentToHero == null))
			{
				consentToHero.GetComponentNotNull<EmocionHacia>().GetHaciaNotNull(buffOnMinFavorabilityValueLayer2Arg.towardID).minimoLimiteValor.ObtenerModificadorNotNull(buffEvento.id).valor.valor = buffOnMinFavorabilityValueLayer2Arg.value;
				buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(7f, 13f, (buffOnMinFavorabilityValueLayer2Arg.value / 100f).OutPow(4f)));
			}
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Evento evento = (Evento)buff;
			BuffOnMinFavorabilityValueLayer2Arg buffOnMinFavorabilityValueLayer2Arg = (BuffOnMinFavorabilityValueLayer2Arg)argument;
			ConsentToHero consentToHero = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentToHero>();
			if (!(consentToHero == null) && !consentToHero.GetComponentNotNull<EmocionHacia>().GetHaciaNotNull(buffOnMinFavorabilityValueLayer2Arg.towardID).minimoLimiteValor.TryRemoverModificador(evento.id))
			{
				Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}
	}
}
