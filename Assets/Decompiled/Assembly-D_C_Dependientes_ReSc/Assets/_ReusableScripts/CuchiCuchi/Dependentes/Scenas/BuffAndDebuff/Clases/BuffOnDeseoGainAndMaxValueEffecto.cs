using System;
using Assets.Base.Plugins.Runtime;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnDeseoGainAndMaxValueEffecto : Efecto<BuffOnDeseoGainAndMaxValueEffecto, BuffOnDeseoGainAndMaxValueArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento) || !(argument is BuffOnDeseoGainAndMaxValueArg buffOnDeseoGainAndMaxValueArg))
			{
				return;
			}
			Deseos deseos = (affected as MonoBehaviour)?.GetComponentEnRoot<Deseos>();
			if (!(deseos == null))
			{
				ModificadorDeFloat modificadorDeFloat;
				ModificadorDeFloat modificadorDeFloat2;
				switch (buffOnDeseoGainAndMaxValueArg.des)
				{
				case Desires.All:
				case Desires.None:
					return;
				case Desires.Crotch:
					modificadorDeFloat = deseos.modificablesGains.entrepierna.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2 = deseos.valoresMaximosSumablePercentage.entrepierna.ObtenerModificadorNotNull(buffEvento.id);
					break;
				case Desires.Ass:
					modificadorDeFloat = deseos.modificablesGains.trasero.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2 = deseos.valoresMaximosSumablePercentage.trasero.ObtenerModificadorNotNull(buffEvento.id);
					break;
				case Desires.Breast:
					modificadorDeFloat = deseos.modificablesGains.senos.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2 = deseos.valoresMaximosSumablePercentage.senos.ObtenerModificadorNotNull(buffEvento.id);
					break;
				case Desires.Mouth:
					modificadorDeFloat = deseos.modificablesGains.labios.ObtenerModificadorNotNull(buffEvento.id);
					modificadorDeFloat2 = deseos.valoresMaximosSumablePercentage.labios.ObtenerModificadorNotNull(buffEvento.id);
					break;
				default:
					throw new ArgumentOutOfRangeException(buffOnDeseoGainAndMaxValueArg.des.ToString());
				}
				modificadorDeFloat.valor.valor = (modificadorDeFloat2.valor.valor = buffOnDeseoGainAndMaxValueArg.mod);
				buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(1f, 13f, MathfExtension.InverseLerpConMedio(0.2f, 1f, 5f, buffOnDeseoGainAndMaxValueArg.mod * (float)stacks).InInOutOutPow(2f, 2f, 0.5f)));
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento) || !(argument is BuffOnDeseoGainAndMaxValueArg buffOnDeseoGainAndMaxValueArg))
			{
				return;
			}
			Deseos deseos = (affected as MonoBehaviour)?.GetComponentEnRoot<Deseos>();
			if (!(deseos == null))
			{
				switch (buffOnDeseoGainAndMaxValueArg.des)
				{
				case Desires.All:
				case Desires.None:
					break;
				case Desires.Crotch:
					deseos.modificablesGains.entrepierna.TryRemoverModificador(buffEvento.id);
					deseos.valoresMaximosSumablePercentage.entrepierna.TryRemoverModificador(buffEvento.id);
					break;
				case Desires.Ass:
					deseos.modificablesGains.trasero.TryRemoverModificador(buffEvento.id);
					deseos.valoresMaximosSumablePercentage.trasero.TryRemoverModificador(buffEvento.id);
					break;
				case Desires.Breast:
					deseos.modificablesGains.senos.TryRemoverModificador(buffEvento.id);
					deseos.valoresMaximosSumablePercentage.senos.TryRemoverModificador(buffEvento.id);
					break;
				case Desires.Mouth:
					deseos.modificablesGains.labios.TryRemoverModificador(buffEvento.id);
					deseos.valoresMaximosSumablePercentage.labios.TryRemoverModificador(buffEvento.id);
					break;
				default:
					throw new ArgumentOutOfRangeException(buffOnDeseoGainAndMaxValueArg.des.ToString());
				}
			}
		}
	}
}
