using Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scriptables
{
	[CreateAssetMenu(fileName = "PuppetConfig", menuName = "CuChiCuChi/Configuraciones/ConfiguracionDePuppet")]
	public class ReusablePuppetConfig : ScriptableObject
	{
		public PuppetConfig puppetConfig = new PuppetConfig();
	}
}
