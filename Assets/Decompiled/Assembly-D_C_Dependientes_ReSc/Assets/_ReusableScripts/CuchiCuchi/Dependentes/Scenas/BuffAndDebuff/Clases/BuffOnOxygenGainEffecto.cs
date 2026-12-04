using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnOxygenGainEffecto : Efecto<BuffOnOxygenGainEffecto, BuffOnOxygenGainArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (buff is BuffEvento buffEvento && argument is BuffOnOxygenGainArg buffOnOxygenGainArg)
			{
				ICharacterRespirador characterRespirador = (affected as MonoBehaviour)?.GetComponentEnRoot<ICharacterRespirador>();
				if (characterRespirador != null)
				{
					ModificadorDeFloat modificadorDeFloat = ((!buffOnOxygenGainArg.justForCansamiento) ? characterRespirador.demandaDeOxigenoModificable.ObtenerModificadorNotNull(buffEvento.id) : characterRespirador.demandaDeOxigenoAntesDeCansanrseModificable.ObtenerModificadorNotNull(buffEvento.id));
					modificadorDeFloat.valor.valor = buffOnOxygenGainArg.gainMod;
					float num = 10f;
					buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(1f, 13f, MathfExtension.InverseLerpConMedio(1f / num, 1f, num, buffOnOxygenGainArg.gainMod * (float)stacks).InInOutOutPow(2f, 2f, 0.5f)));
				}
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (buff is BuffEvento buffEvento)
			{
				ICharacterRespirador characterRespirador = (affected as MonoBehaviour)?.GetComponentEnRoot<ICharacterRespirador>();
				if (characterRespirador != null && !characterRespirador.demandaDeOxigenoModificable.TryRemoverModificador(buffEvento.id))
				{
					Debug.LogError("no se puedo remover buff " + buffEvento.id + " no existia en modificables ", caster as MonoBehaviour);
				}
			}
		}
	}
}
