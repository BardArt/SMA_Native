using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnKarmaEffecto : ByInteraccionEnScenaEffecto<BuffOnKarmaEffecto, BuffOnKarmaArg>
	{
		protected override void OnApply(object affected, BuffOnKarmaArg argument, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			ICharacterKarma characterKarma = (affected as MonoBehaviour)?.GetComponentEnRoot<ICharacterKarma>();
			if (characterKarma != null)
			{
				if (argument.buffOn.modifier != SimpleModifier.value)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
				}
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat2 = characterKarma.sumable.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -100f, 100f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -100f, 0f, 100f, modificadorDeFloat2.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat2.valor.valor;
					break;
				}
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat = characterKarma.modificable.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.1f, 10f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.1f, 1f, 10f, modificadorDeFloat.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
			}
		}

		protected override void OnStay(object affected, BuffOnKarmaArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnKarmaArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				return;
			}
			ICharacterKarma characterKarma = (affected as MonoBehaviour)?.GetComponentEnRoot<ICharacterKarma>();
			if (characterKarma == null)
			{
				return;
			}
			if (argument.buffOn.modifier == SimpleModifier.value)
			{
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					if (!characterKarma.sumable.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				case Operation.mult:
					if (!characterKarma.modificable.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				return;
			}
			throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
		}
	}
}
