using System;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnHoleWearingBottomArg : ByInteraccionEnScenaArg<BuffOnHoleWearingBottomArg, BuffOnHoleWearingBottom>
	{
		public bool permanent => buffOn.infinite;
	}
}
