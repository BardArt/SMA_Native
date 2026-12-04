using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Handlers.Memoria;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers
{
	[MemoriaFunctions]
	[RequireComponent(typeof(IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable>))]
	public class MemoriaDeSujetosNpcFemenina : CustomMonobehaviour, ISujetosNpcMemoria<ISujetoIdentificableNpc>
	{
		public const string sujetoReferencedDataName = "belongToNPC";

		[Obsolete("no era un fix real... solo se cargaran al npc mapa los datos q si necesite, el resto se ignorara", true)]
		public static HashSet<string> IgnorarDataKeys = new HashSet<string> { "Fatigue" };

		public static readonly HashSet<string> npcMapaDataKeys = new HashSet<string>
		{
			"Rated", "Interviewed", "CALIFICADO", "Nombre", "Apellido", "SourceNivel", "NPCsFinalesDePiscina", "NPCsFinalesEsperandoPiscina", "AparienciaFisica", "Personalidad",
			"height", "chest", "waist", "hips"
		};

		public static void ObtenerTODOS_NPCs_IDs(IMemoria memoria, List<string> idsResultado)
		{
			foreach (IMemoryNode<string, string> child in memoria.LeerDeep("root/NPC/").children)
			{
				idsResultado.Add(child.nodeID);
			}
		}

		public static bool Contiene(IMemoria memoria, string npcID)
		{
			if (string.IsNullOrEmpty(npcID))
			{
				return false;
			}
			string nodeRuta = "root/NPC/" + npcID;
			return memoria.LeerDeep(nodeRuta) != null;
		}

		public static bool EsValido(IMemoria memoria, string npcID)
		{
			if (string.IsNullOrEmpty(npcID))
			{
				return false;
			}
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return false;
			}
			string text = jsonMemoryNode.FindData("AparienciaFisica")?.ToString();
			string text2 = jsonMemoryNode.FindData("Personalidad")?.ToString();
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				return false;
			}
			if (!MemoriaDeSujetosDeAparienciaFemenina.EsValido(memoria, text))
			{
				return false;
			}
			if (!MemoriaDeSujetosDePersonalidadFemenina.EsValido(memoria, text2))
			{
				return false;
			}
			return true;
		}

		public static ISujetoIdentificableNpc LeerNpcEnMemoriaFirstOrDefault(IMemoria memoria)
		{
			string nodeRuta = "root/NPC/";
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return null;
			}
			IMemoryNode<string, string> memoryNode = jsonMemoryNode.children.FirstOrDefault();
			if (memoryNode == null)
			{
				return null;
			}
			return LeerNpcEnMemoria(memoria, memoryNode.nodeID);
		}

		public static void SetNpcReferencia(IMemoria memoria, string npcID, string dataID, string value)
		{
			string nodeRuta = "root/NPC/" + npcID + "/referencias";
			memoria.LeerDeep(nodeRuta, crear: true).AddData(dataID, value);
			string nodeRuta2 = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta2);
			if (jsonMemoryNode == null)
			{
				Debug.LogError("No se pudo definir referencias de sub mapas apariencia y personaldiad");
				return;
			}
			string text = jsonMemoryNode.FindData("AparienciaFisica")?.ToString();
			string text2 = jsonMemoryNode.FindData("Personalidad")?.ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				MemoriaDeSujetosDeAparienciaFemenina.SetSujetoReferencia(memoria, text, dataID, value);
			}
			else
			{
				Debug.LogError("Npc " + npcID + " no tiene apariencia para add reference: " + dataID + " con valor " + value);
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				MemoriaDeSujetosDePersonalidadFemenina.SetSujetoReferencia(memoria, text2, dataID, value);
				return;
			}
			Debug.LogError("Npc " + npcID + " no tiene personalidad para add reference: " + dataID + " con valor " + value);
		}

		public static string GetNpcReferencia(IMemoria memoria, string npcID, string dataID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/referencias";
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return null;
			}
			string text = jsonMemoryNode.FindData(dataID);
			string nodeRuta2 = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode2 = memoria.LeerDeep(nodeRuta2);
			if (jsonMemoryNode2 == null)
			{
				Debug.LogError("No se pudo Obtener referencias de sub mapas apariencia y personaldiad");
				return text;
			}
			string text2 = jsonMemoryNode2.FindData("AparienciaFisica")?.ToString();
			string text3 = jsonMemoryNode2.FindData("Personalidad")?.ToString();
			if (!string.IsNullOrWhiteSpace(text2))
			{
				string sujetoReferencia = MemoriaDeSujetosDeAparienciaFemenina.GetSujetoReferencia(memoria, text2, dataID);
				if (sujetoReferencia != text)
				{
					Debug.LogError("La referencia de npc y de apariencia son diferentes: " + sujetoReferencia + " " + text);
				}
			}
			if (!string.IsNullOrWhiteSpace(text3))
			{
				string sujetoReferencia2 = MemoriaDeSujetosDePersonalidadFemenina.GetSujetoReferencia(memoria, text3, dataID);
				if (sujetoReferencia2 != text)
				{
					Debug.LogError("La referencia de npc y de personalidad son diferentes: " + sujetoReferencia2 + " " + text);
				}
			}
			return text;
		}

		public static void DeleteNpcReferencia(IMemoria memoria, string npcID, string dataID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/referencias";
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return;
			}
			jsonMemoryNode.RemoverData(dataID);
			string nodeRuta2 = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode2 = memoria.LeerDeep(nodeRuta2);
			if (jsonMemoryNode2 == null)
			{
				Debug.LogError("No se pudo Borrar referencias de sub mapas apariencia y personaldiad");
				return;
			}
			string text = jsonMemoryNode2.FindData("AparienciaFisica")?.ToString();
			string text2 = jsonMemoryNode2.FindData("Personalidad")?.ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				MemoriaDeSujetosDeAparienciaFemenina.DeleteSujetoReferencia(memoria, text, dataID);
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				MemoriaDeSujetosDePersonalidadFemenina.DeleteSujetoReferencia(memoria, text2, dataID);
			}
		}

		public static ISujetoIdentificableNpc LeerNpcEnMemoria(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return null;
			}
			string text = jsonMemoryNode.FindData("AparienciaFisica")?.ToString();
			string text2 = jsonMemoryNode.FindData("Personalidad")?.ToString();
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableNpcAlteradoresFemeninos>();
			sujetoIdentificableNpcAlteradoresFemeninos.name = npcID;
			sujetoIdentificableNpcAlteradoresFemeninos.NpcID = Guid.Parse(npcID);
			if (!string.IsNullOrWhiteSpace(text))
			{
				sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisicaMapa = MemoriaDeSujetosDeAparienciaFemenina.LeerSujetoDesdeMemoria(memoria, text) as SujetoIdentificableAlteradoresAparienciaFemeninos;
				if (sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisicaMapa == null)
				{
					Debug.LogWarning("No existia apariencia: " + text + " en memoria");
					sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisicaMapa = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresAparienciaFemeninos>();
				}
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				sujetoIdentificableNpcAlteradoresFemeninos.personalidadMapa = MemoriaDeSujetosDePersonalidadFemenina.LeerSujetoDesdeMemoria(memoria, text2) as SujetoIdentificableAlteradoresPersonalidadFemeninos;
				if (sujetoIdentificableNpcAlteradoresFemeninos.personalidadMapa == null)
				{
					Debug.LogWarning("No existia personalidad: " + text2 + " en memoria");
					sujetoIdentificableNpcAlteradoresFemeninos.personalidadMapa = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresPersonalidadFemeninos>();
				}
			}
			foreach (KeyValuePair<string, string> datum in jsonMemoryNode.data)
			{
				if (npcMapaDataKeys.Contains(datum.Key))
				{
					sujetoIdentificableNpcAlteradoresFemeninos.dataContainer.AddData(datum.Key, datum.Value);
				}
			}
			return sujetoIdentificableNpcAlteradoresFemeninos;
		}

		public static void EscribirNpcAparienciaFisicaEnMemoria(IMemoria memoria, ISujetoIdentificableNpc npc)
		{
			string text = npc.NpcID.ToString();
			string nodeRuta = "root/NPC/" + text;
			IJsonMemoryNode jsonMemoryNode = memoria.EscribirDeep(nodeRuta);
			if (npc.aparienciaFisica != null)
			{
				string data = npc.aparienciaFisica.sujetoID.ToString();
				jsonMemoryNode.AddData("AparienciaFisica", data);
				npc.dataContainer.AddData("AparienciaFisica", data);
				MemoriaDeSujetosDeAparienciaFemenina.EscribirSujetoAMemoria(memoria, npc.aparienciaFisica);
				MemoriaDeSujetosDeAparienciaFemenina.SetSujetoReferencia(memoria, npc.aparienciaFisica.sujetoID.ToString(), "belongToNPC", npc.NpcID.ToString());
			}
		}

		public static void EscribirNpcEnMemoria(IMemoria memoria, ISujetoIdentificableNpc npc)
		{
			string text = npc.NpcID.ToString();
			string nodeRuta = "root/NPC/" + text;
			IJsonMemoryNode jsonMemoryNode = memoria.EscribirDeep(nodeRuta);
			if (npc.aparienciaFisica != null)
			{
				string data = npc.aparienciaFisica.sujetoID.ToString();
				jsonMemoryNode.AddData("AparienciaFisica", data);
				npc.dataContainer.AddData("AparienciaFisica", data);
				MemoriaDeSujetosDeAparienciaFemenina.EscribirSujetoAMemoria(memoria, npc.aparienciaFisica);
				MemoriaDeSujetosDeAparienciaFemenina.SetSujetoReferencia(memoria, npc.aparienciaFisica.sujetoID.ToString(), "belongToNPC", npc.NpcID.ToString());
			}
			if (npc.personalidad != null)
			{
				string data2 = npc.personalidad.sujetoID.ToString();
				jsonMemoryNode.AddData("Personalidad", data2);
				npc.dataContainer.AddData("Personalidad", data2);
				MemoriaDeSujetosDePersonalidadFemenina.EscribirSujetoAMemoria(memoria, npc.personalidad);
				MemoriaDeSujetosDePersonalidadFemenina.SetSujetoReferencia(memoria, npc.personalidad.sujetoID.ToString(), "belongToNPC", npc.NpcID.ToString());
			}
			foreach (KeyValuePair<string, string> allDatum in npc.GetAllData())
			{
				if (!npcMapaDataKeys.Contains(allDatum.Key))
				{
					Debug.LogError("Intentando Guardar un dato q no es de npc: " + allDatum.Key);
				}
				else
				{
					jsonMemoryNode.AddData(allDatum.Key, allDatum.Value);
				}
			}
		}

		public static void Escribir_DATA_DeNpcAMemoria(IMemoria memoria, ISujetoIdentificableNpc npc)
		{
			string text = npc.NpcID.ToString();
			string nodeRuta = "root/NPC/" + text;
			IJsonMemoryNode jsonMemoryNode = memoria.EscribirDeep(nodeRuta);
			foreach (KeyValuePair<string, string> allDatum in npc.GetAllData())
			{
				if (!npcMapaDataKeys.Contains(allDatum.Key))
				{
					Debug.LogError("Intentando Guardar un dato q no es de npc: " + allDatum.Key);
				}
				else
				{
					jsonMemoryNode.AddData(allDatum.Key, allDatum.Value);
				}
			}
			MemoriaDeSujetosDeAparienciaFemenina.Escribir_DATA_DeSujetoAMemoria(memoria, npc.aparienciaFisica);
			MemoriaDeSujetosDePersonalidadFemenina.Escribir_DATA_DeSujetoAMemoria(memoria, npc.personalidad);
		}

		public static void EscribirPortraitDeNpcAMemoria(IMemoria memoria, ISujetoIdentificableNpc npc, Texture2D portrait)
		{
			if (!(portrait == null))
			{
				string text = npc.NpcID.ToString();
				string nodeRuta = "root/NPC/" + text;
				memoria.EscribirDeep(nodeRuta).AddData("Portrait", portrait);
			}
		}

		public static void RemoverPortraitDeNpcAMemoria(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID;
			memoria.EscribirDeep(nodeRuta).RemoverData("Portrait");
		}

		public static void EscribirNpcAMemoriaCompleto(IMemoria memoria, ISujetoIdentificableNpc npc, Texture2D portrait = null)
		{
			EscribirNpcEnMemoria(memoria, npc);
			Escribir_DATA_DeNpcAMemoria(memoria, npc);
			if (portrait != null)
			{
				EscribirPortraitDeNpcAMemoria(memoria, npc, portrait);
			}
		}

		public static void BorrarNpcEnMemoria(IMemoria memoria, string npcID, bool forzar)
		{
			string text = "root/NPC/" + npcID;
			if (!forzar)
			{
				IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(text + "/referencias");
				if (jsonMemoryNode != null)
				{
					IReadOnlyDictionary<string, string> data = jsonMemoryNode.data;
					if (data.Count > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("NPC: " + npcID + " cant be deleted, it has " + data.Count + " references:");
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
						return;
					}
				}
			}
			IJsonMemoryNode jsonMemoryNode2 = memoria.RemoverDeep(text);
			if (jsonMemoryNode2 != null)
			{
				string text2 = jsonMemoryNode2.FindData("AparienciaFisica")?.ToString();
				string text3 = jsonMemoryNode2.FindData("Personalidad")?.ToString();
				if (!string.IsNullOrWhiteSpace(text2))
				{
					MemoriaDeSujetosDeAparienciaFemenina.DeleteSujetoReferencia(memoria, text2, "belongToNPC");
					MemoriaDeSujetosDeAparienciaFemenina.BorrarNodeEnMemoria(memoria, text2, forzar);
				}
				if (!string.IsNullOrWhiteSpace(text3))
				{
					MemoriaDeSujetosDePersonalidadFemenina.DeleteSujetoReferencia(memoria, text3, "belongToNPC");
					MemoriaDeSujetosDePersonalidadFemenina.BorrarPersonalidadMapa(memoria, text3, forzar);
				}
			}
		}

		public void Init()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
		}

		public string LeerData(string npcID, string key)
		{
			string nodeRuta = "root/NPC/" + npcID;
			return GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta)?.FindData(key);
		}

		public ISujetoIdentificableNpc LeerSujetoNpcEnMemoria(string npcID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return LeerNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, npcID);
		}

		public bool EscribirSujetoEnMemoria(string npcID, ISujetoIdentificableNpc sujeto)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				if (npcID != sujeto.NpcID.ToString())
				{
					throw new InvalidOperationException();
				}
				EscribirNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, sujeto);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool Escribir_DATA_DeNpcAMemoria(string npcID, ISujetoIdentificableNpc sujeto)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				if (npcID != sujeto.NpcID.ToString())
				{
					throw new InvalidOperationException();
				}
				Escribir_DATA_DeNpcAMemoria(GlobalSingletonV2<MemoriaJson>.instance, sujeto);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void BorrarSujetoDeLaMemoria(string npcID, bool forzar)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			BorrarNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, npcID, forzar);
		}

		bool ISujetosNpcMemoria<ISujetoIdentificableNpc>.Contiene(string npcID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return Contiene(GlobalSingletonV2<MemoriaJson>.instance, npcID);
		}

		bool ISujetosNpcMemoria<ISujetoIdentificableNpc>.EsValido(string npcID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return EsValido(GlobalSingletonV2<MemoriaJson>.instance, npcID);
		}

		void ISujetosNpcMemoria<ISujetoIdentificableNpc>.ObtenerTODOS_NPCs_IDs(List<string> idsResultado)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			ObtenerTODOS_NPCs_IDs(GlobalSingletonV2<MemoriaJson>.instance, idsResultado);
		}
	}
}
