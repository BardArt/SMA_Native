using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Diccionarios
{
	public abstract class DiccionarioDeReaccionBase : ScriptableObject
	{
		public abstract class LineaDeTextoBase
		{
			public string texto;

			[Range(0f, 100f)]
			public float chance = 50f;

			public float chanceMod => chance / 100f;

			public LineaDeTextoBase(string text)
			{
				texto = text;
			}

			public bool Proc()
			{
				if (chance >= 100f)
				{
					return true;
				}
				return chance > UnityEngine.Random.value * 100f;
			}

			public float Score()
			{
				if (chance >= 100f)
				{
					return 1f;
				}
				float num = UnityEngine.Random.Range(chanceMod, 1f);
				if (Proc())
				{
					return num;
				}
				return num * chanceMod;
			}
		}

		public ReaccionHumana reaccion;

		[TextArea]
		public string auto;

		public abstract void ReordenarSegunChance();

		public abstract void AutoGenerar();

		public abstract void RemoverRepetidos();

		public abstract void RemoverVacios();
	}
	public abstract class DiccionarioDeReaccionBase<T_linea> : DiccionarioDeReaccionBase where T_linea : DiccionarioDeReaccionBase.LineaDeTextoBase
	{
		public abstract List<T_linea> lineasDeTexto { get; protected set; }

		protected abstract T_linea ObtenerNuevaInstancia(string text);

		public override void ReordenarSegunChance()
		{
			lineasDeTexto.Sort((T_linea x, T_linea y) => x.chance.CompareTo(y.chance));
		}

		public override void AutoGenerar()
		{
			auto = auto.Trim();
			if (!string.IsNullOrEmpty(auto))
			{
				string[] array = auto.Split(new string[2] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					T_linea item = ObtenerNuevaInstancia(text.Trim());
					lineasDeTexto.Add(item);
				}
				auto = string.Empty;
			}
		}

		public override void RemoverRepetidos()
		{
			IEnumerable<T_linea> collection = from x in lineasDeTexto
				group x by x.texto into x
				select x.First();
			lineasDeTexto = new List<T_linea>(collection);
		}

		public override void RemoverVacios()
		{
			lineasDeTexto.ForEach(delegate(T_linea l)
			{
				l.texto.Trim();
			});
			lineasDeTexto.RemoveAll((T_linea l) => string.IsNullOrEmpty(l.texto));
		}
	}
}
