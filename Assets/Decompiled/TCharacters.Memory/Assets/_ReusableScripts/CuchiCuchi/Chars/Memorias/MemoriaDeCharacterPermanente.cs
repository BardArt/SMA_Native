using System;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Memorias
{
	[Obsolete("", true)]
	[MemoriaRelatedBehaviour]
	public class MemoriaDeCharacterPermanente : MemoriaDeCharacterEstimulable
	{
		public override bool permanente => true;
	}
}
