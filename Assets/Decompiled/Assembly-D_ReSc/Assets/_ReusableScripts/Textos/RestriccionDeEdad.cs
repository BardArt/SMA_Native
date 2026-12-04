using System;

namespace Assets._ReusableScripts.Textos
{
	[Flags]
	public enum RestriccionDeEdad
	{
		None = 0,
		pelados = 1,
		adolecentes = 2,
		adultos = 4
	}
}
