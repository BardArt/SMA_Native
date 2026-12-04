using System;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoConValorSoloEscritura : IUIElemento
	{
		void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem);

		void SetValor(object valor, bool silenced);
	}
}
