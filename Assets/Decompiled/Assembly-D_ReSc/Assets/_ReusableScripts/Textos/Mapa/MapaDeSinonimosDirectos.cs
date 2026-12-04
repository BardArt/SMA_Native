using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Textos.Mapa
{
	[CreateAssetMenu(fileName = "MapaDeSinonimosDirectos", menuName = "Objetos/Textos/Mapa De Sinonimos Directos")]
	public class MapaDeSinonimosDirectos : ScriptableObject
	{
		[CoolArrayItem]
		public List<SinonimosDirecto> sinonimos = new List<SinonimosDirecto>();
	}
}
