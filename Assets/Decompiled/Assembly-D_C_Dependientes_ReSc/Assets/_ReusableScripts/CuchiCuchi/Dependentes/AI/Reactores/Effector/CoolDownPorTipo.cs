using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using TValleCustomClases;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.Effector
{
	public class CoolDownPorTipo : CoolDownPorID<EffectorsController.Tipo>
	{
		public CoolDownPorTipo(Func<float> defaultCooldwonGetter)
			: base(defaultCooldwonGetter)
		{
		}

		protected override int ConvertirTipoAId(EffectorsController.Tipo tipo)
		{
			return (int)tipo;
		}
	}
}
