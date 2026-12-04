using System;

namespace Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts
{
	[Serializable]
	[Obsolete("usar la version para THS")]
	public abstract class OpcionesDeDonaCurrentClicked<TEnum> where TEnum : struct
	{
		public string text;

		public int index;

		public TEnum enumerable;
	}
}
