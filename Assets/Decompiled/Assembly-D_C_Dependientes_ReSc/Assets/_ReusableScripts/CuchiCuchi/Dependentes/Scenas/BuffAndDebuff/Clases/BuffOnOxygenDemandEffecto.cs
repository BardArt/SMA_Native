using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnOxygenDemandEffecto : ByInteraccionEnScenaEffecto<BuffOnOxygenDemandEffecto, BuffOnOxygenDemandArg>
	{
		protected override void OnApply(object affected, BuffOnOxygenDemandArg argument, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			ICharacterRespirador characterRespirador = (affected as MonoBehaviour)?.GetComponentEnRoot<ICharacterRespirador>();
			if (characterRespirador != null)
			{
				if (argument.buffOn.modifier != SimpleModifier.value)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
				}
				if (argument.buffOn.operation != ProductOperation.mult)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				ModificadorDeFloat modificadorDeFloat = characterRespirador.demandaDeOxigenoModificable.ObtenerModificadorNotNull(buffEvento.id);
				modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.1f, 10f, 0.25f);
				UpdateQualityAndVisibility(buffEvento, 0.1f, 1f, 10f, modificadorDeFloat.valor.valor, 3f, notInverted: false);
				argument.actualValue = modificadorDeFloat.valor.valor;
			}
		}

		protected override void OnStay(object affected, BuffOnOxygenDemandArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnOxygenDemandArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				return;
			}
			ICharacterRespirador characterRespirador = (affected as MonoBehaviour)?.GetComponentEnRoot<ICharacterRespirador>();
			if (characterRespirador != null)
			{
				if (argument.buffOn.modifier != SimpleModifier.value)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
				}
				if (argument.buffOn.operation != ProductOperation.mult)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				if (!characterRespirador.demandaDeOxigenoModificable.TryRemoverModificador(evento.id))
				{
					Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
				}
			}
		}
	}
}
