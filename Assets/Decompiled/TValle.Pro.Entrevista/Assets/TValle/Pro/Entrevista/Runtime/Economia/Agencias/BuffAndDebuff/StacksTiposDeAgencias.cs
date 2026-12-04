using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[ProveedorDeStacksTipoIds("ids")]
	public class StacksTiposDeAgencias
	{
		public static readonly string incomeChangeMany = "AgencyIncomeChangeMany";

		public static readonly string incomeChangeFew = "AgencyIncomeChangeFew";

		public static readonly string[] ids = new string[2] { incomeChangeMany, incomeChangeFew };
	}
}
