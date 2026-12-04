using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public interface IGrupoDeSujetos
	{
		ISujeto main { get; }

		IReadOnlyCollection<ISujeto> gemelos { get; }

		bool Contains(ISujeto other);
	}
}
