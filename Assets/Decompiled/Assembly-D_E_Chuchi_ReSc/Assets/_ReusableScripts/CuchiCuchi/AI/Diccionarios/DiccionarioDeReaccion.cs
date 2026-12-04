using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Diccionarios
{
	[CreateAssetMenu(fileName = "DiccionarioDeReaccion", menuName = "Objetos/Diccionarios/Diccionario De Reaccion")]
	public class DiccionarioDeReaccion : DiccionarioDeReaccionBase<DiccionarioDeReaccion.LineaDeTexto>
	{
		[Serializable]
		public class LineaDeTexto : LineaDeTextoBase
		{
			[Range(0f, 100f)]
			public float nivel = 50f;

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

		public static string Obtener(float nivel, List<DiccionarioDeReaccion> others)
		{
			LineaDeTexto max = null;
			float maxScore = float.MinValue;
			for (int i = 0; i < others.Count; i++)
			{
				Obtener(others[i], nivel, ref max, ref maxScore);
			}
			return max?.texto;
		}

		public string Obtener(float nivel)
		{
			LineaDeTexto max = null;
			float maxScore = float.MinValue;
			Obtener(this, nivel, ref max, ref maxScore);
			return max?.texto;
		}

		private static void Obtener(DiccionarioDeReaccion dicc, float nivel, ref LineaDeTexto max, ref float maxScore)
		{
			nivel = Mathf.Clamp(nivel, 0f, 100f);
			for (int i = 0; i < dicc.lineas.Count; i++)
			{
				LineaDeTexto lineaDeTexto = dicc.lineas[i];
				float num = 0f;
				float num2 = Mathf.Abs(lineaDeTexto.nivel - nivel);
				float num3 = 1f - num2 / nivel;
				float num4 = ((!(lineaDeTexto.chance >= 100f)) ? lineaDeTexto.Score() : 1f);
				if (nivel >= lineaDeTexto.nivel)
				{
					num3 *= 2f;
				}
				if (nivel < lineaDeTexto.nivel)
				{
					num3 /= 2f;
				}
				num = num3 + num4 * 2f;
				if (num > maxScore)
				{
					maxScore = num;
					max = lineaDeTexto;
				}
			}
		}
	}
}
