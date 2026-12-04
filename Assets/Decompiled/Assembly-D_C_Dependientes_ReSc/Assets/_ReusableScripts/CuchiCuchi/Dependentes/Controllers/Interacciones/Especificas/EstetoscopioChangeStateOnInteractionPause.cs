using System;
using Assets._ReusableScripts.CuchiCuchi.Ropa;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	public class EstetoscopioChangeStateOnInteractionPause : CustomUpdatedMonobehaviourBase
	{
		public EstetoscopioPiel piel;

		public void OnPause()
		{
			switch (piel.estado)
			{
			case EstetoscopioPiel.Estado.toNeck:
				piel.estado = EstetoscopioPiel.Estado.toEars;
				break;
			case EstetoscopioPiel.Estado.toEars:
				piel.estado = EstetoscopioPiel.Estado.toNeck;
				break;
			default:
				throw new ArgumentOutOfRangeException(piel.estado.ToString());
			}
		}
	}
}
