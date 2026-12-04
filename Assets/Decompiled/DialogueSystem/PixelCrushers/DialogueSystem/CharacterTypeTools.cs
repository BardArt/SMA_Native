namespace PixelCrushers.DialogueSystem
{
	public static class CharacterTypeTools
	{
		public static CharacterType OtherType(CharacterType characterType)
		{
			return (characterType == CharacterType.PC) ? CharacterType.NPC : CharacterType.PC;
		}
	}
}
