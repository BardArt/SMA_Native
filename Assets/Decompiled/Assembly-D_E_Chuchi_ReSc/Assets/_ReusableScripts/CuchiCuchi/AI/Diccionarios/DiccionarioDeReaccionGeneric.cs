using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Diccionarios
{
	[CreateAssetMenu(fileName = "DiccionarioDeReaccionGeneric", menuName = "Objetos/Diccionarios/Diccionario De Reaccion Generic")]
	public class DiccionarioDeReaccionGeneric : DiccionarioDeReaccionBase<DiccionarioDeReaccionGeneric.LineaDeTexto>
	{
		[Serializable]
		public class LineaDeTexto : LineaDeTextoBase
		{
			public LineaDeTexto(string text)
				: base(text)
			{
			}
		}

		[CoolArrayItem]
		public List<LineaDeTexto> lineas = new List<LineaDeTexto>();

		public override List<LineaDeTexto> lineasDeTexto
		{
			get
			{
				return lineas;
			}
			protected set
			{
				lineas = value;
			}
		}

		protected override LineaDeTexto ObtenerNuevaInstancia(string text)
		{
			return new LineaDeTexto(text);
		}

		public static string Obtener(List<DiccionarioDeReaccionGeneric> others)
		{
			LineaDeTexto max = null;
			float maxScore = float.MinValue;
			for (int i = 0; i < others.Count; i++)
			{
				Obtener(others[i], ref max, ref maxScore);
			}
			return max?.texto;
		}

		public string Obtener(float nivel)
		{
			LineaDeTexto max = null;
			float maxScore = float.MinValue;
			Obtener(this, ref max, ref maxScore);
			return max?.texto;
		}

		private static void Obtener(DiccionarioDeReaccionGeneric dic, ref LineaDeTexto max, ref float maxScore)
		{
			for (int i = 0; i < dic.lineas.Count; i++)
			{
				LineaDeTexto lineaDeTexto = dic.lineas[i];
				float num = lineaDeTexto.Score();
				if (num > maxScore)
				{
					maxScore = num;
					max = lineaDeTexto;
				}
			}
		}
	}
}
