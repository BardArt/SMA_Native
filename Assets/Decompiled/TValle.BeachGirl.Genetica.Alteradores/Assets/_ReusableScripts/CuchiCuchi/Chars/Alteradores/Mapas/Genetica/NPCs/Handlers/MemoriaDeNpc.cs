using System;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers
{
	[MemoriaFunctions]
	public static class MemoriaDeNpc
	{
		public const float fatigueToAffect = 10f;

		public const float fatigueToAffectMod = 0.1f;

		public static float GetApplyableFatigueMod(IMemoria memoria, string npcID, float inPow)
		{
			float value = Mathf.Clamp(GetFatigue(GlobalSingletonV2<MemoriaJson>.instance, npcID, 0f), 0f, 100f) / 100f;
			return Mathf.InverseLerp(0.1f, 1f, value).InPow(inPow);
		}

		public static float GetFatigue(IMemoria memoria, string npcID, float defaultValue)
		{
			string nodeRuta = "root/NPC/" + npcID;
			return Mathf.Clamp(memoria.LeerDeep(nodeRuta, crear: true).FindDataFloat("Fatigue", defaultValue), 0f, 100f);
		}

		public static float AddFatigue(IMemoria memoria, string npcID, float fatigue)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode node = memoria.LeerDeep(nodeRuta, crear: true);
			float num = Mathf.Clamp(Mathf.Clamp(node.FindDataFloat("Fatigue", 0f), 0f, 100f) + fatigue, 0f, 100f);
			node.AddData("Fatigue", num);
			return num;
		}

		public static void SetFatigue(IMemoria memoria, string npcID, float fatigue)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode node = memoria.LeerDeep(nodeRuta, crear: true);
			fatigue = Mathf.Clamp(fatigue, 0f, 100f);
			node.AddData("Fatigue", fatigue);
		}

		public static void SetNombres(IMemoria memoria, string npcID, string nombre, string apellido)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta, crear: true);
			jsonMemoryNode.AddData("Nombre", nombre);
			jsonMemoryNode.AddData("Apellido", apellido);
		}

		public static bool TryGetNombres(IMemoria memoria, string npcID, out string nombre, out string apellido, out string nombreCompleto)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				nombre = string.Empty;
				apellido = string.Empty;
				nombreCompleto = string.Empty;
				return false;
			}
			nombre = jsonMemoryNode.FindData("Nombre")?.ToString();
			apellido = jsonMemoryNode.FindData("Apellido")?.ToString();
			nombre = nombre ?? string.Empty;
			apellido = apellido ?? string.Empty;
			nombreCompleto = nombre.FirstLetterOrDefaultToToUpperCase() + " " + apellido.FirstLetterOrDefaultToToUpperCase();
			return true;
		}

		public static void GetNombres(IMemoria memoria, string npcID, out string nombre, out string apellido, out string nombreCompleto)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memoria.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				throw new InvalidOperationException("no existe npc de id" + npcID);
			}
			nombre = jsonMemoryNode.FindData("Nombre")?.ToString();
			apellido = jsonMemoryNode.FindData("Apellido")?.ToString();
			nombre = nombre ?? string.Empty;
			apellido = apellido ?? string.Empty;
			nombreCompleto = nombre.FirstLetterOrDefaultToToUpperCase() + " " + apellido.FirstLetterOrDefaultToToUpperCase();
		}
	}
}
