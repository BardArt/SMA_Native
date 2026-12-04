using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts
{
	public interface IModeloBindableOnUIPanel
	{
		IUIPanel panel { get; }

		void Bindig();

		void Binded(IUIPanel to);

		void Clearing();

		void Cleared();
	}
}
