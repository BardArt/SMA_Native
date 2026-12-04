namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class ICalculoDeEstimuloEXT
	{
		public static bool EsOrgasmo(this ICalculoDeEstimulo calculo)
		{
			if (calculo == null)
			{
				return false;
			}
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			if (calculo.emocion.reaccion != ReaccionHumana.placer)
			{
				return false;
			}
			if (calculo.emocion.currentFrameIsValueAtMax || calculo.causoMaxValue)
			{
				return true;
			}
			return false;
		}
	}
}
