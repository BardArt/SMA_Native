using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.Genetica;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Clases
{
	public static class DecodificadorDeGenes
	{
		public static void Codificar(IReadOnlyCollection<ModificadoresDeAlterador> modificadores, IReadOnlyDictionary<object, GeneItem> cadena)
		{
			foreach (KeyValuePair<object, GeneItem> item2 in cadena)
			{
				if (item2.Key is Tuple<string, int> tuple)
				{
					string alteradorNombre = tuple.Item1;
					int item = tuple.Item2;
					ModificadoresDeAlterador modificadoresDeAlterador = modificadores.FirstOrDefault((ModificadoresDeAlterador m) => m.alteradorName == alteradorNombre);
					if (modificadoresDeAlterador != null && modificadoresDeAlterador.modificadores != null && item < modificadoresDeAlterador.modificadores.Length)
					{
						modificadoresDeAlterador.modificadores[item] = item2.Value.valor;
					}
				}
			}
		}

		public static void Codificar(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadores, IReadOnlyDictionary<object, GeneItem> cadena)
		{
			foreach (KeyValuePair<object, GeneItem> item3 in cadena)
			{
				if (item3.Key is Tuple<string, int> { Item1: var item, Item2: var item2 } && modificadores.TryGetValue(item, out var value) && value.modificadores != null && item2 < value.modificadores.Length)
				{
					value.modificadores[item2] = item3.Value.valor;
				}
			}
		}

		public static void Decodificar(IReadOnlyCollection<ModificadoresDeAlterador> modificadores, IDictionary<object, GeneItem> cadenaResultado)
		{
			foreach (ModificadoresDeAlterador modificadore in modificadores)
			{
				for (int i = 0; i < modificadore.modificadores.Length; i++)
				{
					float valor = modificadore.modificadores[i];
					GeneItem value = default(GeneItem);
					Tuple<string, int> key = (Tuple<string, int>)(value.identificador = new Tuple<string, int>(modificadore.alteradorName, i));
					value.valor = valor;
					value.sensible = modificadore.sensible;
					value.volatil = modificadore.volatil;
					cadenaResultado.Add(key, value);
				}
			}
		}

		public static IReadOnlyDictionary<object, GeneItem> Decodificar(IReadOnlyCollection<ModificadoresDeAlterador> modificadores)
		{
			Dictionary<object, GeneItem> dictionary = new Dictionary<object, GeneItem>();
			Decodificar(modificadores, dictionary);
			return dictionary;
		}

		public static IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> DecodificarV2(IReadOnlyCollection<ModificadoresDeAlterador> modificadores)
		{
			Dictionary<string, IReadOnlyDictionary<int, GeneItem>> dictionary = new Dictionary<string, IReadOnlyDictionary<int, GeneItem>>(modificadores.Count);
			foreach (ModificadoresDeAlterador modificadore in modificadores)
			{
				Dictionary<int, GeneItem> dictionary2 = new Dictionary<int, GeneItem>(modificadore.modificadores.Length);
				for (int i = 0; i < modificadore.modificadores.Length; i++)
				{
					float valor = modificadore.modificadores[i];
					GeneItem value = default(GeneItem);
					Tuple<string, int> identificador = new Tuple<string, int>(modificadore.alteradorName, i);
					value.identificador = identificador;
					value.valor = valor;
					value.sensible = modificadore.sensible;
					value.volatil = modificadore.volatil;
					dictionary2.Add(i, value);
				}
				dictionary.Add(modificadore.alteradorName, dictionary2);
			}
			return dictionary;
		}
	}
}
