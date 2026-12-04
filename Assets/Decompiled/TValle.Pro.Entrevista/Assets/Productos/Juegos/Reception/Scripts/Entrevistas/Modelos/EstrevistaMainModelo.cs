using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Label("Agency Hub", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.TopLeft)]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	[Panel(width = 550, height = 750)]
	[Modelo]
	public class EstrevistaMainModelo
	{
		public Func<bool> confirmarDispatchHerDelegate;

		[SerializeField]
		private bool m_modeloEsDeCampaing;

		[ActivatedDelegates(para = "StartRating")]
		public bool femaleCharacterCanBeRated
		{
			get
			{
				return m_modeloEsDeCampaing;
			}
			set
			{
				m_modeloEsDeCampaing = value;
			}
		}

		public event Action<EstrevistaMainModelo> onStartRating;

		public event Action<EstrevistaMainModelo> onStartContacting;

		public event Action<EstrevistaMainModelo> onShowModelInfo;

		public event Action<EstrevistaMainModelo> onStartHiring;

		public event Action<EstrevistaMainModelo> onDispatchHerClicked;

		public event Action onCheckAgencyInfo;

		public event Action onShowMyInfo;

		[Label("Model Resume", "US")]
		[Descripcion("-View detailed information about the model.", "US")]
		[AccionName("ShowModelCurriculum")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void ShowInfo()
		{
			this.onShowModelInfo?.Invoke(this);
		}

		[ClickableLabelDescriptable(confirmar = false)]
		[Label("My Info", "US")]
		[Descripcion("-Click here to see some information about the Main Hero.", "US")]
		public void ShowMyInfo()
		{
			this.onShowMyInfo?.Invoke();
		}

		[Separador(height = 15)]
		[DescripcionDinamica]
		[Label("Refer Her to Another Agency", "US")]
		[Descripcion("-Earns a commission by referring her to another modeling agency.", "US")]
		[AccionName("StartContactingFemale")]
		[ClickableLabelDescriptable(confirmar = false)]
		public void StartContacting()
		{
			this.onStartContacting?.Invoke(this);
		}

		[Label("Hire Her", "US")]
		[Descripcion("-Earns commissions through our customers.", "US")]
		[Descripcion("-<B>WARNING</B>: The current campaign will end if a model is hired.", "US")]
		[AccionName("StartHiringFemale")]
		[ClickableLabelDescriptable(confirmar = true)]
		[ConfirmablePregunta("Are you sure you want to hire this model and terminate the current campaign?", "US")]
		public void StartHiring()
		{
			this.onStartHiring?.Invoke(this);
		}

		[Label("Turn Her Away", "US")]
		[Descripcion("-Tell her to leave.", "US")]
		[AccionName("DispatchFemale")]
		[ClickableLabelDescriptable(confirmar = true)]
		[ConfirmablePregunta("Are you sure you want her to leave?", "US")]
		public void DispatchHer()
		{
			this.onDispatchHerClicked?.Invoke(this);
		}

		[Separador(height = 15)]
		[Label("Rating Adjustments", "US")]
		[Descripcion("-Manually adjust model ratings for attributes. This panel allows you to override based on your own evaluation.", "US")]
		[Descripcion("-If you select 'Next Phase' for the current campaign, the new models in that phase will be more (increasing scores) or less (decreasing scores) similar to this model.", "US")]
		[AccionName("StartRatingFemale")]
		[ClickableLabelDescriptable(confirmar = false, enabled = false)]
		public void StartRating()
		{
			this.onStartRating?.Invoke(this);
		}

		[Separador(height = 15)]
		[Label("Agency Info", "US")]
		[ClickableLabelDescriptable(confirmar = false)]
		[Descripcion("Check out the responses from other agencies to the models you sent them.", "US")]
		[Descripcion("See if any other agencies are interested in collaborating with yours.", "US")]
		public void CheckEmail()
		{
			Debug.LogError("esto se tiene q separar, debe haber una ui para economia y otra para emails");
			this.onCheckAgencyInfo?.Invoke();
		}

		[ConfirmableListener(member = "DispatchHer")]
		public bool ConfirmarDispatchHer(out string msg)
		{
			if (confirmarDispatchHerDelegate?.Invoke() == true)
			{
				msg = "<B>Do you really want her to leave, without rating her first?</B>\n<i><size=11>It is Ok To Ignore, the minimum score will be assigned automatically.</size></i>";
				return true;
			}
			msg = null;
			return true;
		}
	}
}
