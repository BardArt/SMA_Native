using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.ParaReactoresAEstimulos
{
	[CreateAssetMenu(fileName = "ParaReactoresTags", menuName = "Objetos/Para Reactores Tags")]
	public sealed class ParaReactoresTags : MapaSingletonDeValoresUnicos<ParaReactoresTags>
	{
		public List<string> tags = new List<string>();

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.AddRange(tags);
			fields.AddRange(tags);
		}

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}
	}
}
