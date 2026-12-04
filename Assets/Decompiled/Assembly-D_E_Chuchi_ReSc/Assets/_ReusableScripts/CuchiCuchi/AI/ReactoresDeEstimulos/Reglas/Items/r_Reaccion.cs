using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_Reaccion : ReglaItem
	{
		public ReaccionHumana paraReacciones = ReaccionHumana.All;

		public override bool Check(ICalculoDeEstimulo calculo)
		{
			ReaccionHumana? reaccionHumana = calculo.emocion?.reaccion;
			if (!reaccionHumana.HasValue)
			{
				return false;
			}
			int value = (int)reaccionHumana.Value;
			return ((int)paraReacciones).HasFlag(value);
		}
	}
}
