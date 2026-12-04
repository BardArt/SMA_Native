using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Genetica;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos
{
	public class ConjuntosDeAparienciaFisica : DiccionarioDeStrings<ConjuntosDeAparienciaFisica>
	{
		public static class OldVersion0
		{
			[IgnoreDiccionarioDeStrings]
			public const string figuraName = "figura";

			[IgnoreDiccionarioDeStrings]
			public const string pielName = "piel";

			[IgnoreDiccionarioDeStrings]
			public const string rostroName = "rostro";

			[IgnoreDiccionarioDeStrings]
			public const string cabelloName = "cabello";

			[IgnoreDiccionarioDeStrings]
			public const string ojosName = "ojos";

			[IgnoreDiccionarioDeStrings]
			public const string narizName = "nariz";

			[IgnoreDiccionarioDeStrings]
			public const string bocaName = "boca";

			[IgnoreDiccionarioDeStrings]
			public const string senosName = "senos";

			[IgnoreDiccionarioDeStrings]
			public const string nalgasName = "nalgas";

			[IgnoreDiccionarioDeStrings]
			public const string entrepiernaName = "entrepierna";

			public static IReadOnlyList<string> ParceName0To1(string oldName)
			{
				return oldName switch
				{
					"figura" => new string[6] { "height", "body", "head", "arms", "waist_hip", "legs" }, 
					"piel" => new string[1] { "skin" }, 
					"rostro" => new string[1] { "face" }, 
					"cabello" => new string[1] { "hair" }, 
					"ojos" => new string[1] { "eyes" }, 
					"nariz" => new string[1] { "nose" }, 
					"boca" => new string[1] { "mouth" }, 
					"senos" => new string[1] { "breast" }, 
					"nalgas" => new string[1] { "buttocks" }, 
					"entrepierna" => new string[1] { "crotch" }, 
					_ => new string[1] { oldName }, 
				};
			}
		}

		[IgnoreDiccionarioDeStrings]
		public const string heightName = "height";

		[IgnoreDiccionarioDeStrings]
		public const string bodyName = "body";

		[IgnoreDiccionarioDeStrings]
		public const string skinName = "skin";

		[IgnoreDiccionarioDeStrings]
		public const string hairName = "hair";

		[IgnoreDiccionarioDeStrings]
		public const string headName = "head";

		[IgnoreDiccionarioDeStrings]
		public const string faceName = "face";

		[IgnoreDiccionarioDeStrings]
		public const string eyesName = "eyes";

		[IgnoreDiccionarioDeStrings]
		public const string noseName = "nose";

		[IgnoreDiccionarioDeStrings]
		public const string mouthName = "mouth";

		[IgnoreDiccionarioDeStrings]
		public const string breastName = "breast";

		[IgnoreDiccionarioDeStrings]
		public const string armsName = "arms";

		[IgnoreDiccionarioDeStrings]
		public const string waist_hipName = "waist_hip";

		[IgnoreDiccionarioDeStrings]
		public const string crotchName = "crotch";

		[IgnoreDiccionarioDeStrings]
		public const string buttocksName = "buttocks";

		[IgnoreDiccionarioDeStrings]
		public const string legsName = "legs";

		[IgnoreDiccionarioDeStrings]
		public const string othersName = "others";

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
						{ "height", height },
						{ "body", body },
						{ "skin", skin },
						{ "hair", hair },
						{ "head", head },
						{ "face", face },
						{ "eyes", eyes },
						{ "nose", nose },
						{ "mouth", mouth },
						{ "breast", breast },
						{ "arms", arms },
						{ "waist_hip", waist_hip },
						{ "crotch", crotch },
						{ "buttocks", buttocks },
						{ "legs", legs }
					};
				}
				return m_conjuntos;
			}
		}

		public static IConjuntoDeGenes[] conjuntosCopia => new IConjuntoDeGenes[15]
		{
			new ConjuntoEspecificoGenerico("height"),
			new ConjuntoEspecificoGenerico("body"),
			new ConjuntoEspecificoGenerico("skin"),
			new ConjuntoEspecificoGenerico("hair"),
			new ConjuntoEspecificoGenerico("head"),
			new ConjuntoEspecificoGenerico("face"),
			new ConjuntoEspecificoGenerico("eyes"),
			new ConjuntoEspecificoGenerico("nose"),
			new ConjuntoEspecificoGenerico("mouth"),
			new ConjuntoEspecificoGenerico("breast"),
			new ConjuntoEspecificoGenerico("arms"),
			new ConjuntoEspecificoGenerico("waist_hip"),
			new ConjuntoEspecificoGenerico("crotch"),
			new ConjuntoEspecificoGenerico("buttocks"),
			new ConjuntoEspecificoGenerico("legs")
		};

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> heightNombres => DiccionarioDeStrings<DiccionarioDeConjuntoHeight1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> bodyNombres => DiccionarioDeStrings<DiccionarioDeConjuntoBody1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> skinNombres => DiccionarioDeStrings<DiccionarioDeConjuntoSkin1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> hairNombres => DiccionarioDeStrings<DiccionarioDeConjuntoHair1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> headNombres => DiccionarioDeStrings<DiccionarioDeConjuntoHead1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> faceNombres => DiccionarioDeStrings<DiccionarioDeConjuntoFace1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> eyesNombres => DiccionarioDeStrings<DiccionarioDeConjuntoEyes1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> noseNombres => DiccionarioDeStrings<DiccionarioDeConjuntoNose1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> mouthNombres => DiccionarioDeStrings<DiccionarioDeConjuntoMouth1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> breastNombres => DiccionarioDeStrings<DiccionarioDeConjuntoBreast1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> armsNombres => DiccionarioDeStrings<DiccionarioDeConjuntoArms1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> waist_hipNombres => DiccionarioDeStrings<DiccionarioDeConjuntoWaist_Hip1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> crotchNombres => DiccionarioDeStrings<DiccionarioDeConjuntoEntrepierna1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> buttocksNombres => DiccionarioDeStrings<DiccionarioDeConjuntoNalgas1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> legsNombres => DiccionarioDeStrings<DiccionarioDeConjuntoLegs1>.nombresSet;

		[AddToDiccionarioDeStrings]
		public static IReadOnlyCollection<string> otherNombres => DiccionarioDeStrings<DiccionarioDeConjuntoOther1>.nombresSet;

		public static IReadOnlyCollection<object> height => heightNombres;

		public static IReadOnlyCollection<object> body => bodyNombres;

		public static IReadOnlyCollection<object> skin => skinNombres;

		public static IReadOnlyCollection<object> hair => hairNombres;

		public static IReadOnlyCollection<object> head => headNombres;

		public static IReadOnlyCollection<object> face => faceNombres;

		public static IReadOnlyCollection<object> eyes => eyesNombres;

		public static IReadOnlyCollection<object> nose => noseNombres;

		public static IReadOnlyCollection<object> mouth => mouthNombres;

		public static IReadOnlyCollection<object> breast => breastNombres;

		public static IReadOnlyCollection<object> arms => armsNombres;

		public static IReadOnlyCollection<object> waist_hip => waist_hipNombres;

		public static IReadOnlyCollection<object> crotch => crotchNombres;

		public static IReadOnlyCollection<object> buttocks => buttocksNombres;

		public static IReadOnlyCollection<object> legs => legsNombres;

		public static bool integridadChecked => m_integridadChecked;

		public static IReadOnlyCollection<object> ObtenerConjuntoIdentificadores(string conjuntoName)
		{
			return conjuntoName switch
			{
				"height" => height, 
				"body" => body, 
				"skin" => skin, 
				"hair" => hair, 
				"head" => head, 
				"face" => face, 
				"eyes" => eyes, 
				"nose" => nose, 
				"mouth" => mouth, 
				"breast" => breast, 
				"arms" => arms, 
				"waist_hip" => waist_hip, 
				"crotch" => crotch, 
				"buttocks" => buttocks, 
				"legs" => legs, 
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
			HashSet<string> hashSet = DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombresSet;
			string[] array = DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombres;
			string[] array2 = DiccionarioDeStrings<ConjuntosDeAparienciaFisica>.nombres;
			HashSet<string> hashSet2 = DiccionarioDeStrings<ConjuntosDeAparienciaFisica>.nombresSet;
			bool flag = false;
			if (array.Length != array2.Length)
			{
				Debug.LogError("Alteradores: cantidad no es igual, alteradores son: " + array.Length + ", pero alteradores en conjuntos son: " + array2.Length);
				flag = true;
			}
			for (int i = 0; i < array2.Length; i++)
			{
				if (!hashSet.Contains(array2[i]))
				{
					Debug.LogError("Alterador Missing: " + array2[i]);
					flag = true;
				}
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (!hashSet2.Contains(array[j]))
				{
					Debug.LogError("Alterador Missing Conjunto: " + array[j]);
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
