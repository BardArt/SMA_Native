using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Curriculum")]
	[FontProConfigUI(alignment = TextAlignmentOptions.TopLeft, fontStyle = FontStyles.Normal)]
	[Panel(width = 550, height = 750, childForceExpandHeight = true, childForceExpandWidth = true, controlChildWidth = true, unlockFlexibleIfWidthWasSet = true, unlockParentFlexibleIfWidthWasSet = true)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class CurriculumVitaeModelo : BindableModel
	{
		[Modelo]
		[ParentPanelTarget(index = 0)]
		public CurriculumVitaeModeloPortrait portrait = new CurriculumVitaeModeloPortrait();

		[Modelo]
		[ParentPanelTarget(index = 0)]
		public CurriculumVitaeModeloInfo info = new CurriculumVitaeModeloInfo();

		[Ignore]
		public string accion1Label = string.Empty;

		[Ignore]
		public string accion1ConfirmacionPregunta;

		[Ignore]
		public string accion2Label = string.Empty;

		[Ignore]
		public string accion2ConfirmacionPregunta;

		public event Action<CurriculumVitaeModelo> accion1;

		public event Action<CurriculumVitaeModelo> accion2;

		public string GetAccion1Label()
		{
			return accion1Label;
		}

		public string GetAccion2Label()
		{
			return accion2Label;
		}

		[Order(3)]
		[IgnoreIf(method = "Action1Exist")]
		[BotonDePanelConfirmable(confirmar = true)]
		[LabelDinamico(dinamicoMethodTarget = "GetAccion1Label")]
		[AccionName("ACCION 1 Curriculum")]
		[ConfirmablePregunta("Are you sure you want to do this?", "US")]
		public void Accion1()
		{
			this.accion1?.Invoke(this);
		}

		[Order(4)]
		[IgnoreIf(method = "Action2Exist")]
		[BotonDePanelConfirmable(confirmar = true)]
		[LabelDinamico(dinamicoMethodTarget = "GetAccion2Label")]
		[AccionName("ACCION 2 Curriculum")]
		[ConfirmablePregunta("Are you sure you want to do this?", "US")]
		public void Accion2()
		{
			this.accion2?.Invoke(this);
		}

		[ConfirmableListener(member = "Accion1")]
		protected bool Accion1ConfirmacionDelegado(out string pregunta)
		{
			if (!string.IsNullOrWhiteSpace(accion1ConfirmacionPregunta))
			{
				pregunta = accion1ConfirmacionPregunta;
			}
			else
			{
				pregunta = null;
			}
			return !string.IsNullOrWhiteSpace(pregunta);
		}

		[ConfirmableListener(member = "Accion2")]
		protected bool Accion2ConfirmacionDelegado(out string pregunta)
		{
			if (!string.IsNullOrWhiteSpace(accion2ConfirmacionPregunta))
			{
				pregunta = accion2ConfirmacionPregunta;
			}
			else
			{
				pregunta = null;
			}
			return !string.IsNullOrWhiteSpace(pregunta);
		}

		private bool Action1Exist()
		{
			return string.IsNullOrWhiteSpace(accion1Label);
		}

		private bool Action2Exist()
		{
			return string.IsNullOrWhiteSpace(accion2Label);
		}
	}
}
