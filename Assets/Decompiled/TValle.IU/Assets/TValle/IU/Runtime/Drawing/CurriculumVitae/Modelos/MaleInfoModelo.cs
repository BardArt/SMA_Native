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
	[Panel(width = 600, height = 750)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class MaleInfoModelo : BindableModel
	{
		[Label("Name", "US")]
		[InfoLabel]
		public string name = "test 1";

		[Label("Last Name", "US")]
		[InfoLabel]
		public string lastName = "test 2";

		[Label("Model Management Exp", "US")]
		[DescripcionLocalizado("This greatly determines the type of modeling she can do. To advance her modeling role, help her gain more modeling experience, then try to convince her to take on a more advanced role.", "US")]
		[InfoLevel]
		public LevelParData modelLvl = new LevelParData();

		[Label("Age", "US")]
		[InfoLabel]
		public string age;

		[Label("Sex", "US")]
		[InfoLabel]
		public string sex;

		[Label("Height", "US")]
		[InfoLabel]
		public string height;

		[Label("Weight", "US")]
		[InfoLabel]
		public string weight;

		[Label("Body Fat", "US")]
		[InfoLabel]
		public string bodyfat;

		[Label("Current Length", "US")]
		[InfoLabel]
		public string currentLength;

		[Label("Current Girth", "US")]
		[InfoLabel]
		public string currentGirth;

		[Ignore]
		public string accion1Label = string.Empty;

		[Ignore]
		public string accion1ConfirmacionPregunta;

		[Ignore]
		public string accion2Label = string.Empty;

		[Ignore]
		public string accion2ConfirmacionPregunta;

		public event Action<MaleInfoModelo> accion1;

		public event Action<MaleInfoModelo> accion2;

		public bool IsAccion1Enabled()
		{
			return string.IsNullOrWhiteSpace(accion1Label);
		}

		public string GetAccion1Label()
		{
			return accion1Label;
		}

		public bool IsAccion2Enabled()
		{
			return string.IsNullOrWhiteSpace(accion2Label);
		}

		public string GetAccion2Label()
		{
			return accion2Label;
		}

		[Order(3)]
		[IgnoreIf(method = "IsAccion1Enabled")]
		[BotonDePanelConfirmable(confirmar = true)]
		[LabelDinamico(dinamicoMethodTarget = "GetAccion1Label")]
		[AccionName("ACCION 1 Curriculum")]
		[ConfirmablePregunta("Are you sure you want to do this?", "US")]
		public void Accion1()
		{
			this.accion1?.Invoke(this);
		}

		[Order(4)]
		[IgnoreIf(method = "IsAccion2Enabled")]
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
	}
}
