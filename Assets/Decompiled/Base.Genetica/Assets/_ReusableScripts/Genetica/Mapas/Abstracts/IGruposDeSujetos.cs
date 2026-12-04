using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public interface IGruposDeSujetos
	{
		IGrupoDeSujetos this[ISujeto sujeto] { get; }

		IReadOnlyCollection<IGrupoDeSujetos> grupos { get; }

		int Count { get; }

		bool Contains(ISujeto other);
	}
}
