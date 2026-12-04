using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos
{
	public class ConjuntosDePersonalidad : DiccionarioDeStrings<ConjuntosDePersonalidad>
	{
		public static class OldVersion0
		{
			[IgnoreDiccionarioDeStrings]
			public const string generalName = "general";

			public static IReadOnlyList<string> ParceName0To1(string oldName)
			{
				if (!(oldName == "general"))
				{
					return new string[1] { oldName };
				}
				return new string[6] { "angerManagement", "painTolerance", "slutness", "exhibitionism", "servicing", "summarizing" };
			}
		}

		[IgnoreDiccionarioDeStrings]
		public const string angerManagementName = "angerManagement";

		[IgnoreDiccionarioDeStrings]
		public const string painToleranceName = "painTolerance";

		[IgnoreDiccionarioDeStrings]
		public const string slutnessName = "slutness";

		[IgnoreDiccionarioDeStrings]
		public const string exhibitionismName = "exhibitionism";

		[IgnoreDiccionarioDeStrings]
		public const string servicingName = "servicing";

		[IgnoreDiccionarioDeStrings]
		public const string summarizingName = "summarizing";

		[NonSerialized]
		private static IReadOnlyDictionary<string, IReadOnlyCollection<object>> m_conjuntos;

		private static bool m_integridadChecked;

		public static IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntos
		{
			get
			{
				if (m_conjuntos == null || m_conjuntos.Count == 0)
				{
					m_conjuntos = new Dictionary<string, IReadOnlyCollection<object>>
					{
						{ "angerManagement", angerManagement },
						{ "painTolerance", painTolerance },
						{ "slutness", slutness },
						{ "exhibitionism", exhibitionism },
						{ "servicing", servicing },
						{ "summarizing", summarizing }
					};
				}
				return m_conjuntos;
			}
		}

		public static IConjuntoDeGenes[] conjuntosCopia => new IConjuntoDeGenes[6]
		{
			new ConjuntoEspecificoGenerico("angerManagement"),
			new ConjuntoEspecificoGenerico("painTolerance"),
			new ConjuntoEspecificoGenerico("slutness"),
			new ConjuntoEspecificoGenerico("exhibitionism"),
			new ConjuntoEspecificoGenerico("servicing"),
			new ConjuntoEspecificoGenerico("summarizing")
		};

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> angerManagementNombres => DiccionarioDeStrings<DiccionarioDeConjuntosAngerManagement1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> painToleranceNombres => DiccionarioDeStrings<DiccionarioDeConjuntosPainTolerance1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> slutnessNombres => DiccionarioDeStrings<DiccionarioDeConjuntosSlutness1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> exhibitionismNombres => DiccionarioDeStrings<DiccionarioDeConjuntosExhibitionism1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> servicingNombres => DiccionarioDeStrings<DiccionarioDeConjuntosServicing1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> summarizingNombres => DiccionarioDeStrings<DiccionarioDeConjuntosSummarizing1>.nombresSet;

		public static IReadOnlyCollection<object> angerManagement => angerManagementNombres;

		public static IReadOnlyCollection<object> painTolerance => painToleranceNombres;

		public static IReadOnlyCollection<object> slutness => slutnessNombres;

		public static IReadOnlyCollection<object> exhibitionism => exhibitionismNombres;

		public static IReadOnlyCollection<object> servicing => servicingNombres;

		public static IReadOnlyCollection<object> summarizing => summarizingNombres;

		public static bool integridadChecked => m_integridadChecked;

		public static IReadOnlyCollection<object> ObtenerConjuntoIdentificadores(string conjuntoName)
		{
			return conjuntoName switch
			{
				"angerManagement" => angerManagement, 
				"painTolerance" => painTolerance, 
				"slutness" => slutness, 
				"exhibitionism" => exhibitionism, 
				"servicing" => servicing, 
				"summarizing" => summarizing, 
				_ => throw new ArgumentOutOfRangeException(conjuntoName.ToString()), 
			};
		}

		public static bool ContieneIdentificador(string conjuntoName, object identificador)
		{
			return ObtenerConjuntoIdentificadores(conjuntoName)?.Contains(identificador) == true;
		}

		public static void CheckIntegridad()
		{
			m_integridadChecked = true;
			IReadOnlyCollection<string> setDeNombres = MapaSingleton<MapaDeNombresDeAlteradoresPersonalidad>.instance.all.setDeNombres;
			IReadOnlyList<string> listaDeNombres = MapaSingleton<MapaDeNombresDeAlteradoresPersonalidad>.instance.all.listaDeNombres;
			string[] array = DiccionarioDeStrings<ConjuntosDePersonalidad>.nombres;
			HashSet<string> hashSet = DiccionarioDeStrings<ConjuntosDePersonalidad>.nombresSet;
			bool flag = false;
			if (listaDeNombres.Count != array.Length)
			{
				Debug.LogError("Alteradores: cantidad no es igual, alteradores son: " + listaDeNombres.Count + ", pero alteradores en conjuntos son: " + array.Length);
				flag = true;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (!setDeNombres.Contains(array[i]))
				{
					Debug.LogError("Alterador Missing: " + array[i]);
					flag = true;
				}
			}
			for (int j = 0; j < listaDeNombres.Count; j++)
			{
				if (!hashSet.Contains(listaDeNombres[j]))
				{
					Debug.LogError("Alterador Missing Conjunto: " + listaDeNombres[j]);
					flag = true;
				}
			}
			if (!flag)
			{
				Debug.Log("Los alteradores y los conjuntos de modificadores, estan en buen estado");
			}
		}
	}
}
