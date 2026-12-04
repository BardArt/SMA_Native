using Assets._ReusableScripts.Memorias.JsonMemorias.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.Memorias.JsonMemorias.Mapas
{
	[CreateAssetMenu(fileName = "MapaInyectorDeMemoriaGenerico", menuName = "Objetos/Memoria/Mapa Inyector De Memoria Generico")]
	public sealed class MapaInyectorDeMemoriaGenerico : MapaInyectorDeMemoriaString
	{
		protected override void onLoading()
		{
		}
	}
}
