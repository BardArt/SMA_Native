using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnFavorabilityReqOfInteractionEffecto : ByInteraccionEnScenaEffecto<BuffOnFavorabilityReqOfInteractionEffecto, BuffOnFavorabilityReqOfInteractionArg>
	{
		protected override void OnApply(object affected, BuffOnFavorabilityReqOfInteractionArg argument, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			ConsentNecesario consentNecesario = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentNecesario>();
			if (!(consentNecesario == null))
			{
				int count;
				ParteDelCuerpoHumano part = argument.buffOn.toPart.GetPart(out count);
				ParteQuePuedeEstimular partSimple = argument.buffOn.fromPart.GetPartSimple();
				DireccionDeEstimulo direccion;
				TipoDeEstimulo tipoDeEstimuloSimple = argument.buffOn.interationReceivedType.GetTipoDeEstimuloSimple(out direccion);
				if (argument.buffOn.modifier != SimpleModifier.value)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
				}
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					throw new NotImplementedException();
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat = consentNecesario.GetModificadorNotNull(ConsentNecesario.Contexto.buff, tipoDeEstimuloSimple, part, partSimple, direccion).modificable.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.1f, 10f, 0.35f, count);
					UpdateQualityAndVisibility(buffEvento, 0.1f, 1f, 10f, modificadorDeFloat.valor.valor, 3f, notInverted: false);
					argument.actualValue = modificadorDeFloat.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
			}
		}

		protected override void OnStay(object affected, BuffOnFavorabilityReqOfInteractionArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnFavorabilityReqOfInteractionArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				return;
			}
			ConsentNecesario consentNecesario = (affected as MonoBehaviour)?.GetComponentEnRoot<ConsentNecesario>();
			if (consentNecesario == null)
			{
				return;
			}
			ParteDelCuerpoHumano part = argument.buffOn.toPart.GetPart();
			ParteQuePuedeEstimular partSimple = argument.buffOn.fromPart.GetPartSimple();
			DireccionDeEstimulo direccion;
			TipoDeEstimulo tipoDeEstimuloSimple = argument.buffOn.interationReceivedType.GetTipoDeEstimuloSimple(out direccion);
			if (argument.buffOn.modifier == SimpleModifier.value)
			{
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					throw new NotImplementedException();
				case Operation.mult:
				{
					foreach (ConsentNecesario.Contexto item in typeof(ConsentNecesario.Contexto).GetEnumValoresLimpiosObject())
					{
						consentNecesario.GetModificador(item, tipoDeEstimuloSimple, part, partSimple, direccion)?.modificable.TryRemoverModificador(evento.id);
					}
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				return;
			}
			throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
		}
	}
}
