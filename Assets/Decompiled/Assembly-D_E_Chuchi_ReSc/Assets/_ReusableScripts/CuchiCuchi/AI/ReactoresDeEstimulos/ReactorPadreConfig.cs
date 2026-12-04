using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	[Serializable]
	public class ReactorPadreConfig
	{
		public bool dejarDeReaccionarHijosSiAlgunHijoReacciona = true;

		public bool reaccionarPropioSiAlgunHijoReacciona = true;
	}
}
