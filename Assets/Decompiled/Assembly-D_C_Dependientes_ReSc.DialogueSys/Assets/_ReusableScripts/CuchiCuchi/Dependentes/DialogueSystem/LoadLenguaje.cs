using PixelCrushers.DialogueSystem;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public sealed class LoadLenguaje : AplicableBehaviour
	{
		private string m_current;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			LoadL();
		}

		private void LoadL()
		{
			m_current = (Localization.Language = (DialogueManager.DisplaySettings.localizationSettings.language = "US"));
			DialogueManager.DisplaySettings.localizationSettings.useSystemLanguage = false;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Editor Update",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			LoadL();
		}
	}
}
