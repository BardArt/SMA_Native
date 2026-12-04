using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Miscellaneous.Activables;

namespace Assets._ReusableScripts.UI
{
	public class DesactivarEnConfigPanel : ActivarEn
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			invertir = true;
		}

		protected override bool PuedeActivar()
		{
			if (Singleton<ConfigPanel>.IsInScene)
			{
				return Singleton<ConfigPanel>.instance.isShowing;
			}
			return false;
		}
	}
}
