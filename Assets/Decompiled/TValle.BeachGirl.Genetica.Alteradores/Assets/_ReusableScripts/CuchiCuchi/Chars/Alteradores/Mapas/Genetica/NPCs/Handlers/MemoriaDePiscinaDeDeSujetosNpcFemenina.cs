using System;
using System.Collections.Generic;
using System.Globalization;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDePiscinaDeDeSujetosNpcFemenina : AplicableCustomMonobehaviour, ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc>
	{
		public const string rutaDeIDsSujetos = "root/Piscinas/NPC/";

		public const string rutaDeData = "root/Piscinas/DATA/";

		public const string npcReferencedDataName = "InPool";

		[Obsolete("No se usa, las piscinas de npcs no se guardan segun sus submapas, se guardan los npcs y las piscinas de npcs guardan ids de estos npcs", true)]
		public const string rutaDePiscina = "root/Piscinas/";

		private static List<string> m_temp = new List<string>();

		private IPiscinaManagerDeSujetosBase<ISujetoIdentificableNpc> m_piscina;

		private static List<ISujetoIdentificableNpc> m_sujetosTemp = new List<ISujetoIdentificableNpc>();

		public int Count => LeerNPCsIDsCount(m_piscina.ID);

		public static void AddNivel(string PiscinaID, int adding)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/DATA/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta, crear: true);
			string text = jsonMemoryNode.FindData("NIVEL");
			if (text == null)
			{
				jsonMemoryNode.AddData("NIVEL", adding);
			}
			else
			{
				jsonMemoryNode.AddData("NIVEL", Convert.ToInt32(text, CultureInfo.InvariantCulture) + adding);
			}
		}

		public static int GetNivel(string PiscinaID, int defaultValue)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/DATA/" + PiscinaID;
			return GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta, crear: true).FindDataInt("NIVEL", defaultValue);
		}

		public static void BorrarNivel(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/DATA/" + PiscinaID;
			GlobalSingletonV2<MemoriaJson>.instance.RemoverDeep(nodeRuta);
		}

		[Obsolete("", true)]
		public static void LeerSubPiscinasIDs(string PiscinaID, out string subPiscinasIDApariencia, out string subPiscinasIDPersonalidad)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta);
			if (jsonMemoryNode != null)
			{
				subPiscinasIDApariencia = jsonMemoryNode.FindData("AparienciaFisica")?.ToString();
				subPiscinasIDPersonalidad = jsonMemoryNode.FindData("Personalidad")?.ToString();
			}
			else
			{
				subPiscinasIDApariencia = null;
				subPiscinasIDPersonalidad = null;
			}
		}

		[Obsolete("", true)]
		public static void EscribirSubPiscinasIDs(string PiscinaID, IPiscinaManager Apariencia, IPiscinaManager Personalidad)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep(nodeRuta);
			if (Apariencia != null)
			{
				jsonMemoryNode.AddData("AparienciaFisica", Apariencia.ID);
			}
			if (Personalidad != null)
			{
				jsonMemoryNode.AddData("Personalidad", Personalidad.ID);
			}
		}

		[Obsolete("", true)]
		public static void BorrarSubPiscinasIDs(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta);
			if (jsonMemoryNode != null)
			{
				string text = jsonMemoryNode.FindData("AparienciaFisica")?.ToString();
				string text2 = jsonMemoryNode.FindData("Personalidad")?.ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					jsonMemoryNode.RemoverData(text);
				}
				if (!string.IsNullOrWhiteSpace(text2))
				{
					jsonMemoryNode.RemoverData(text2);
				}
			}
		}

		public static bool Existe(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			return GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta) != null;
		}

		public static bool ContieneNPC_ID(string PiscinaID, string sujetoID)
		{
			if (string.IsNullOrEmpty(sujetoID))
			{
				return false;
			}
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			return GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta)?.data.ContainsKey(sujetoID) ?? false;
		}

		public static int LeerNPCsIDsCount(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			return GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta)?.data.Count ?? 0;
		}

		public static void LeerNPCsIDs(string PiscinaID, IList<string> sujetosIDsResultado)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> datum in jsonMemoryNode.data)
			{
				sujetosIDsResultado.Add(datum.Key);
			}
		}

		public static void EscribirNPCsIDs(IMemoria memoria, string PiscinaID, IReadOnlyList<ISujetoIdentificableNpc> sujetos)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = memoria.EscribirDeep(nodeRuta);
			foreach (ISujetoIdentificableNpc sujeto in sujetos)
			{
				string text = sujeto.NpcID.ToString();
				jsonMemoryNode.AddData(text, "NPC_ID");
				SetNPCReferenceToPool(PiscinaID, text);
			}
		}

		public static void BorrarTodasLasIDsDeNPCs(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			RemoveNPCsReferenceToPool(PiscinaID);
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			GlobalSingletonV2<MemoriaJson>.instance.RemoverDeep(nodeRuta);
		}

		public static void QuitarNPCsIDs(string PiscinaID, IReadOnlyList<ISujetoIdentificableNpc> sujetos)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta);
			if (jsonMemoryNode != null)
			{
				for (int i = 0; i < sujetos.Count; i++)
				{
					string text = sujetos[i].NpcID.ToString();
					RemoveNPCReferenceToPool(PiscinaID, text);
					jsonMemoryNode.RemoverData(text);
				}
			}
		}

		public static void QuitarNPCsIDs(string PiscinaID, string npcID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/NPC/" + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta);
			if (jsonMemoryNode != null)
			{
				RemoveNPCReferenceToPool(PiscinaID, npcID);
				jsonMemoryNode.RemoverData(npcID);
			}
		}

		public static void LeerNPCs(string PiscinaID, IList<ISujetoIdentificableNpc> resultado, int maxCount = int.MaxValue)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				LeerNPCsIDs(PiscinaID, m_temp);
				foreach (string item in m_temp)
				{
					ISujetoIdentificableNpc sujetoIdentificableNpc = MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, item);
					if (sujetoIdentificableNpc == null)
					{
						Debug.LogWarning("Nose pudo leer Npc " + item + ". no existen datos");
						continue;
					}
					resultado.Add(sujetoIdentificableNpc);
					if (resultado.Count < maxCount)
					{
						continue;
					}
					break;
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static IList<ISujetoIdentificableNpc> LeerNPCs(string PiscinaID, int maxCount = int.MaxValue)
		{
			List<ISujetoIdentificableNpc> list = new List<ISujetoIdentificableNpc>();
			LeerNPCs(PiscinaID, list, maxCount);
			return list;
		}

		public static void EscribirNPCs(IMemoria memoria, string PiscinaID, IReadOnlyList<ISujetoIdentificableNpc> sujetos)
		{
			foreach (ISujetoIdentificableNpc sujeto in sujetos)
			{
				MemoriaDeSujetosNpcFemenina.EscribirNpcEnMemoria(memoria, sujeto);
				SetNPCReferenceToPool(PiscinaID, sujeto.NpcID.ToString());
			}
		}

		public static void BorrarNPCs(string PiscinaID, bool forzar)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				LeerNPCsIDs(PiscinaID, m_temp);
				foreach (string item in m_temp)
				{
					RemoveNPCReferenceToPool(PiscinaID, item);
					MemoriaDeSujetosNpcFemenina.BorrarNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, item, forzar);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static void SetNPCsReferenceToPool(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				LeerNPCsIDs(PiscinaID, m_temp);
				foreach (string item in m_temp)
				{
					SetNPCReferenceToPool(PiscinaID, item);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static void SetNPCReferenceToPool(string PiscinaID, string npcID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			MemoriaDeSujetosNpcFemenina.SetNpcReferencia(GlobalSingletonV2<MemoriaJson>.instance, npcID, "InPool", PiscinaID);
		}

		public static void RemoveNPCsReferenceToPool(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				LeerNPCsIDs(PiscinaID, m_temp);
				foreach (string item in m_temp)
				{
					RemoveNPCReferenceToPool(PiscinaID, item);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static void RemoveNPCReferenceToPool(string PiscinaID, string npcID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string npcReferencia = MemoriaDeSujetosNpcFemenina.GetNpcReferencia(GlobalSingletonV2<MemoriaJson>.instance, npcID, "InPool");
			if (npcReferencia != null)
			{
				if (PiscinaID == npcReferencia)
				{
					MemoriaDeSujetosNpcFemenina.DeleteNpcReferencia(GlobalSingletonV2<MemoriaJson>.instance, npcID, "InPool");
				}
				else
				{
					Debug.LogError("No se pudo borrar sujeto: " + npcID + " de piscina: " + PiscinaID);
				}
			}
		}

		public void Init()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_piscina = GetComponent<IPiscinaManagerDeSujetosBase<ISujetoIdentificableNpc>>();
			if (m_piscina == null)
			{
				throw new ArgumentNullException("m_piscina", "m_piscina null reference.");
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public bool Contiene(string npcID)
		{
			return ContieneNPC_ID(m_piscina.ID, npcID);
		}

		public List<ISujetoIdentificableNpc> LeerSujetosEnMemoria(int maxCount = int.MaxValue)
		{
			return LeerNPCs(m_piscina.ID, maxCount) as List<ISujetoIdentificableNpc>;
		}

		public void LeerSujetosEnMemoria(IList<ISujetoIdentificableNpc> resultado, int maxCount = int.MaxValue)
		{
			LeerNPCs(m_piscina.ID, resultado, maxCount);
		}

		public bool EscribirAMemoria()
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				m_piscina.ObtenerTodosLosSujetos(m_sujetosTemp);
				EscribirNPCs(GlobalSingletonV2<MemoriaJson>.instance, m_piscina.ID, m_sujetosTemp);
				EscribirNPCsIDs(GlobalSingletonV2<MemoriaJson>.instance, m_piscina.ID, m_sujetosTemp);
				BorrarNivel(m_piscina.ID);
				if (m_piscina is IPiscinaManagerNivelable)
				{
					AddNivel(m_piscina.ID, Mathf.FloorToInt(((IPiscinaManagerNivelable)m_piscina).nivel));
				}
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
			finally
			{
				m_sujetosTemp.Clear();
			}
		}

		public void BorrarMemoria(bool borrarSujetosMemoria)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				if (borrarSujetosMemoria)
				{
					BorrarNPCs(m_piscina.ID, forzar: false);
				}
				BorrarTodasLasIDsDeNPCs(m_piscina.ID);
				BorrarNivel(m_piscina.ID);
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void QuitarDeMemoriaDePiscina(string npcID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			QuitarNPCsIDs(m_piscina.ID, npcID);
		}

		public void QuitarDeMemoriaDePiscina(IReadOnlyList<ISujetoIdentificableNpc> sujetos)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			QuitarNPCsIDs(m_piscina.ID, sujetos);
		}

		public void PonerEnMemoriaDePiscina(ISujetoIdentificableNpc sujeto)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				m_sujetosTemp.Add(sujeto);
				EscribirNPCsIDs(GlobalSingletonV2<MemoriaJson>.instance, m_piscina.ID, m_sujetosTemp);
			}
			finally
			{
				m_sujetosTemp.Clear();
			}
		}

		public ISujetoIdentificableNpc LeerSujetoEnMemoria(Guid ID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return LeerSujetoEnMemoria(ID.ToString());
		}

		public ISujetoIdentificableNpc LeerSujetoEnMemoria(string ID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			if (ContieneNPC_ID(m_piscina.ID, ID))
			{
				return MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, ID.ToString());
			}
			return null;
		}

		public void LeerSujetoIDsEnMemoria(IList<string> resultado)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			LeerNPCsIDs(m_piscina.ID, resultado);
		}

		public void AddNivel(int adding)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			AddNivel(m_piscina.ID, adding);
		}

		public int GetNivel(int defaultValue)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			return GetNivel(m_piscina.ID, defaultValue);
		}
	}
}
