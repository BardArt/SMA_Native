using System;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.AnimCollection
{
	[Obsolete("", true)]
	public abstract class EvaluadorDeAnimacionBase : AplicableScriptable
	{
		public abstract float Score(AnimacionEvaluableItemBase item, Character character);
	}
}
