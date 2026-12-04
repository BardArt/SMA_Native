using System;

namespace Assets.TValle.IU.Runtime.Modales.Abstracts
{
	public interface IModalWindow
	{
		bool isShowing { get; }

		event Action<IModalWindow> showingStateChanged;
	}
}
