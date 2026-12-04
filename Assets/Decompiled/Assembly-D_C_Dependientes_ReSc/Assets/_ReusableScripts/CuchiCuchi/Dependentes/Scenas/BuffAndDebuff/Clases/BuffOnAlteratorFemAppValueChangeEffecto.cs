using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnAlteratorFemAppValueChangeEffecto : Efecto<BuffOnAlteratorFemAppValueChangeEffecto, BuffOnAlteratorValueChangeArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento) || !(argument is BuffOnAlteratorValueChangeArg buffOnAlteratorValueChangeArg))
			{
				return;
			}
			buffEvento.quality = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(7f, 13f, Mathf.InverseLerp(0f, 100f, Mathf.Abs(buffOnAlteratorValueChangeArg.value)).OutPow(3f)));
			float num = buffOnAlteratorValueChangeArg.value - buffOnAlteratorValueChangeArg.addedValue;
			if (Mathf.Abs(num) < 0.001f)
			{
				return;
			}
			AlteradoresDeAparienciaFemenina alteradoresDeAparienciaFemenina = (affected as MonoBehaviour)?.GetComponentEnRoot<AlteradoresDeAparienciaFemenina>();
			if (alteradoresDeAparienciaFemenina == null)
			{
				return;
			}
			Alterador alterador = alteradoresDeAparienciaFemenina.Obtener(buffOnAlteratorValueChangeArg.alteradorID);
			if (alterador == null)
			{
				return;
			}
			float[] array = new float[alterador.cantidadDeModificadores];
			for (int i = 0; i < array.Length; i++)
			{
				if (buffOnAlteratorValueChangeArg.index < 0 || buffOnAlteratorValueChangeArg.index == i)
				{
					array[i] = num;
				}
				else
				{
					array[i] = 0f;
				}
			}
			alterador.AddionarValorUnclamped(array);
			buffOnAlteratorValueChangeArg.addedValue = buffOnAlteratorValueChangeArg.value;
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			Apply(affected, argument, stacks, buff, caster);
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(buff is BuffEvento) || !(argument is BuffOnAlteratorValueChangeArg { addedValue: not 0f } buffOnAlteratorValueChangeArg))
			{
				return;
			}
			AlteradoresDeAparienciaFemenina alteradoresDeAparienciaFemenina = (affected as MonoBehaviour)?.GetComponentEnRoot<AlteradoresDeAparienciaFemenina>();
			if (alteradoresDeAparienciaFemenina == null)
			{
				return;
			}
			Alterador alterador = alteradoresDeAparienciaFemenina.Obtener(buffOnAlteratorValueChangeArg.alteradorID);
			if (alterador == null)
			{
				return;
			}
			float[] array = new float[alterador.cantidadDeModificadores];
			for (int i = 0; i < array.Length; i++)
			{
				if (buffOnAlteratorValueChangeArg.index < 0 || buffOnAlteratorValueChangeArg.index == i)
				{
					array[i] = 0f - buffOnAlteratorValueChangeArg.addedValue;
				}
				else
				{
					array[i] = 0f;
				}
			}
			alterador.AddionarValorUnclamped(array);
			buffOnAlteratorValueChangeArg.addedValue = 0f;
		}
	}
}
