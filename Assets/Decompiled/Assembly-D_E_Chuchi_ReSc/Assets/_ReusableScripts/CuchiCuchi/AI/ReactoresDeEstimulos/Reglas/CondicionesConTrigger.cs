using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas
{
	public abstract class CondicionesConTrigger : ICheckeadorDeCalculo, IEditorCheckeadorDeCalculo
	{
		public List<CondicionConTrigger> condiciones = new List<CondicionConTrigger>();

		public int lastResult;

		protected abstract bool Check(ICalculoDeEstimulo calculo);

		void IEditorCheckeadorDeCalculo.BeforeChecking()
		{
			lastResult = 0;
			for (int i = 0; i < condiciones.Count; i++)
			{
				((IEditorCheckeadorDeCalculo)condiciones[i])?.BeforeChecking();
			}
		}

		bool ICheckeadorDeCalculo.Check(ICalculoDeEstimulo calculo)
		{
			bool flag = Check(calculo);
			lastResult = (flag ? 1 : (-1));
			return flag;
		}
	}
}
