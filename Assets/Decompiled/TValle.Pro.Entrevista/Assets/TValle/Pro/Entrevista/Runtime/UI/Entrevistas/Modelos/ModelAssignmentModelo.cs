using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.panel1by1, controlChildHeight = true, controlChildWidth = true, childForceExpandHeight = true, childForceExpandWidth = true)]
	public class ModelAssignmentModelo : BindableModel
	{
		[Modelo]
		[ParentPanelTarget(index = 0)]
		public ModelInfoModelo modelInfo = new ModelInfoModelo();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public AssignmentInfoModelo assignmentInfo = new AssignmentInfoModelo();

		public event Action<ModelAssignmentModelo> onDeployClicked;

		[Label("Oversee Her Assignment", "US")]
		[Descripcion("-Oversee her next assignment. Select a model and choose a job session to supervise her work and support her development.", "US")]
		[BotonDePanelConfirmable(confirmar = true)]
		[AccionName("DeployFemale")]
		[ConfirmablePregunta("Are you sure you want to use this model for this assignment?", "US")]
		public void Deploy()
		{
			this.onDeployClicked?.Invoke(this);
		}

		[Label("Send her", "US")]
		[Descripcion("-Send her to her next assignment. Select a model and choose a job session for her to complete independently.", "US")]
		[BotonDePanelConfirmable(confirmar = true, enabled = false)]
		[AccionName("SendFemale")]
		[ConfirmablePregunta("Are you sure you want to use this model for this assignment?", "US")]
		public void Send()
		{
		}
	}
}
