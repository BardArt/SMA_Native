using System.Collections.Generic;

namespace Assets
{
	public interface ICharacterConversador
	{
		IReadOnlyList<ICharacterPuedeConversar> puedeConversarDelegados { get; }

		bool puedeConversar { get; }

		bool estaConversando { get; }

		bool TryConversarCon(string title, ICharacterUnico conversant);

		bool TrySerConversarzado(string title, ICharacterUnico actor);

		void UpdateDelegados();
	}
}
