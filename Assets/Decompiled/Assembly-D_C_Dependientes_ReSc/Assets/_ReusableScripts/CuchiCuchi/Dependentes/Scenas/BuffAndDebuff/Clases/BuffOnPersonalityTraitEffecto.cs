using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnPersonalityTraitEffecto : ByInteraccionEnScenaEffecto<BuffOnPersonalityTraitEffecto, BuffOnPersonalityTraitArg>
	{
		protected override void OnApply(object affected, BuffOnPersonalityTraitArg argument, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			Personalidad personalidad = (affected as MonoBehaviour)?.GetComponentEnRoot<Personalidad>();
			if (personalidad == null)
			{
				return;
			}
			PersonalidadRasgoCompleto rasgo = argument.buffOn.trait.Parse();
			PersonalidadDinamica personalidadDinamica = personalidad.currentPersonalidad?.personalidad?.rasgos;
			if (personalidadDinamica != null)
			{
				Modificable mod = personalidadDinamica.GetMod(rasgo);
				if (argument.buffOn.modifier != SimpleModifier.value)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
				}
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat2 = mod.sumable.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -100f, 100f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -100f, 0f, 100f, modificadorDeFloat2.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat2.valor.valor;
					break;
				}
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat = mod.modificable.ObtenerModificadorNotNull(buffEvento.id);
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

		protected override void OnStay(object affected, BuffOnPersonalityTraitArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnPersonalityTraitArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				return;
			}
			Personalidad personalidad = (affected as MonoBehaviour)?.GetComponentEnRoot<Personalidad>();
			if (personalidad == null)
			{
				return;
			}
			PersonalidadRasgoCompleto rasgo = argument.buffOn.trait.Parse();
			PersonalidadDinamica personalidadDinamica = personalidad.currentPersonalidad?.personalidad?.rasgos;
			if (personalidadDinamica == null)
			{
				return;
			}
			Modificable mod = personalidadDinamica.GetMod(rasgo);
			if (argument.buffOn.modifier == SimpleModifier.value)
			{
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					if (!mod.sumable.TryRemoverModificador(evento.id))
					{
						Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
					}
					break;
				case Operation.mult:
					if (!mod.modificable.TryRemoverModificador(evento.id))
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
