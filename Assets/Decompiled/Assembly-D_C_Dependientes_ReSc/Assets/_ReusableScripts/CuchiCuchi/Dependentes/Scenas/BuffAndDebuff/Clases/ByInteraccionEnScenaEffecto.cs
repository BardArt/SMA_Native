using System;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public abstract class ByInteraccionEnScenaEffecto<T, TArg> : Efecto<T, TArg> where T : ByInteraccionEnScenaEffecto<T, TArg> where TArg : class, IByInteraccionEnScenaArg
	{
		protected void UpdateQualityAndVisibility(BuffEvento buff, float min, float med, float max, float value, float outPower, bool notInverted)
		{
			UpdateQuality(buff, min, med, max, value, outPower, notInverted, out var weight);
			if (buff is DisplayableBuff)
			{
				DisplayableBuff displayableBuff = (DisplayableBuff)buff;
				if (MathfExtension.AlmostEqual(med, 1f, 0.001f))
				{
					displayableBuff.hideFromUI = value > 0.99f && value < 1.01f;
				}
				else if (MathfExtension.AlmostEqual(med, 0f, 0.001f))
				{
					displayableBuff.hideFromUI = value > -0.01f && value < 0.01f;
				}
				else
				{
					displayableBuff.hideFromUI = (double)Mathf.Abs(weight - 0.5f) < 0.000567;
				}
			}
		}

		protected void UpdateQuality(BuffEvento buff, float min, float med, float max, float value, float outPower, bool notInverted, out float weight)
		{
			weight = MathfExtension.InverseLerpConMedio(min, med, max, value);
			buff.quality = (ItemQuality)Mathf.RoundToInt(MathfExtension.LerpConMedio(notInverted ? 1 : 13, 7f, (!notInverted) ? 1 : 13, weight.InInOutOutPow(outPower, outPower, 0.5f)));
		}

		private void CheckVisibility(TArg arg, object buff)
		{
			if (arg.buffIsOutOfContext)
			{
				if (buff is BuffEvento buffEvento)
				{
					buffEvento.forceVolatil = true;
				}
				if (buff is DisplayableBuff)
				{
					((DisplayableBuff)buff).hideFromUI = true;
				}
			}
		}

		public sealed override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(argument is TArg val))
			{
				Debug.LogException(new ArgumentNullException());
			}
			else if (!val.byInteraccionEnScenaBuffIsValid)
			{
				Debug.LogError("Effecto Argumento " + argument.id + " tiene buff por interaccion de scena invalido, en Effecto " + id);
				if (buff is BuffEvento buffEvento)
				{
					buffEvento.forceVolatil = true;
					Debug.LogError("buff " + buffEvento.id + " se declaro volatil para intentar remover argumento averiado");
				}
			}
			else
			{
				OnApply(affected, val, buff, caster);
				CheckVisibility(val, buff);
			}
		}

		public sealed override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(argument is TArg val))
			{
				Debug.LogException(new ArgumentNullException());
				return;
			}
			if (!val.byInteraccionEnScenaBuffIsValid)
			{
				Debug.LogError("Effecto Argumento " + argument.id + " tiene buff por interaccion de scena invalido, en Effecto " + id);
				return;
			}
			OnStay(affected, val, buff, caster);
			CheckVisibility(val, buff);
		}

		public sealed override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			if (!(argument is TArg val))
			{
				Debug.LogException(new ArgumentNullException());
			}
			else if (!val.byInteraccionEnScenaBuffIsValid)
			{
				Debug.LogError("Effecto Argumento " + argument.id + " tiene buff por interaccion de scena invalido, en Effecto " + id);
			}
			else
			{
				OnRemove(affected, val, buff, caster);
			}
		}

		protected abstract void OnApply(object affected, TArg argument, object buff, object caster);

		protected abstract void OnStay(object affected, TArg argument, object buff, object caster);

		protected abstract void OnRemove(object affected, TArg argument, object buff, object caster);
	}
}
