using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases
{
	[Serializable]
	public class PuppetMuscleConfigPar
	{
		public PuppetMuscleConfig l = new PuppetMuscleConfig();

		public PuppetMuscleConfig r = new PuppetMuscleConfig();

		public void CopiarDesde(PuppetMuscleConfigPar other)
		{
			l.CopiarDesde(other.l);
			r.CopiarDesde(other.r);
		}
	}
}
