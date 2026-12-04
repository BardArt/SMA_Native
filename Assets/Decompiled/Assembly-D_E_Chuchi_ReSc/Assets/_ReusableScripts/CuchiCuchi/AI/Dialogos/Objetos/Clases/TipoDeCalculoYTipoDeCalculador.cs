using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class TipoDeCalculoYTipoDeCalculador
	{
		public TipoDeCalculadorDeEstimulo calculador = (TipoDeCalculadorDeEstimulo)typeof(TipoDeCalculadorDeEstimulo).AllEnumFlagsValue();

		public TipoDeCalculoDeEstimulo calculo = (TipoDeCalculoDeEstimulo)typeof(TipoDeCalculoDeEstimulo).AllEnumFlagsValue();
	}
}
