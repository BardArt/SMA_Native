using System;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnHoleWearingMotionArg : ByInteraccionEnScenaArg<BuffOnHoleWearingMotionArg, BuffOnHoleWearingMotion>
	{
		public bool permanent => buffOn.infinite;
	}
}
