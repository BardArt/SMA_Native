using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Memorias
{
	[MemoriaRelatedBehaviour]
	public abstract class MemoriaDeCharacterGeneral : MemoriaDeCharacterBase
	{
		public static string selfMemKeyNameOfMemoriaDeCharacterGeneral;

		public sealed override string selfMemKeyName => selfMemKeyNameOfMemoriaDeCharacterGeneral;

		protected override void OnLoadMemory(JsonMemoryNode fromMemory)
		{
			CleanMemory();
		}

		protected override void OnSavingMemory(JsonMemoryNode toMemory)
		{
		}

		protected virtual void CleanMemory()
		{
			if (!permanente)
			{
				return;
			}
			IJsonMemoryNodeReadOnly jsonMemoryNodeReadOnly = (IJsonMemoryNodeReadOnly)base.memoriaReadOnly.FindChildReadOnly("Conocidos");
			if (jsonMemoryNodeReadOnly != null)
			{
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, string> datum in jsonMemoryNodeReadOnly.data)
				{
					if (!MemoriaDeCharacterBase.PersonajeExisteAndLog(base.memoriaReadOnly.memory, jsonMemoryNodeReadOnly.nodeID, datum.Key))
					{
						list.Add(datum.Key);
					}
				}
				foreach (string item in list)
				{
					jsonMemoryNodeReadOnly.RemoverData(item);
				}
			}
			IMemoryNodeReadOnly<string, string> memoryNodeReadOnly = base.memoriaReadOnly.FindChildReadOnly("Saludado");
			if (memoryNodeReadOnly == null)
			{
				return;
			}
			List<string> list2 = new List<string>();
			foreach (IJsonMemoryNodeReadOnly item2 in memoryNodeReadOnly.childrenReadOnly)
			{
				foreach (KeyValuePair<string, string> datum2 in item2.data)
				{
					if (!MemoriaDeCharacterBase.PersonajeExisteAndLog(base.memoriaReadOnly.memory, memoryNodeReadOnly.nodeID + "/" + item2.nodeID, datum2.Key))
					{
						list2.Add(datum2.Key);
					}
				}
				foreach (string item3 in list2)
				{
					item2.RemoverData(item3);
				}
				list2.Clear();
			}
		}

		public bool ConoceACurrentMainCharacter()
		{
			Character current = MainChar.current;
			if (current == null)
			{
				return false;
			}
			IMemoryNodeReadOnly<string, string> memoryNodeReadOnly = base.memoriaReadOnly.FindChildReadOnly("Conocidos");
			if (memoryNodeReadOnly == null)
			{
				return false;
			}
			return memoryNodeReadOnly.FindData(current.ID_Unico.ToString()) != null;
		}

		public void RegistrarCurrentMainCharacterComoConocido()
		{
			Character current = MainChar.current;
			if (!(current == null))
			{
				MemoriaDeCharacterBase.RegistrarDeep(this, "Conocidos", current.ID_Unico.ToString(), string.Empty);
			}
		}

		public bool InitialOutfitWasLoaded()
		{
			return base.memoriaReadOnly.FindDataBool("iniOutLoaded", defaultValue: false);
		}

		public void RegistrarInitialOutfitWasLoaded()
		{
			base.memoriaReadOnly.AddData("iniOutLoaded", data: true);
		}

		public bool SaludoACurrentMainCharacter(DateTime date)
		{
			Character current = MainChar.current;
			if (current == null)
			{
				return false;
			}
			IMemoryNodeReadOnly<string, string> memoryNodeReadOnly = base.memoriaReadOnly.FindChildReadOnly("Saludado");
			if (memoryNodeReadOnly == null)
			{
				return false;
			}
			IMemoryNodeReadOnly<string, string> memoryNodeReadOnly2 = memoryNodeReadOnly.FindChildReadOnly(date.ToString("yyyy M dd HH"));
			if (memoryNodeReadOnly2 == null)
			{
				return false;
			}
			return memoryNodeReadOnly2.FindData(current.ID_Unico.ToString()) != null;
		}

		public void RegistrarCurrentMainCharacterComoSaludado(DateTime date)
		{
			Character current = MainChar.current;
			if (!(current == null))
			{
				MemoriaDeCharacterBase.RegistrarDeep(this, "Saludado/" + date.ToString("yyyy M dd HH"), current.ID_Unico.ToString(), string.Empty);
			}
		}
	}
}
