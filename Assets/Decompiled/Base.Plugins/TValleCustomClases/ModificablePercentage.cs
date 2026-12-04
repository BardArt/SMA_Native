using System;

namespace TValleCustomClases
{
	[Serializable]
	public class ModificablePercentage : RealModificablePercentage
	{
		public new const float MinValue = 0f;

		public override float minValue => 0f;
	}
}
