using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	public class ReactorDeBarkingBasicoV2DeEmocionRecibidaTACTIL : ReactorDeBarkingBasicoV2DeEmocionRecibida
	{
		public TipoDeEstimuloTactil paraTipoDeEstimuloTactil;

		protected override bool EsCalculoEsValido(ICalculoDeInteracionEstimulante calculo)
		{
			if (calculo.estimuloBasico.tipoDeEstimulo != TipoDeEstimulo.tactil)
			{
				return false;
			}
			if (!(calculo.estimuloBasico is EstimuloTactil estimuloTactil))
			{
				return false;
			}
			if (estimuloTactil.tipoDeEstimuloTactil != paraTipoDeEstimuloTactil)
			{
				return false;
			}
			return base.EsCalculoEsValido(calculo);
		}
	}
}
