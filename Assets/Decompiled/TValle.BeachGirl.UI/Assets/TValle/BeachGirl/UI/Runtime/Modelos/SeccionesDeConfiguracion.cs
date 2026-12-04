using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	public class SeccionesDeConfiguracion
	{
		public enum Sections
		{
			graphics = 0,
			inputs = 1,
			audio = 2,
			gameplay = 3,
			guide = 9,
			support = 4,
			troubleshooting = 5,
			cheats = 7,
			mainMenu = 8,
			exit = 6,
			keyboardMouse = 10
		}

		public event Action<SeccionesDeConfiguracion, Sections> opccionClicked;

		[ClickableLabel]
		[Label("Graphics", "US")]
		public void Graphics()
		{
			this.opccionClicked?.Invoke(this, Sections.graphics);
		}

		[ClickableLabel]
		[Label("Inputs", "US")]
		public void Inputs()
		{
			this.opccionClicked?.Invoke(this, Sections.inputs);
		}

		[ClickableLabel]
		[Label("Keyboard & Mouse", "US")]
		public void KeyboardMouse()
		{
			this.opccionClicked?.Invoke(this, Sections.keyboardMouse);
		}

		[ClickableLabel]
		[Label("Audio", "US")]
		public void Audio()
		{
			this.opccionClicked?.Invoke(this, Sections.audio);
		}

		[ClickableLabel]
		[Label("Gameplay", "US")]
		public void Gameplay()
		{
			this.opccionClicked?.Invoke(this, Sections.gameplay);
		}

		[ClickableLabel]
		[Label("How to play", "US")]
		public void Gudie()
		{
			this.opccionClicked?.Invoke(this, Sections.guide);
		}

		[ClickableLabel]
		[Label("Support", "US")]
		public void Support()
		{
			this.opccionClicked?.Invoke(this, Sections.support);
		}

		[ClickableLabel]
		[Label("Troubleshooting", "US")]
		public void Troubleshooting()
		{
			this.opccionClicked?.Invoke(this, Sections.troubleshooting);
		}

		[ClickableLabel]
		[Label("Cheats", "US")]
		public void Cheats()
		{
			this.opccionClicked?.Invoke(this, Sections.cheats);
		}

		[ConfirmablePregunta("Are you sure you want to leave?", "US")]
		[AccionName("Go Back To Main Menu")]
		[ClickableLabel(confirmar = true)]
		[Label("Main Menu", "US")]
		public void GoBack()
		{
			this.opccionClicked?.Invoke(this, Sections.mainMenu);
		}

		[ConfirmablePregunta("Are you sure you want to leave?", "US")]
		[AccionName("Salir De Juego")]
		[ClickableLabel(confirmar = true)]
		[Label("Exit", "US")]
		public void Exit()
		{
			this.opccionClicked?.Invoke(this, Sections.exit);
		}
	}
}
