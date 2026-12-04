using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	[CreateAssetMenu(fileName = "ListaDeNombresDePropsQueEstimula", menuName = "Objetos/Dialogos/Partes/Lista De Nombres De Props Que Estimula")]
	public class ListaDeNombresDePropsQueEstimula : BaseListaDeNombresDeParte<DialogoInfoParteDelCuerpo, TipoDeProp>
	{
		public TipoDeEstimuloFlags contexto = (TipoDeEstimuloFlags)(-1);
	}
}
