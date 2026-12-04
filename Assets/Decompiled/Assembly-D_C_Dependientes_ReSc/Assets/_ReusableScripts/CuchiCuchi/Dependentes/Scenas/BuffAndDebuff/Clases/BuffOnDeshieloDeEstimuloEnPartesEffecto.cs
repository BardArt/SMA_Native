using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnDeshieloDeEstimuloEnPartesEffecto : Efecto<BuffOnDeshieloDeEstimuloEnPartesEffecto, BuffOnDeshieloDeEstimuloEnPartesArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			BuffOnDeshieloDeEstimuloEnPartesArg buffOnDeshieloDeEstimuloEnPartesArg = (BuffOnDeshieloDeEstimuloEnPartesArg)argument;
			DesHielo desHielo = (affected as MonoBehaviour)?.GetComponentEnRoot<DesHielo>();
			if (desHielo == null)
			{
				return;
			}
			for (int i = 0; i < buffOnDeshieloDeEstimuloEnPartesArg.data.Length; i++)
			{
				BuffOnDeshieloDeEstimuloEnPartesArg.Data data = buffOnDeshieloDeEstimuloEnPartesArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					desHielo.SetTo(buffOnDeshieloDeEstimuloEnPartesArg.value, data.tipo, data.estimuladas[j], data.direccion, data.estiulante);
				}
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			BuffOnDeshieloDeEstimuloEnPartesArg buffOnDeshieloDeEstimuloEnPartesArg = (BuffOnDeshieloDeEstimuloEnPartesArg)argument;
			DesHielo desHielo = (affected as MonoBehaviour)?.GetComponentEnRoot<DesHielo>();
			if (desHielo == null)
			{
				return;
			}
			for (int i = 0; i < buffOnDeshieloDeEstimuloEnPartesArg.data.Length; i++)
			{
				BuffOnDeshieloDeEstimuloEnPartesArg.Data data = buffOnDeshieloDeEstimuloEnPartesArg.data[i];
				for (int j = 0; j < data.estimuladas.Length; j++)
				{
					desHielo.SetTo(0f - buffOnDeshieloDeEstimuloEnPartesArg.value, data.tipo, data.estimuladas[j], data.direccion, data.estiulante);
				}
			}
		}
	}
}
