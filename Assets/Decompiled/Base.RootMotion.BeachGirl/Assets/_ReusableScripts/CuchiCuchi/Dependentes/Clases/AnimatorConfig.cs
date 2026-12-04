using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases
{
	[Serializable]
	public class AnimatorConfig : ConfiguracionParaTarget<Animator>
	{
		public bool applyRootMotion = true;

		public AnimatorCullingMode cullingMode;

		protected override void OnAplicarOnFemale(Animator target, FemaleAnimController controller)
		{
			target.applyRootMotion = applyRootMotion;
			target.cullingMode = cullingMode;
		}
	}
}
