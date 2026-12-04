using System;

namespace Assets
{
	public interface ICharacterHablador
	{
		[Obsolete("", true)]
		ICharacterPuedeHablar puedeHablarModificador { get; }

		bool puedeBalcusear { get; }

		bool puedeHablarConClaridad { get; }

		bool estaHablando { get; }

		bool Hablar(string texto);
	}
}
