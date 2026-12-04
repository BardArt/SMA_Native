using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas
{
	[Serializable]
	public class Condicion : ICheckeadorDeCalculo, IEditorCheckeadorDeCalculo
	{
		public bool invertida;

		public Regla.Tipo tipo;

		public List<Regla> reglas = new List<Regla>();

		public int lastResult;

		public bool Check(ICalculoDeEstimulo calculo)
		{
			bool flag = Regla.Check(invertida, tipo, reglas, calculo);
			lastResult = (flag ? 1 : (-1));
			return flag;
		}

		void IEditorCheckeadorDeCalculo.BeforeChecking()
		{
			lastResult = 0;
			for (int i = 0; i < reglas.Count; i++)
			{
				((IEditorCheckeadorDeCalculo)reglas[i])?.BeforeChecking();
			}
		}
	}
}
