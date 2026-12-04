using System.Collections.Generic;

namespace Assets.TValle.Tools.Runtime.Clothing
{
	public interface ITValleOutfit
	{
		string name { get; }

		IReadOnlyList<ITVallePiecesOfClothing> pieces { get; }
	}
}
