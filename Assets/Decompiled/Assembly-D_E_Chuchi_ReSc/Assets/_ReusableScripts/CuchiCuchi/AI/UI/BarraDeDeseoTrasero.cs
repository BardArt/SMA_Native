namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	public class BarraDeDeseoTrasero : BarraDeDeseo
	{
		protected override void GetDeseoValor(out float currentValue, out float currentMaxValue)
		{
			currentValue = m_deseos.valores.traseroModBySexThresholds;
			currentMaxValue = m_deseos.valores.traseroMaxASModBySexThresholds;
		}
	}
}
