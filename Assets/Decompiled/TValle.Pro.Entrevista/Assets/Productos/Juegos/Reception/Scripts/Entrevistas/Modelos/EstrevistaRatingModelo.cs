using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using TMPro;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Label("Female Rating", "US", fontStyle = FontStyles.Normal, alignment = TextAlignmentOptions.Midline)]
	[IconPanelControl(listiner = "RedoAutoRating", toolTip = "Re Apply Auto Ratings (if possible)")]
	[HelpPanelControl(listiner = "ShowGuide")]
	[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
	[Panel(height = 950, width = 410)]
	[Modelo]
	public class EstrevistaRatingModelo
	{
		[Modelo]
		[PanelLayout(alturaMinima = 535f, alturaPreferida = 535f)]
		[Label("Physical Appearance Score", "US", fontStyle = FontStyles.Italic, alignment = TextAlignmentOptions.MidlineLeft)]
		public EstrevistaCalificacionAparienciaFisicaModelo aparienciaFisica;

		[Modelo]
		[PanelLayout(alturaMinima = 270f, alturaPreferida = 270f)]
		[Label("Personality Score", "US", fontStyle = FontStyles.Italic, alignment = TextAlignmentOptions.MidlineLeft)]
		public EstrevistaCalificacionPersonalidadModelo personalidad;

		public event Action<EstrevistaRatingModelo> onDoneClicked;

		public event Action<EstrevistaRatingModelo> onConfirmarDone;

		public event Action<EstrevistaRatingModelo> onRedoAutoRating;

		[Obsolete("", true)]
		public float Score()
		{
			throw new NotSupportedException();
		}

		[Label("Done", "US")]
		[BotonDePanelConfirmable(confirmar = true)]
		[AccionName("LeaveWithoutRating")]
		[ConfirmablePregunta("<B>Do you want to return without giving a rating?</B>\n<i><size=11>It is Ok To Ignore, the minimum score will be assigned automatically.</size></i>", "US")]
		public void Done()
		{
			this.onDoneClicked?.Invoke(this);
		}

		[ConfirmableListener(member = "Done")]
		public bool ConfirmarDone(out string msg)
		{
			msg = null;
			this.onConfirmarDone?.Invoke(this);
			if (!aparienciaFisica.isDefaultValues)
			{
				return personalidad.isDefaultValues;
			}
			return true;
		}

		public void ShowGuide()
		{
			InfoDialog modalPanel = Singleton<ModalWindow>.instance.MostrarBigInfoDialog();
			modalPanel.pregunta.text = "Models are automatically rated based on the Profile used for the Campaign. You can optionally override any of the ratings assigned by the system.".GetLocalizedText() + "\n\n<B><color=green>" + "Good Rating Practices:".GetLocalizedText() + "</color></B>\n" + "-ONE is not the minimum rating. ZERO is the minimum rating. Use ZERO for traits that you do NOT want to encourage in future generations.".GetLocalizedText() + "\n" + "-Only give ratings above ZERO to traits that you want to encourage in future generations.".GetLocalizedText() + "\n" + "-Use a rating of 10 for traits that you consider ideal or that you would like to strongly encourage.".GetLocalizedText() + "\n\n<B><color=red>" + "Bad Rating Practices:".GetLocalizedText() + "</color></B>\n" + "-Giving high ratings to traits that do not meet your criteria simply to avoid giving a low score.".GetLocalizedText() + "\n" + "-Giving a low rating to a trait that actually meets your criteria. Ex:".GetLocalizedText() + " " + "\"She has a trait I like, but I will give it a zero because I dislike another trait.\"".GetLocalizedText() + "\n" + "-Giving ratings of one or two to traits that you do not actually want to encourage. Ex:".GetLocalizedText() + " " + "\"I don't particularly like this trait, but I will give it a two instead of a zero.\"".GetLocalizedText();
			modalPanel.aceptar.onClick.AddListener(delegate
			{
				if (Singleton<ModalWindow>.IsInScene)
				{
					Singleton<ModalWindow>.instance.Clear(modalPanel);
				}
			});
		}

		public void RedoAutoRating()
		{
			this.onRedoAutoRating?.Invoke(this);
		}
	}
}
