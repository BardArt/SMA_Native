using Assets._ReusableScripts.Miscellaneous.Activables;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	public class DesactivarEnDonaDeInteraccion : ActivarEn
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			invertir = true;
		}

		protected override bool PuedeActivar()
		{
			if (DonaDeInteraccion.main != null)
			{
				return DonaDeInteraccion.main.isDrawing;
			}
			return false;
		}
	}
}
