using System.Collections.Generic;

namespace Assets.Base.Genetica.Runtime.NPCs.Abstracts.Interfaces
{
	public interface IProductorDeConjuntos
	{
		IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntosParaApariencia { get; }

		IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntosParaPersonalidad { get; }
	}
}
