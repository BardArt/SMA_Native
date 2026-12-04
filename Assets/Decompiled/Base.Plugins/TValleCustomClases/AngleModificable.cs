using System;

namespace TValleCustomClases
{
	[Serializable]
	public class AngleModificable : RealAngleModificable
	{
		public new const float MinValue = 0f;

		public override float minValue => 0f;
	}
}
