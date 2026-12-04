using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas
{
	[Serializable]
	public class CondicionConTrigger : ICheckeadorDeCalculo, IEditorCheckeadorDeCalculo
	{
		public Regla trigger = new Regla();

		public Condicion condicion = new Condicion();

		[HideInInspector]
		public int lastResult;

		bool ICheckeadorDeCalculo.Check(ICalculoDeEstimulo calculo)
		{
			if (trigger.Check(calculo))
			{
				bool flag = condicion.Check(calculo);
				lastResult = (flag ? 1 : (-1));
				return flag;
			}
			throw new NotImplementedException("es el owner de esta condicion la q debe decidir cual es el resultado si el trigger falla");
		}

		void IEditorCheckeadorDeCalculo.BeforeChecking()
		{
			lastResult = 0;
			((IEditorCheckeadorDeCalculo)trigger)?.BeforeChecking();
			((IEditorCheckeadorDeCalculo)condicion)?.BeforeChecking();
		}
	}
}
