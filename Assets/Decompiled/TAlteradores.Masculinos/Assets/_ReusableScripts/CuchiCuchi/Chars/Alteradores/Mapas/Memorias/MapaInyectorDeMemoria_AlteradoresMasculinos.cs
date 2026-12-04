using System.Globalization;
using Assets._ReusableScripts.Memorias.JsonMemorias.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Memorias
{
	[CreateAssetMenu(fileName = "MapaInyectorDeMemoria_AlteradoresMasculinos", menuName = "Objetos/Memoria/Alteradores Masculinos")]
	public class MapaInyectorDeMemoria_AlteradoresMasculinos : MapaInyectorDeMemoriaString
	{
		[Range(0f, 100f)]
		public float fat;

		[Range(0f, 100f)]
		public float thin;

		[Range(0f, 100f)]
		public float muscle;

		[Range(0f, 100f)]
		public float old;

		[Range(0f, 100f)]
		public float package;

		protected override void onLoading()
		{
			data = new StringKeyStringValueDictionary();
			data.Add("fat".FirstLetterOrDefaultToUpperCaseOthersToLower(), fat.ToString(CultureInfo.InvariantCulture));
			data.Add("thin".FirstLetterOrDefaultToUpperCaseOthersToLower(), thin.ToString(CultureInfo.InvariantCulture));
			data.Add("muscle".FirstLetterOrDefaultToUpperCaseOthersToLower(), muscle.ToString(CultureInfo.InvariantCulture));
			data.Add("old".FirstLetterOrDefaultToUpperCaseOthersToLower(), old.ToString(CultureInfo.InvariantCulture));
			data.Add("package".FirstLetterOrDefaultToUpperCaseOthersToLower(), package.ToString(CultureInfo.InvariantCulture));
		}
	}
}
