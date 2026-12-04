using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Obsolete("", true)]
	[Panel(height = 650)]
	[Modelo]
	[Label("Agency Hub", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	public class EntrevistaComenzarModelo
	{
		public event Action<EntrevistaComenzarModelo> clicked;

		public event Action<EntrevistaComenzarModelo> onSaving;

		public event Action onCheckAgencyInfo;

		[Label("Start interviewing now", "US")]
		[Descripcion("-Bring a female into office.", "US")]
		[Descripcion("-Rate her qualities to improve upcoming females.", "US")]
		[Descripcion("-Earns commissions by contacting her with some other \"modeling\" agency.", "US")]
		[AccionName("StartInterviewing")]
		[ClickableLabelDescriptable(confirmar = false)]
		[ConfirmablePregunta("Do you really want to start interviewing?", "US")]
		public void StartWorking()
		{
			this.clicked?.Invoke(this);
		}

		[Label("Save", "US")]
		[Descripcion("-Save your game progress.", "US")]
		[AccionName("AccionSave")]
		[ClickableLabelDescriptable(confirmar = false)]
		[ConfirmablePregunta("Do you really want to Save?", "US")]
		public void Save()
		{
			this.onSaving?.Invoke(this);
		}

		[Separador]
		[Label("Agency Info", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		[Descripcion("Check out the responses from other agencies to the models you sent them.", "US")]
		[Descripcion("See if any other agencies are interested in collaborating with yours.", "US")]
		public void CheckEmail()
		{
			this.onCheckAgencyInfo?.Invoke();
		}

		[Separador]
		[Label("Auto Rating", "US")]
		[Descripcion("-Assign your profiles to groups. There are a total of ten groups available, which will be unlocked as you progress through the game.", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void OpenProfilesDeGrupos()
		{
		}

		[Label("Profile Editor", "US")]
		[Descripcion("-After you've created your interpretation profiles, you'll be able to assign them to groups. You can enable automated ratings for models in that group by doing so.", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void OpenProfileEditor()
		{
		}
	}
}
