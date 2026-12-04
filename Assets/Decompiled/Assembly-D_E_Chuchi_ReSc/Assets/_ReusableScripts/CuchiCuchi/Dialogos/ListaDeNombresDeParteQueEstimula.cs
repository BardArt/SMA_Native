using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	[CreateAssetMenu(fileName = "ListaDeNombresDeParteQueEstimula", menuName = "Objetos/Dialogos/Partes/Lista De Nombres De Parte Que Estimula")]
	public class ListaDeNombresDeParteQueEstimula : BaseListaDeNombresDeParte<DialogoInfoParteDelCuerpo, ParteQuePuedeEstimular>
	{
		public TipoDeEstimuloFlags contexto = (TipoDeEstimuloFlags)(-1);
	}
}
