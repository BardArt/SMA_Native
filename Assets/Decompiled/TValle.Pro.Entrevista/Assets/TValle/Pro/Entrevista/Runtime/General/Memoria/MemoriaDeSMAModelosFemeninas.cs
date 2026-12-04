using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets.TValle.Tools.Runtime.Memory;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.Memoria
{
	[MemoriaFunctions]
	public static class MemoriaDeSMAModelosFemeninas
	{
		public static void RegistrarHabloSobreTipoDeModelaje(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			memoria.EscribirDeep(nodeRuta).AddData("TalkedAboutModeling", data: true);
		}

		public static void RegistrarAceptoFotografias(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			memoria.EscribirDeep(nodeRuta).AddData("ModelingPics", data: true);
		}

		public static void RegistrarAceptoModelar(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			memoria.EscribirDeep(nodeRuta).AddData("ModelingPoses", data: true);
		}

		public static void RegistrarAceptoLingerie(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			memoria.EscribirDeep(nodeRuta).AddData("ModelingUndress", data: true);
		}

		public static void RegistrarAceptoErotico(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			memoria.EscribirDeep(nodeRuta).AddData("ModelingEro", data: true);
		}

		public static bool HabloSobreTipoDeModelaje(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			return memoria.LeerDeep(nodeRuta)?.FindDataBool("TalkedAboutModeling", defaultValue: false) ?? false;
		}

		public static bool AceptoFotografias(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			return memoria.LeerDeep(nodeRuta)?.FindDataBool("ModelingPics", defaultValue: false) ?? false;
		}

		public static bool AceptoModelar(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			return memoria.LeerDeep(nodeRuta)?.FindDataBool("ModelingPoses", defaultValue: false) ?? false;
		}

		public static bool AceptoLingerie(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			return memoria.LeerDeep(nodeRuta)?.FindDataBool("ModelingUndress", defaultValue: false) ?? false;
		}

		public static bool AceptoErotico(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID + "/Memorias";
			return memoria.LeerDeep(nodeRuta)?.FindDataBool("ModelingEro", defaultValue: false) ?? false;
		}

		public static void GetJobIntereses(IMemoria memoria, string npcID, out float nonSexual, out float softCore, out float hardcore)
		{
			nonSexual = 0f;
			softCore = 0f;
			hardcore = 0f;
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode != null)
			{
				string text = jsonMemoryNode.FindData("Personalidad")?.ToString();
				string nodeRuta2 = "root/Personalidad/" + text;
				IJsonMemoryNode memPer = memoria.LeerDeep(nodeRuta2);
				string alterName = AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorTratoDeClientes];
				string alterName2 = AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorTratoEspecialDeClientes];
				string alterName3 = AlteracionesDeTraitsDePersonalidad.nombresDeAlteradoresDeTraitHumanoTodos[TraitHumano.gustoPorTratoExplicitoDeClientes];
				HumanTraitScore nonSexualScoreEnum = GetTraitScore(GetTraitMod(alterName, memPer));
				HumanTraitScore softCoreScoreEnum = GetTraitScore(GetTraitMod(alterName2, memPer));
				HumanTraitScore hardcoreScoreEnum = GetTraitScore(GetTraitMod(alterName3, memPer));
				Personalidad.GetPreferredTreatmentForClientsWeights(nonSexualScoreEnum, softCoreScoreEnum, hardcoreScoreEnum, out nonSexual, out softCore, out hardcore);
			}
			static float GetTraitMod(string id, IJsonMemoryNode MemPer)
			{
				IJsonMemoryNode jsonMemoryNode2 = (IJsonMemoryNode)MemPer.FindChild(id);
				if (jsonMemoryNode2 == null)
				{
					return 0f;
				}
				if (!((ISerializedDataContainer)jsonMemoryNode2).TryFindDataArrayEmpty<float>("Mods", out float[] value))
				{
					return 0f;
				}
				return value.FirstOrDefault();
			}
			static HumanTraitScore GetTraitScore(float mod)
			{
				int num = AlteracionesDeTraitsDePersonalidad.ModToIndex(mod);
				if (Enum.IsDefined(typeof(HumanTraitScore), num))
				{
					return (HumanTraitScore)num;
				}
				Debug.LogError("no se pudo convertir index a enum de HumanTraitScore");
				return HumanTraitScore.normal;
			}
		}

		public static DateTime TryGetJobLastDate(string npcID, string jobID, DateTime defaultValue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return defaultValue;
			}
			string text = AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).FindData("Date", string.Empty);
			if (string.IsNullOrWhiteSpace(text))
			{
				return defaultValue;
			}
			UDateTime uDateTime = text;
			if (UDateTime.IsCorrupted(uDateTime))
			{
				return defaultValue;
			}
			return uDateTime;
		}

		public static void SetJobLastDate(string npcID, string jobID, DateTime date)
		{
			if (AsyncSingleton<JobsManager>.IsInScene)
			{
				IContextMemory characterInMemory = AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID);
				UDateTime uDateTime = date;
				characterInMemory.AddData("Date", uDateTime.serialTime);
			}
		}

		public static DateTime TryGetJobLastDate(string jobID, DateTime defaultValue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return defaultValue;
			}
			string text = AsyncSingleton<JobsManager>.instance.GetMemory(jobID).FindData("Date", string.Empty);
			if (string.IsNullOrWhiteSpace(text))
			{
				return defaultValue;
			}
			UDateTime uDateTime = text;
			if (UDateTime.IsCorrupted(uDateTime))
			{
				return defaultValue;
			}
			return uDateTime;
		}

		public static void SetJobLastDate(string jobID, DateTime date)
		{
			if (AsyncSingleton<JobsManager>.IsInScene)
			{
				IContextMemory memory = AsyncSingleton<JobsManager>.instance.GetMemory(jobID);
				UDateTime uDateTime = date;
				memory.AddData("Date", uDateTime.serialTime);
			}
		}

		public static float GetJobFatige(string jobID, float defaultValue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return defaultValue;
			}
			return Mathf.Clamp(AsyncSingleton<JobsManager>.instance.GetMemory(jobID).FindDataFloat("Fatigue", defaultValue), 0f, 100f);
		}

		public static float AddJobFatige(string jobID, float fatigue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return 0f;
			}
			IContextMemory memory = AsyncSingleton<JobsManager>.instance.GetMemory(jobID);
			float num = Mathf.Clamp(Mathf.Clamp(memory.FindDataFloat("Fatigue", 0f), 0f, 100f) + fatigue, 0f, 100f);
			memory.AddData("Fatigue", num);
			return num;
		}

		public static float AddNpcFatigeInJob(string jobID, string npcID, float fatigue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return 0f;
			}
			IContextMemory characterInMemory = AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID);
			float num = Mathf.Clamp(Mathf.Clamp(characterInMemory.FindDataFloat("Fatigue", 0f), 0f, 100f) + fatigue, 0f, 100f);
			characterInMemory.AddData("Fatigue", num);
			return num;
		}

		public static void SetJobFatige(string jobID, float fatigue)
		{
			if (AsyncSingleton<JobsManager>.IsInScene)
			{
				IContextMemory memory = AsyncSingleton<JobsManager>.instance.GetMemory(jobID);
				fatigue = Mathf.Clamp(fatigue, 0f, 100f);
				memory.AddData("Fatigue", fatigue);
			}
		}

		public static void SetNpcFatigeInJob(string jobID, string npcID, float fatigue)
		{
			if (AsyncSingleton<JobsManager>.IsInScene)
			{
				IContextMemory characterInMemory = AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID);
				fatigue = Mathf.Clamp(fatigue, 0f, 100f);
				characterInMemory.AddData("Fatigue", fatigue);
			}
		}

		public static float GetNpcFatigeInJob(string jobID, string npcID, float defaultValue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return 0f;
			}
			return Mathf.Clamp(AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).FindDataFloat("Fatigue", defaultValue), 0f, 100f);
		}

		public static DateTime TryGetJobLastDate(IMemoria memoria, string npcID, DateTime defaultValue)
		{
			string nodeRuta = "root/Hired/" + npcID;
			string text = memoria.LeerDeep(nodeRuta, crear: true).FindData("Date", string.Empty);
			if (string.IsNullOrWhiteSpace(text))
			{
				return defaultValue;
			}
			UDateTime uDateTime = text;
			if (UDateTime.IsCorrupted(uDateTime))
			{
				return defaultValue;
			}
			return uDateTime;
		}

		public static void SetJobLastDate(IMemoria memoria, string npcID, DateTime date)
		{
			string nodeRuta = "root/Hired/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta, crear: true);
			UDateTime uDateTime = date;
			jsonMemoryNode.AddData("Date", uDateTime.serialTime);
		}

		public static float GetNextJobIncome(string npcID, string jobID, float defaultValue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return defaultValue;
			}
			return AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).FindDataFloat("income", defaultValue);
		}

		public static void SetNextJobIncome(string npcID, string jobID, float income)
		{
			if (AsyncSingleton<JobsManager>.IsInScene)
			{
				AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).AddData("income", income);
			}
		}

		public static int TryGetJobLevelAssigned(string npcID, string jobID, int defaultValue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return defaultValue;
			}
			return AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).FindDataInt("lvlAssig", defaultValue);
		}

		public static void SetJobLevelAssigned(string npcID, string jobID, int level)
		{
			if (AsyncSingleton<JobsManager>.IsInScene)
			{
				AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).AddData("lvlAssig", level);
			}
		}

		public static float TryGetJobExp(string npcID, string jobID, float defaultValue)
		{
			if (!AsyncSingleton<JobsManager>.IsInScene)
			{
				return defaultValue;
			}
			return AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).FindDataFloat("Exp", defaultValue);
		}

		public static void SetJobExp(string npcID, string jobID, float exp)
		{
			if (AsyncSingleton<JobsManager>.IsInScene)
			{
				AsyncSingleton<JobsManager>.instance.GetCharacterInMemory(jobID, npcID).AddData("Exp", exp);
			}
		}

		public static void GetModeSalaryAndCommission(IMemoria memoria, string npcID, out float salary, out float commission)
		{
			string nodeRuta = "root/Hired/" + npcID;
			IJsonMemoryNode node = memoria.LeerDeep(nodeRuta, crear: true);
			salary = node.FindDataFloat("Salary", 100f);
			commission = node.FindDataFloat("Commission", 30f);
		}

		public static string GetJobOfFemale(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/Hired/" + npcID;
			return memoria.LeerDeep(nodeRuta, crear: true).FindData("Job");
		}

		public static void SetJobToFemale(IMemoria memoria, string npcID, string jobID)
		{
			string nodeRuta = "root/Hired/" + npcID;
			memoria.LeerDeep(nodeRuta, crear: true).AddData("Job", jobID);
		}

		public static float TryGetModelingExpNotModified(IMemoria memoria, string npcID, float defaultValue)
		{
			string nodeRuta = "root/NPC/" + npcID;
			return memoria.LeerDeep(nodeRuta)?.FindDataFloat("ModelingExp", 0f) ?? defaultValue;
		}

		public static void SetModelingExp(IMemoria memoria, string npcID, float exp)
		{
			string nodeRuta = "root/NPC/" + npcID;
			(memoria.LeerDeep(nodeRuta) ?? throw new InvalidOperationException("no existe npc de id" + npcID)).AddData("ModelingExp", exp);
		}

		public static void ForceWriteNPCAsHired_DEBUG(IMemoria memoria, string npcID, float salario, float comision)
		{
			string nodeRuta = "root/Hired/" + npcID;
			IJsonMemoryNode node = memoria.EscribirDeep(nodeRuta);
			node.AddData("Salary", salario);
			node.AddData("Commission", comision);
		}

		public static bool TryWriteNPCAsHired(IMemoria memoria, string npcID, float salario, float comision)
		{
			if (!MemoriaDeSujetosNpcFemenina.EsValido(memoria, npcID))
			{
				Singleton<ModalWindow>.instance.AcumularErrores("Cant Hire Npc: " + npcID + ", NPC data is not valid");
				Debug.LogError("Cant Hire Npc: " + npcID + ", NPC data is not valid");
				return false;
			}
			string nodeRuta = "root/Hired/" + npcID;
			IJsonMemoryNode node = memoria.EscribirDeep(nodeRuta);
			node.AddData("Salary", salario);
			node.AddData("Commission", comision);
			SetNpcReferencia(memoria, npcID);
			return true;
		}

		public static bool IsNPCHired(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/Hired/";
			return memoria.EscribirDeep(nodeRuta).FindChild(npcID) != null;
		}

		public static void EraseNPCAsHired(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/Hired/" + npcID;
			memoria.RemoverDeep(nodeRuta);
			DeleteNpcReferencia(memoria, npcID);
			MemoriaDeSujetosNpcFemenina.BorrarNpcEnMemoria(memoria, npcID, forzar: false);
		}

		public static void HiredNPCs(IMemoria memoria, List<string> resultIDs)
		{
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep("root/Hired/");
			if (jsonMemoryNode == null)
			{
				return;
			}
			foreach (IMemoryNode<string, string> child in jsonMemoryNode.children)
			{
				resultIDs.Add(child.nodeID);
			}
		}

		public static int HiredNPCCount(IMemoria memoria)
		{
			return memoria.LeerDeep("root/Hired/")?.children.Count ?? 0;
		}

		public static void SetNpcReferencia(IMemoria memoria, string npcID)
		{
			MemoriaDeSujetosNpcFemenina.SetNpcReferencia(memoria, npcID, "IsHired", "ByPlayer");
		}

		public static string GetNpcReferencia(IMemoria memoria, string npcID)
		{
			return MemoriaDeSujetosNpcFemenina.GetNpcReferencia(memoria, npcID, "IsHired");
		}

		public static void DeleteNpcReferencia(IMemoria memoria, string npcID)
		{
			MemoriaDeSujetosNpcFemenina.DeleteNpcReferencia(memoria, npcID, "IsHired");
		}

		public static void GetNombres(IMemoria memoria, string npcID, out string nombre, out string apellido, out string nombreCompleto)
		{
			MemoriaDeSMAGamePlay.GetNombres(memoria, npcID, out nombre, out apellido, out nombreCompleto);
		}

		public static Texture2D GetPortrait(IMemoria memoria, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return null;
			}
			Texture2D result = new Texture2D(2, 2);
			if (!jsonMemoryNode.TryFindDataImage("Portrait", ref result))
			{
				UnityEngine.Object.Destroy(result);
				return null;
			}
			return result;
		}
	}
}
