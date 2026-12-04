using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Label("Agency Hub", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	[Panel(width = 550, height = 750)]
	[Modelo]
	public class MeetingHiredModelModelo
	{
		public Func<bool> confirmarDispatchHerDelegate;

		public event Action<MeetingHiredModelModelo> onStartFiring;

		public event Action<MeetingHiredModelModelo> onDispatchHerClicked;

		public event Action onShowModelInfo;

		public event Action onShowPlayerInfo;

		public event Action onTalentDeployment;

		private bool DisableTalentDeploymentOnBuild()
		{
			return !Application.isEditor;
		}

		[IgnoreIf(method = "DisableTalentDeploymentOnBuild")]
		[Label("Talent Assignments", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		[Descripcion("-Oversee her next assignment. Select a model and choose a job session to supervise her work and support her development.", "US")]
		[Descripcion("-Send her to her next assignment. Select a model and choose a job session for her to complete independently.", "US")]
		public void TalentDeployment()
		{
			this.onTalentDeployment?.Invoke();
		}

		[Label("Model Resume", "US")]
		[Descripcion("-View detailed information about the model.", "US")]
		[AccionName("ShowModelCurriculum")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void ShowInfo()
		{
			this.onShowModelInfo?.Invoke();
		}

		[Label("My Info", "US")]
		[Descripcion("-Click here to see some information about the Main Hero.", "US")]
		[AccionName("ShowPlayerCurriculum")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void ShowPlayerInfo()
		{
			this.onShowPlayerInfo?.Invoke();
		}

		[Separador(height = 30)]
		[Label("Let Her Leave", "US")]
		[Descripcion("-Tell her to leave.", "US")]
		[AccionName("DispatchFemale")]
		[ClickableLabelDescriptable(confirmar = true)]
		[ConfirmablePregunta("Are you sure you want her to leave?", "US")]
		public void DispatchHer()
		{
			this.onDispatchHerClicked?.Invoke(this);
		}

		[Separador(height = 30)]
		[Label("Fire Her", "US")]
		[Descripcion("-Fire this model from the agency.", "US")]
		[AccionName("StartFiringFemale")]
		[ClickableLabelDescriptable(confirmar = true)]
		[ConfirmablePregunta("Do you really wish to fire her?", "US")]
		public void StartFiring()
		{
			this.onStartFiring?.Invoke(this);
		}
	}
}
