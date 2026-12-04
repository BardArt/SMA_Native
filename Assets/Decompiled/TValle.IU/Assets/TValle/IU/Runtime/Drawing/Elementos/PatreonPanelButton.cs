using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class PatreonPanelButton : BotonElementBase
	{
		protected override void OnElementoClicked()
		{
			CallEvents();
		}
	}
}
