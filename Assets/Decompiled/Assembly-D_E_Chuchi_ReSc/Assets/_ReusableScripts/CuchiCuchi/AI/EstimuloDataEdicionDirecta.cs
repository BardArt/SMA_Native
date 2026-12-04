using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Obsolete]
	internal interface EstimuloDataEdicionDirecta
	{
		float estimulo { get; set; }

		EstimuloTipo tipo { get; set; }
	}
}
