using System;

namespace Assets._ReusableScripts.Genetica
{
	public interface ISujetoNivel
	{
		int nivel { get; set; }

		[Obsolete]
		void SubirNivel();
	}
}
