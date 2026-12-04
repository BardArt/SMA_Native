using System;

namespace Assets._ReusableScripts.NPCs
{
	public interface INpcIdentificable : INpc
	{
		Guid NpcID { get; set; }
	}
}
