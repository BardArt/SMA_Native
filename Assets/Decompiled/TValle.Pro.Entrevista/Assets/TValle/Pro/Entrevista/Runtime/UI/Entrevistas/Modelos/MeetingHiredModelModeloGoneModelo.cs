using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Label("Agency Hub", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	[Panel(width = 550, height = 550)]
	[Modelo]
	public class MeetingHiredModelModeloGoneModelo
	{
		public Func<bool> isLastWorkSchedule;

		public event Action onShowPlayerInfo;

		public event Action onRest;

		[Label("My Info", "US")]
		[Descripcion("-Click here to see some information about the Main Hero.", "US")]
		[AccionName("ShowPlayerCurriculum")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void ShowPlayerInfo()
		{
			this.onShowPlayerInfo?.Invoke();
		}

		[Separador(height = 30)]
		[IgnoreIf(method = "IsGoHome")]
		[Label("Rest for a while", "US")]
		[Descripcion("-Take a break until the following work schedule.", "US")]
		[AccionName("StartRestingTillNextDate")]
		[ClickableLabelDescriptable(confirmar = false)]
		[ConfirmablePregunta("Do you really want to rest?", "US")]
		public void OnRest()
		{
			this.onRest?.Invoke();
		}

		[IgnoreIf(method = "IsRest")]
		[Label("Go Home", "US")]
		[Descripcion("-Take a break until the next workday.", "US")]
		[AccionName("AccionGoHome")]
		[ClickableLabelDescriptable(confirmar = false)]
		[ConfirmablePregunta("Do you really want to go Home?", "US")]
		public void GoHome()
		{
			this.onRest?.Invoke();
		}

		private bool IsRest()
		{
			return !isLastWorkSchedule();
		}

		private bool IsGoHome()
		{
			return isLastWorkSchedule();
		}
	}
}
