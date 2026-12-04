using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[CreateAssetMenu(fileName = "MapaDeMaleBlendShapes", menuName = "Objetos/Mapas/Mapa De Male Blend Shapes")]
	public class MapaDeMaleBlendShapes : MapaSingletonDeValoresUnicos<MapaDeMaleBlendShapes>, IMapaDeMaleBlendShapes<string>
	{
		public string fat = "Fat";

		public string thin = "Thin";

		public string muscle = "Muscle";

		public string old = "Old";

		public string package = "Package";

		public string altura = "Scala_Puppet_";

		string IMapaDeMaleBlendShapes<string>.fat => fat;

		string IMapaDeMaleBlendShapes<string>.thin => thin;

		string IMapaDeMaleBlendShapes<string>.muscle => muscle;

		string IMapaDeMaleBlendShapes<string>.old => old;

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.Add(fat);
			fields.Add("fat");
			valores.Add(thin);
			fields.Add("thin");
			valores.Add(muscle);
			fields.Add("muscle");
			valores.Add(old);
			fields.Add("old");
			valores.Add(package);
			fields.Add("package");
			valores.Add(altura);
			fields.Add("altura");
		}

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}
	}
}
