using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Panel(height = 720)]
	[Modelo]
	[Label("Agency Hub", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	public class EntrevistaComenzarConConvocatoria : IModeloConConvocatoria, IModeloConContratadas
	{
		public Func<bool> isLastWorkSchedule;

		[SerializeField]
		private bool m_existenModelosPorEntrevistar;

		[SerializeField]
		private bool m_existenModelosContratadas;

		[ActivatedDelegates(para = "StartWorking")]
		public bool existenModelosPorEntrevistar
		{
			get
			{
				return m_existenModelosPorEntrevistar;
			}
			set
			{
				m_existenModelosPorEntrevistar = value;
			}
		}

		[ActivatedDelegates(para = "DisplayHired")]
		[ActivatedDelegates(para = "ModelAssignments")]
		public bool existenModelosContratadas
		{
			get
			{
				return m_existenModelosContratadas;
			}
			set
			{
				m_existenModelosContratadas = value;
			}
		}

		public event Action onStartWorking;

		public event Action onShowCampaignInfo;

		public event Action onCancelarConvocatoria;

		public event Action onSaving;

		public event Action onCheckAgencyInfo;

		public event Action onCheckModelAssignments;

		public event Action onRest;

		public event Action onDisplayHired;

		public event Action onImport;

		public event Action onShowMyInfo;

		[Label("Start interviewing now", "US")]
		[Descripcion("-Set up an interview with a model at the office.", "US")]
		[Descripcion("-Give her an honest rating so that future models are more like the ones you're looking for.", "US")]
		[Descripcion("-Earns commissions by contacting her with some other \"modeling\" agency.", "US")]
		[AccionName("StartInterviewing")]
		[ClickableLabelDescriptable(confirmar = false, enabled = false)]
		[ConfirmablePregunta("Do you really want to start interviewing?", "US")]
		public void StartWorking()
		{
			this.onStartWorking?.Invoke();
		}

		[Label("Show Campaign Info", "US")]
		[Descripcion("-Displays information about the current campaign, including which face it is currently on.", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void ShowCampaignInfo()
		{
			this.onShowCampaignInfo?.Invoke();
		}

		[Label("End Campaign", "US")]
		[Descripcion("-You can end the current campaign if you don't want to hire another model.", "US")]
		[Descripcion("-The campaign must end if there are no more models available, and if you want to, you can start a new one.", "US")]
		[AccionName("CancelCampaign")]
		[ClickableLabelDescriptable(confirmar = true)]
		[ConfirmablePregunta("Do you really want to cancel the current campaign?", "US")]
		public void CancelCampaign()
		{
			this.onCancelarConvocatoria?.Invoke();
		}

		[Separador(height = 15)]
		[Label("Talent Assignments", "US")]
		[ClickableLabelDescriptable(confirmar = false, enabled = false)]
		[Descripcion("-Oversee her next assignment. Select a model and choose a job session to supervise her work and support her development.", "US")]
		[Descripcion("-Send her to her next assignment. Select a model and choose a job session for her to complete independently.", "US")]
		public void ModelAssignments()
		{
			this.onCheckModelAssignments?.Invoke();
		}

		[Label("In-House Talent", "US")]
		[Descripcion("-Your active modeling staff is listed here.", "US")]
		[Descripcion("-Selecting a model will summon her to the office..", "US")]
		[AccionName("OpenHiredModelsPanel")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void DisplayHired()
		{
			this.onDisplayHired?.Invoke();
		}

		[Label("Agency Info", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		[Descripcion("-Check out the responses from other agencies to the models you sent them.", "US")]
		[Descripcion("-See if any other agencies are interested in collaborating with yours.", "US")]
		public void CheckEmail()
		{
			this.onCheckAgencyInfo?.Invoke();
		}

		[Separador(height = 15)]
		[ClickableLabelDescriptable(confirmar = false)]
		[Label("My Info", "US")]
		[Descripcion("-Click here to see some information about the Main Hero.", "US")]
		public void ShowInfo()
		{
			this.onShowMyInfo?.Invoke();
		}

		[Separador(height = 15)]
		[Label("Save", "US")]
		[Descripcion("-Save your game progress.", "US")]
		[AccionName("AccionSave")]
		[ClickableLabelDescriptable(confirmar = false)]
		[ConfirmablePregunta("Do you really want to Save?", "US")]
		public void Save()
		{
			this.onSaving?.Invoke();
		}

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

		[Separador(height = 15)]
		[Label("Import Talent", "US")]
		[Descripcion("-Select and bring in talent from your contacts. Each booking includes a fixed $500 fee for travel, lodging, and essentials.", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void ImportTalent()
		{
			this.onImport?.Invoke();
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
