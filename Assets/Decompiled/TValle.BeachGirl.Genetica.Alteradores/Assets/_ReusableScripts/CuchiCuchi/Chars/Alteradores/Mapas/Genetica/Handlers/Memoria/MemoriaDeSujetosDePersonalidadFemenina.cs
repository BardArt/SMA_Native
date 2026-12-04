using System;
using System.Collections.Generic;
using System.Text;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Handlers.Memoria
{
	[MemoriaFunctions]
	public sealed class MemoriaDeSujetosDePersonalidadFemenina : CustomMonobehaviour, ISujetosMemoria<ISujetoIdentificable>
	{
		public const string Nivel = "Nivel";

		public const string Version = "Version";

		public const int CurrentVersion = 1;

		public const string Fitness = "Fitness_";

		public static bool Contiene(IMemoria memoria, string PersonalidadID)
		{
			if (string.IsNullOrEmpty(PersonalidadID))
			{
				return false;
			}
			return LeerNodeDesdeMemoria(memoria, PersonalidadID) != null;
		}

		public static bool EsValido(IMemoria memoria, string PersonalidadID)
		{
			if (string.IsNullOrEmpty(PersonalidadID))
			{
				return false;
			}
			IJsonMemoryNode jsonMemoryNode = LeerNodeDesdeMemoria(memoria, PersonalidadID);
			if (jsonMemoryNode == null)
			{
				return false;
			}
			return MapaDeAlteradoresAMemoriaUtil.IsValid(jsonMemoryNode);
		}

		public static T_Mapa LeerMapaDesdeMemoria<T_Mapa>(IMemoria memoria, string PersonalidadID) where T_Mapa : MapaDeAlteracionesPersonalidadFemeninaBase
		{
			IJsonMemoryNode node;
			return LeerMapaDesdeMemoria<T_Mapa>(memoria, PersonalidadID, out node);
		}

		public static T_Mapa LeerMapaDesdeMemoria<T_Mapa>(IMemoria memoria, string PersonalidadID, out IJsonMemoryNode node) where T_Mapa : MapaDeAlteracionesPersonalidadFemeninaBase
		{
			node = LeerNodeDesdeMemoria(memoria, PersonalidadID);
			if (node == null)
			{
				return null;
			}
			T_Mapa result = ScriptableObject.CreateInstance<T_Mapa>();
			MapaDeAlteradoresAMemoriaUtil.AMapa(result, node);
			return result;
		}

		public static IJsonMemoryNode EscribirMapaAMemoria(IMemoria memoria, string PersonalidadID, MapaDeAlteracionesPersonalidadFemeninaBase mapa)
		{
			string nodeRuta = "root/Personalidad/" + PersonalidadID;
			IJsonMemoryNode result = memoria.EscribirDeep(nodeRuta);
			MapaDeAlteradoresAMemoriaUtil.ANode(result, mapa);
			return result;
		}

		public static IJsonMemoryNode LeerNodeDesdeMemoria(IMemoria memoria, string PersonalidadID)
		{
			string nodeRuta = "root/Personalidad/" + PersonalidadID;
			return memoria.LeerDeep(nodeRuta);
		}

		public static IJsonMemoryNode BorrarPersonalidadMapa(IMemoria memoria, string PersonalidadID, bool forzar)
		{
			string text = "root/Personalidad/" + PersonalidadID;
			if (!forzar)
			{
				IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(text + "/referencias");
				if (jsonMemoryNode != null)
				{
					IReadOnlyDictionary<string, string> data = jsonMemoryNode.data;
					if (data.Count > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("Sujeto de Personalidad: " + PersonalidadID + " cant be deleted, it has " + data.Count + " references:");
						foreach (KeyValuePair<string, string> item in data)
						{
							stringBuilder.Append(" ");
							stringBuilder.Append(item.Key + "->" + item.Value);
						}
						if (Application.isEditor)
						{
							Debug.LogError(stringBuilder.ToString());
						}
						else
						{
							Debug.LogWarning(stringBuilder.ToString());
						}
						return null;
					}
				}
			}
			return memoria.RemoverDeep(text);
		}

		public static ISujetoIdentificable LeerSujetoDesdeMemoria(IMemoria memoria, string PersonalidadID)
		{
			IJsonMemoryNode node;
			MapaDeAlteracionesPersonalidadFemeninaIndependiente mapaDeAlteracionesPersonalidadFemeninaIndependiente = LeerMapaDesdeMemoria<MapaDeAlteracionesPersonalidadFemeninaIndependiente>(memoria, PersonalidadID, out node);
			if (mapaDeAlteracionesPersonalidadFemeninaIndependiente == null)
			{
				return null;
			}
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresPersonalidadFemeninos>();
			sujetoIdentificableAlteradoresPersonalidadFemeninos.@base = mapaDeAlteracionesPersonalidadFemeninaIndependiente;
			sujetoIdentificableAlteradoresPersonalidadFemeninos.nivel = node.FindDataInt("Nivel", 0);
			switch (node.FindDataInt("Version", 0))
			{
			case 0:
				LoadFitnessZeroToOne(node, sujetoIdentificableAlteradoresPersonalidadFemeninos);
				node.AddData("Version", 1);
				break;
			case 1:
				LoadFitnessSameVersion(node, sujetoIdentificableAlteradoresPersonalidadFemeninos);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			sujetoIdentificableAlteradoresPersonalidadFemeninos.name = PersonalidadID;
			sujetoIdentificableAlteradoresPersonalidadFemeninos.sujetoID = Guid.Parse(PersonalidadID);
			return sujetoIdentificableAlteradoresPersonalidadFemeninos;
		}

		private static void LoadFitnessSameVersion(IJsonMemoryNode Mem, SujetoIdentificableAlteradoresPersonalidadFemeninos sujeto)
		{
			foreach (KeyValuePair<string, string> datum in Mem.data)
			{
				if (datum.Key.StartsWith("Fitness_"))
				{
					string text = datum.Key.Replace("Fitness_", "");
					if (!sujeto.conjuntoPorNombre.TryGetValue(text, out var value))
					{
						Debug.LogError("No se encontro conjunto con nombre: " + text + ", se cargara con fitness zero...", sujeto);
					}
					value.fitnes = datum.Value.DataToFloat(0f);
				}
			}
		}

		private static void LoadFitnessZeroToOne(IJsonMemoryNode Mem, SujetoIdentificableAlteradoresPersonalidadFemeninos sujeto)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (KeyValuePair<string, string> datum in Mem.data)
			{
				if (!datum.Key.StartsWith("Fitness_"))
				{
					continue;
				}
				IReadOnlyList<string> readOnlyList = ConjuntosDePersonalidad.OldVersion0.ParceName0To1(datum.Key.Replace("Fitness_", ""));
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					string text = readOnlyList[i];
					if (!sujeto.conjuntoPorNombre.TryGetValue(text, out var value))
					{
						Debug.LogError("No se encontro conjunto con nombre: " + text + ", se cargara con fitness zero...", sujeto);
						continue;
					}
					value.fitnes = datum.Value.DataToFloat(0f);
					hashSet.Add(datum.Key);
				}
			}
			foreach (string item in hashSet)
			{
				Mem.RemoverData(item);
			}
		}

		public static void EscribirSujetoAMemoria(IMemoria memoria, ISujetoIdentificable personalidad)
		{
			EscribirMapaAMemoria(memoria, personalidad.sujetoID.ToString(), ((SujetoIdentificableAlteradoresPersonalidadFemeninos)personalidad).@base);
			Escribir_DATA_DeSujetoAMemoria(memoria, personalidad);
		}

		public static void Escribir_DATA_DeSujetoAMemoria(IMemoria memoria, ISujetoIdentificable personalidad)
		{
			string nodeRuta = "root/Personalidad/" + personalidad.sujetoID.ToString();
			IJsonMemoryNode node = memoria.EscribirDeep(nodeRuta);
			node.AddData("Nivel", (personalidad as ISujetoNivel)?.nivel ?? 0);
			node.AddData("Version", 1);
			foreach (IConjuntoDeGenes conjunto in personalidad.conjuntos)
			{
				node.AddData("Fitness_" + conjunto.conjuntoName, conjunto.fitnes);
			}
		}

		public static void BorrarPersonalidadSujeto(IMemoria memoria, string sujetoID, bool forzar)
		{
			BorrarPersonalidadMapa(memoria, sujetoID, forzar);
		}

		public static void SetSujetoReferencia(IMemoria memoria, string sujetoID, string dataID, string value)
		{
			string nodeRuta = "root/Personalidad/" + sujetoID + "/referencias";
			memoria.LeerDeep(nodeRuta, crear: true).AddData(dataID, value);
		}

		public static string GetSujetoReferencia(IMemoria memoria, string sujetoID, string dataID)
		{
			string nodeRuta = "root/Personalidad/" + sujetoID + "/referencias";
			return memoria.LeerDeep(nodeRuta)?.FindData(dataID);
		}

		public static void DeleteSujetoReferencia(IMemoria memoria, string sujetoID, string dataID)
		{
			string nodeRuta = "root/Personalidad/" + sujetoID + "/referencias";
			memoria.LeerDeep(nodeRuta)?.RemoverData(dataID);
		}

		public void Init()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
		}

		public ISujetoIdentificable LeerSujetoEnMemoria(string sujetoID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return LeerSujetoDesdeMemoria(GlobalSingletonV2<MemoriaJson>.instance, sujetoID);
		}

		public bool EscribirSujetoEnMemoria(string sujetoID, ISujetoIdentificable sujeto)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				if (sujetoID != sujeto.sujetoID.ToString())
				{
					throw new InvalidOperationException();
				}
				EscribirSujetoAMemoria(GlobalSingletonV2<MemoriaJson>.instance, sujeto);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void BorrarSujetoEnMemoria(string sujetoID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			BorrarPersonalidadSujeto(GlobalSingletonV2<MemoriaJson>.instance, sujetoID, forzar: false);
		}

		bool ISujetosMemoria<ISujetoIdentificable>.Contiene(string PersonalidadID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return Contiene(GlobalSingletonV2<MemoriaJson>.instance, PersonalidadID);
		}

		bool ISujetosMemoria<ISujetoIdentificable>.EsValido(string PersonalidadID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return EsValido(GlobalSingletonV2<MemoriaJson>.instance, PersonalidadID);
		}
	}
}
