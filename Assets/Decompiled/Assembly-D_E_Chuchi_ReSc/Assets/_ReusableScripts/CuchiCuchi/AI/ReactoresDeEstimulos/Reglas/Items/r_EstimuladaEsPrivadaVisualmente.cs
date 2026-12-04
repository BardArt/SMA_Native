using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_EstimuladaEsPrivadaVisualmente : ReglaItem
	{
		public override bool Check(ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante))
			{
				return true;
			}
			return calculoDeInteracionEstimulante.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor).EsPrivadaSocialmenteVisual();
		}
	}
}
