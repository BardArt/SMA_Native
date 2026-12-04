using System.Collections.Generic;

namespace Assets.Base.Genetica.Runtime.NPCs
{
	public interface ICharacterAutoRateable
	{
		object DoAutoRating(out IReadOnlyDictionary<string, float> aparienciaRatingResult, out IReadOnlyDictionary<string, float> personalidadRatingResult);

		void DoAutoRating();
	}
}
