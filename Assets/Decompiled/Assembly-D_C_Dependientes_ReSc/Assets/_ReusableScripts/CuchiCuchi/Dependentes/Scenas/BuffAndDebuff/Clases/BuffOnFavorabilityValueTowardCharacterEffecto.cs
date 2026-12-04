using System;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnFavorabilityValueTowardCharacterEffecto : Efecto<BuffOnFavorabilityValueTowardCharacterEffecto, BuffOnFavorabilityTowardCharacterValueArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			BuffEvento buffEvento = (BuffEvento)buff;
			BuffOnFavorabilityTowardCharacterValueArg buffOnFavorabilityTowardCharacterValueArg = (BuffOnFavorabilityTowardCharacterValueArg)argument;
			ConsentToHero consentToHero = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentToHero>();
			if (!(consentToHero == null))
			{
				consentToHero.GetComponentNotNull<EmocionHacia>().GetHaciaNotNull(buffOnFavorabilityTowardCharacterValueArg.towardID).sumadorDeValor.ObtenerModificadorNotNull(buffEvento.id).valor.valor = Mathf.Clamp(buffOnFavorabilityTowardCharacterValueArg.add * (float)stacks, -33f, 33f);
				buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(1f, 13f, MathfExtension.InverseLerpConMedio(-66f, 0f, 66f, buffOnFavorabilityTowardCharacterValueArg.add * (float)stacks).InInOutOutPow(2f, 2f, 0.5f)));
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Evento evento = (Evento)buff;
			BuffOnFavorabilityTowardCharacterValueArg buffOnFavorabilityTowardCharacterValueArg = (BuffOnFavorabilityTowardCharacterValueArg)argument;
			ConsentToHero consentToHero = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentToHero>();
			if (!(consentToHero == null) && !consentToHero.GetComponentNotNull<EmocionHacia>().GetHaciaNotNull(buffOnFavorabilityTowardCharacterValueArg.towardID).sumadorDeValor.TryRemoverModificador(evento.id))
			{
				Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
			}
		}
	}
}
