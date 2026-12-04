using System;

namespace Assets._ReusableScripts.UI.Drawing
{
	public sealed class CerrableAttribute : Attribute
	{
		public enum Accion
		{
			destruir,
			ocultar
		}

		public Accion accion { get; set; }
	}
}
