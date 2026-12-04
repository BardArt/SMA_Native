namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	public class BarraDeDeseoEntrepierna : BarraDeDeseo
	{
		protected override void GetDeseoValor(out float currentValue, out float currentMaxValue)
		{
			currentValue = m_deseos.valores.entrepiernaModBySexThresholds;
			currentMaxValue = m_deseos.valores.entrepiernaMaxASModBySexThresholds;
		}
	}
}
