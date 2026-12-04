using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using RootMotion.Dynamics;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases
{
	[Serializable]
	public class PuppetMuscleConfig : ConfiguracionParaTarget<Muscle>
	{
		public MusclePropsConfig props = new MusclePropsConfig();

		protected override void OnAplicarOnFemale(Muscle target, FemaleAnimController controller)
		{
			props.AplicarOnFemale(target.props, controller);
		}

		public void CopiarDesde(PuppetMuscleConfig other)
		{
			props.CopiarDesde(other.props);
		}
	}
}
