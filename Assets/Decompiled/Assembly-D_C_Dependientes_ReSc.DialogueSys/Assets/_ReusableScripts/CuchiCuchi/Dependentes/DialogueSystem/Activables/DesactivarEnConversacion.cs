using Assets._ReusableScripts.Miscellaneous.Activables;
using PixelCrushers.DialogueSystem;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Activables
{
	public class DesactivarEnConversacion : ActivarEn
	{
		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			invertir = true;
		}

		protected override bool PuedeActivar()
		{
			return DialogueManager.IsConversationActive;
		}
	}
}
