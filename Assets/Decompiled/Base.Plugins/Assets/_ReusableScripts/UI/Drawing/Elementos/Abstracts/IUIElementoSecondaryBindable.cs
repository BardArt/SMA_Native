using System;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IUIElementoSecondaryBindable
	{
		bool isSecondaryBinded { get; }

		Type secondaryModelType { get; }

		string secondaryModelName { get; }

		int secondaryModelIndex { get; }

		Func<object> secondaryModeloValueGetter { get; }

		void SecondaryBind(string ModeloName, Type ModeloType, int Index, Func<object> ModeloValueGetter);
	}
}
