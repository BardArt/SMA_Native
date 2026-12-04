using Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scriptables
{
	[CreateAssetMenu(fileName = "AnimatorConfig", menuName = "CuChiCuChi/Configuraciones/ConfiguracionDeAnimator")]
	public class ReusableAnimatorConfig : ScriptableObject
	{
		public AnimatorConfig animatorConfig = new AnimatorConfig();
	}
}
