using System;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Memorias
{
	[Obsolete("", true)]
	[MemoriaRelatedBehaviour]
	public class MemoriaDeCharacterTemporal : MemoriaDeCharacterEstimulable
	{
		public override bool permanente => false;
	}
}
