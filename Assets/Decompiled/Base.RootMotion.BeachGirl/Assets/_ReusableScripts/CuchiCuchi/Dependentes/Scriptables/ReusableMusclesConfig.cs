using Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scriptables
{
	[CreateAssetMenu(fileName = "MuscleConfig", menuName = "CuChiCuChi/Configuraciones/ConfiguracionDeMusculos")]
	public class ReusableMusclesConfig : ScriptableObject
	{
		public PuppetMusclesConfig musclesConfig = new PuppetMusclesConfig();

		public void CopiarDesde(ReusableMusclesConfig other)
		{
			musclesConfig.CopiarDesde(other.musclesConfig);
		}
	}
}
