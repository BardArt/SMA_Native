using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Diccionarios
{
	[Obsolete]
	[CreateAssetMenu(fileName = "DiccionarioDeReaccionDeTipo", menuName = "Objetos/Diccionarios/Diccionario De Reaccion De Tipo")]
	public class DiccionarioDeReaccionDeTipo : DiccionarioDeReaccionBase<DiccionarioDeReaccionDeTipo.LineaDeTexto>
	{
		[Serializable]
		[Obsolete]
		public class LineaDeTexto : LineaDeTextoBase
		{
			[Serializable]
			public class PartFilter
			{
				public bool use;

				public List<PartesHumanasParaAi> partes = new List<PartesHumanasParaAi>();
			}

			public EstimuloTipo flags1;

			public EstimuloTipo2 flags2;

			public PartFilter partFilter = new PartFilter();

			public LineaDeTexto(string text)
				: base(text)
			{
			}
		}

		public struct Tuple
		{
			public int flags1;

			public int flags2;

			public override bool Equals(object obj)
			{
				if (obj is Tuple)
				{
					return this == (Tuple)obj;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return flags1.GetHashCode() ^ flags2.GetHashCode();
			}

			public static bool operator ==(Tuple x, Tuple y)
			{
				if (x.flags1 == y.flags1)
				{
					return x.flags2 == y.flags2;
				}
				return false;
			}

			public static bool operator !=(Tuple x, Tuple y)
			{
				return !(x == y);
			}
		}

		public struct Tuple2
		{
			public int flags1;

			public int flags2;

			public int flags3;

			public override bool Equals(object obj)
			{
				if (obj is Tuple2)
				{
					return this == (Tuple2)obj;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return flags1.GetHashCode() ^ flags2.GetHashCode() ^ flags3.GetHashCode();
			}

			public static bool operator ==(Tuple2 x, Tuple2 y)
			{
				if (x.flags1 == y.flags1 && x.flags2 == y.flags2)
				{
					return x.flags3 == y.flags3;
				}
				return false;
			}

			public static bool operator !=(Tuple2 x, Tuple2 y)
			{
				return !(x == y);
			}
		}

		[NonSerialized]
		protected HashSet<Tuple> flagsQueContiene;

		[NonSerialized]
		protected HashSet<Tuple2> flagsQueContiene2;

		[CoolArrayItem]
		public List<LineaDeTexto> lineas;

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

		[Obsolete]
		public static bool Contiene(List<DiccionarioDeReaccionDeTipo> diccs, EstimuloTipo tipo1, EstimuloTipo2 tipo2, PartesHumanasParaAi parte)
		{
			for (int i = 0; i < diccs.Count; i++)
			{
				if (diccs[i].Contiene(tipo1, tipo2, parte))
				{
					return true;
				}
			}
			return false;
		}

		[Obsolete]
		public static string Obtener(List<DiccionarioDeReaccionDeTipo> diccs, EstimuloTipo tipo1, EstimuloTipo2 tipo2, PartesHumanasParaAi parte)
		{
			LineaDeTexto max = null;
			float maxScore = float.MinValue;
			for (int i = 0; i < diccs.Count; i++)
			{
				Obtener(diccs[i], tipo1, tipo2, ref max, ref maxScore, parte);
			}
			return max?.texto;
		}

		[Obsolete]
		public string Obtener(EstimuloTipo tipo1, EstimuloTipo2 tipo2, PartesHumanasParaAi parte)
		{
			LineaDeTexto max = null;
			float maxScore = float.MinValue;
			Obtener(this, tipo1, tipo2, ref max, ref maxScore, parte);
			return max?.texto;
		}

		private static void Obtener(DiccionarioDeReaccionDeTipo dic, EstimuloTipo tipo1, EstimuloTipo2 tipo2, ref LineaDeTexto max, ref float maxScore, PartesHumanasParaAi parte)
		{
			if (!dic.Contiene(tipo1, tipo2, parte))
			{
				return;
			}
			for (int i = 0; i < dic.lineas.Count; i++)
			{
				LineaDeTexto lineaDeTexto = dic.lineas[i];
				if (((int)lineaDeTexto.flags1).HasFlag((int)tipo1) && ((int)lineaDeTexto.flags2).HasFlag((int)tipo2) && (!lineaDeTexto.partFilter.use || lineaDeTexto.partFilter.partes.Count <= 0 || lineaDeTexto.partFilter.partes.Contains(parte)))
				{
					float num = lineaDeTexto.Score();
					if (num > maxScore)
					{
						maxScore = num;
						max = lineaDeTexto;
					}
				}
			}
		}

		[Obsolete]
		private static void InitFlags2(ref HashSet<Tuple2> flagsQueContiene, List<LineaDeTexto> lineas)
		{
			if (flagsQueContiene != null)
			{
				return;
			}
			flagsQueContiene = new HashSet<Tuple2>();
			Array enumValores = typeof(EstimuloTipo).GetEnumValores();
			Array enumValores2 = typeof(EstimuloTipo2).GetEnumValores();
			foreach (LineaDeTexto linea in lineas)
			{
				if (!linea.partFilter.use || linea.partFilter.partes.Count == 0)
				{
					continue;
				}
				foreach (EstimuloTipo item2 in enumValores)
				{
					if (!((int)linea.flags1).HasFlag((int)item2))
					{
						continue;
					}
					foreach (EstimuloTipo2 item3 in enumValores2)
					{
						if (!((int)linea.flags2).HasFlag((int)item3))
						{
							continue;
						}
						foreach (PartesHumanasParaAi parte in linea.partFilter.partes)
						{
							Tuple2 item = new Tuple2
							{
								flags1 = (int)item2,
								flags2 = (int)item3,
								flags3 = (int)parte
							};
							flagsQueContiene.Add(item);
						}
					}
				}
			}
		}

		[Obsolete]
		private static void InitFlags1(ref HashSet<Tuple> flagsQueContiene, List<LineaDeTexto> lineas)
		{
			if (flagsQueContiene != null)
			{
				return;
			}
			flagsQueContiene = new HashSet<Tuple>();
			Array enumValores = typeof(EstimuloTipo).GetEnumValores();
			Array enumValores2 = typeof(EstimuloTipo2).GetEnumValores();
			foreach (LineaDeTexto linea in lineas)
			{
				if (linea.partFilter.use)
				{
					continue;
				}
				foreach (EstimuloTipo item2 in enumValores)
				{
					if (!((int)linea.flags1).HasFlag((int)item2))
					{
						continue;
					}
					foreach (EstimuloTipo2 item3 in enumValores2)
					{
						if (((int)linea.flags2).HasFlag((int)item3))
						{
							Tuple item = new Tuple
							{
								flags1 = (int)item2,
								flags2 = (int)item3
							};
							flagsQueContiene.Add(item);
						}
					}
				}
			}
		}

		[Obsolete]
		public bool Contiene(EstimuloTipo tipo1, EstimuloTipo2 tipo2, PartesHumanasParaAi parte)
		{
			InitFlags1(ref flagsQueContiene, lineas);
			Tuple item = new Tuple
			{
				flags1 = (int)tipo1,
				flags2 = (int)tipo2
			};
			if (flagsQueContiene.Contains(item))
			{
				return true;
			}
			InitFlags2(ref flagsQueContiene2, lineas);
			Tuple2 item2 = new Tuple2
			{
				flags1 = (int)tipo1,
				flags2 = (int)tipo2,
				flags3 = (int)parte
			};
			if (flagsQueContiene2.Contains(item2))
			{
				return true;
			}
			return false;
		}
	}
}
