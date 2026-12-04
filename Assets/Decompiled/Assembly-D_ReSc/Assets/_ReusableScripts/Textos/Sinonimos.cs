using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.Textos
{
	[Serializable]
	public sealed class Sinonimos : SinonimosBase
	{
		public List<PalabraConSexo> GetItemsOriginales()
		{
			return m_items;
		}
	}
}
