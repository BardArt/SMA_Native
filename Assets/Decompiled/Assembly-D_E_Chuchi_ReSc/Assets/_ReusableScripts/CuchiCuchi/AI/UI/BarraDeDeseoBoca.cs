namespace Assets._ReusableScripts.CuchiCuchi.AI.UI
{
	public class BarraDeDeseoBoca : BarraDeDeseo
	{
		protected override void GetDeseoValor(out float currentValue, out float currentMaxValue)
		{
			currentValue = m_deseos.valores.labiosModBySexThresholds;
			currentMaxValue = m_deseos.valores.labiosMaxASModBySexThresholds;
		}
	}
}
