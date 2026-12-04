using System;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	[Obsolete("", true)]
	public interface IUIElementoConValorDeLectura : IUIElemento
	{
		void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem);

		object GetValor();
	}
}
