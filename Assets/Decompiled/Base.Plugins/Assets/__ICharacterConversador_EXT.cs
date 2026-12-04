namespace Assets
{
	public static class __ICharacterConversador_EXT
	{
		public static bool TryConversarCon(this ICharacter character, ICharacter conversant, string title)
		{
			ICharacterConversador componentEnRoot = character.GetComponentEnRoot<ICharacterConversador>();
			if (componentEnRoot == null)
			{
				return false;
			}
			ICharacterUnico componentEnRoot2 = conversant.GetComponentEnRoot<ICharacterUnico>();
			if (componentEnRoot2 == null)
			{
				return false;
			}
			return componentEnRoot.TryConversarCon(title, componentEnRoot2);
		}

		public static bool TrySerConversarzado(this ICharacter character, ICharacter actor, string title)
		{
			ICharacterConversador componentEnRoot = character.GetComponentEnRoot<ICharacterConversador>();
			if (componentEnRoot == null)
			{
				return false;
			}
			ICharacterUnico componentEnRoot2 = actor.GetComponentEnRoot<ICharacterUnico>();
			if (componentEnRoot2 == null)
			{
				return false;
			}
			return componentEnRoot.TrySerConversarzado(title, componentEnRoot2);
		}
	}
}
