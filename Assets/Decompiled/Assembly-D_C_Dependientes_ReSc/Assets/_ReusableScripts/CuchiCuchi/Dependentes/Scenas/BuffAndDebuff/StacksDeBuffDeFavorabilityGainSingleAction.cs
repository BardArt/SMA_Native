using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff
{
	[ProveedorDeStacksTipoIds("ids")]
	public class StacksDeBuffDeFavorabilityGainSingleAction
	{
		public static readonly string nonStackableBuff = "nonStackableBuff";

		public static readonly string unlimitStacksBuff = "unlimitStacksBuff";

		public static readonly string[] ids = new string[2] { nonStackableBuff, unlimitStacksBuff };
	}
}
