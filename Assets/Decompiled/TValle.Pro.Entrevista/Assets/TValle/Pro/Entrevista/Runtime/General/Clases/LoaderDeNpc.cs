using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.Clases
{
	public class LoaderDeNpc
	{
		public static void SaveToMemory(IMemoria memory, ICharacter character)
		{
			if (character is ICharacterGuardableToMemory characterGuardableToMemory)
			{
				characterGuardableToMemory.DoSaveToMemory(memory);
			}
			else
			{
				Debug.LogError("cant save memory from brain, no character was found");
			}
		}
	}
}
