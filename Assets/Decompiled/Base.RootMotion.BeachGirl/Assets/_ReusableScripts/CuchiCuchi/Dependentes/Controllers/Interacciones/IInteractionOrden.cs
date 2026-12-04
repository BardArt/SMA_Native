namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public interface IInteractionOrden : IOrdenDeController
	{
		bool flagToStop { get; set; }

		float timerWeigth { get; }

		bool fijaPorAnimacion { get; set; }

		bool puedeTrasladarse { get; set; }

		bool puedeApoyarse { get; set; }

		bool puedeApoyarseExt { get; set; }
	}
}
