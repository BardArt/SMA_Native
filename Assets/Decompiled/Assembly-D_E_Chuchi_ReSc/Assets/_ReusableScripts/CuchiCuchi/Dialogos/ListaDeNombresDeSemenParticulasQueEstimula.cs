using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	[CreateAssetMenu(fileName = "ListaDeNombresDeSemenParticulasQueEstimula", menuName = "Objetos/Dialogos/Partes/Lista De Nombres De Semen Particulas Que Estimula")]
	public class ListaDeNombresDeSemenParticulasQueEstimula : BaseListaDeNombresDeParte<DialogoInfoParteDelCuerpo, SemenParticulaQuePuedeEstimular>
	{
		public TipoDeEstimuloFlags contexto = (TipoDeEstimuloFlags)(-1);
	}
}
