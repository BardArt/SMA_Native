using System;

namespace Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts
{
	[Serializable]
	public abstract class OpcionesDeDonaCurrentClickedKey<TKey>
	{
		public TKey key;

		public string text;
	}
}
