using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.TValle.BeachGirl.Estimulos.Runtime
{
	public interface IInteracionEstimulanteBasica
	{
		Guid estimuloID { get; }

		Guid estimuloOriginalID { get; }

		Guid estimuloInvertidoID { get; }

		bool esCopiaInvertida { get; }

		bool tieneCopiaInvertida { get; }

		DireccionDeEstimulo tipo { get; set; }

		Side side { get; set; }

		TipoDeEstimulo tipoDeEstimulo { get; set; }

		ParteDelCuerpoHumano PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto contexto);
	}
}
