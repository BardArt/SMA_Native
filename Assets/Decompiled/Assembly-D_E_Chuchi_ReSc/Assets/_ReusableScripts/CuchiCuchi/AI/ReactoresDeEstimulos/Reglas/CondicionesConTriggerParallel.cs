using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas
{
	[Serializable]
	public class CondicionesConTriggerParallel : CondicionesConTrigger
	{
		protected override bool Check(ICalculoDeEstimulo calculo)
		{
			bool result = true;
			for (int i = 0; i < condiciones.Count; i++)
			{
				CondicionConTrigger condicionConTrigger = condiciones[i];
				if (condicionConTrigger.trigger?.Check(calculo) == true)
				{
					result = condicionConTrigger.condicion?.Check(calculo) ?? true;
					break;
				}
			}
			return result;
		}
	}
}
