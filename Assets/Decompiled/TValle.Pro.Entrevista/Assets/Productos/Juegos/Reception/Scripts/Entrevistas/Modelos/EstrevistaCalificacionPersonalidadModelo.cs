using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	public class EstrevistaCalificacionPersonalidadModelo
	{
		[Label("Anger Management", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_angerManagement")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float angerManagement;

		[Label("Pain Tolerance", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_painTolerance")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float painTolerance;

		[Label("Horniness", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_slutness")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float slutness;

		[Label("Exhibitionism", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_exhibitionism")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float exhibitionism;

		[Label("Servicing", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_servicing")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float servicing;

		[Label("Qualified For \"Modeling\"", "US", fontSizeMod = 0.9f)]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_summarizing")]
		[DesplegableConToolTip]
		public PersonalidadConsenting summarizing;

		public bool isDefaultValues
		{
			get
			{
				if (angerManagement == 0f && painTolerance == 0f && slutness == 0f && exhibitionism == 0f && servicing == 0f)
				{
					return summarizing == PersonalidadConsenting.no;
				}
				return false;
			}
		}

		public void GetScore(IDictionary<string, float> resultado)
		{
			resultado.AddOrReplase("angerManagement", Mathf.Clamp(angerManagement / 10f, 0f, 1f));
			resultado.AddOrReplase("painTolerance", Mathf.Clamp(painTolerance / 10f, 0f, 1f));
			resultado.AddOrReplase("slutness", Mathf.Clamp(slutness / 10f, 0f, 1f));
			resultado.AddOrReplase("exhibitionism", Mathf.Clamp(exhibitionism / 10f, 0f, 1f));
			resultado.AddOrReplase("servicing", Mathf.Clamp(servicing / 10f, 0f, 1f));
			float num = 0f;
			num += (float)summarizing;
			num /= 4f;
			num = Mathf.Clamp(num, 0f, 1f);
			resultado.AddOrReplase("summarizing", num);
		}

		public void SetScore(IReadOnlyDictionary<string, IConjuntoDeGenes> data)
		{
			angerManagement = Mathf.RoundToInt(data["angerManagement"].fitnes * 10f);
			painTolerance = Mathf.RoundToInt(data["painTolerance"].fitnes * 10f);
			slutness = Mathf.RoundToInt(data["slutness"].fitnes * 10f);
			exhibitionism = Mathf.RoundToInt(data["exhibitionism"].fitnes * 10f);
			servicing = Mathf.RoundToInt(data["servicing"].fitnes * 10f);
			summarizing = (PersonalidadConsenting)Mathf.RoundToInt(data["summarizing"].fitnes * 4f);
		}

		private string ShowGuide_angerManagement(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Anger Management".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Anger Gain.".GetLocalizedText() + "</I></B> " + "(All interactions)".GetLocalizedText() + "\n - <B><I>" + "Anger Gain".GetLocalizedText() + "</I></B> " + "vs Horniness.".GetLocalizedText() + "\n - <B><I>" + "Favorability".GetLocalizedText() + "</I></B> " + "by hero's Appearance / Responses.".GetLocalizedText();
		}

		private string ShowGuide_painTolerance(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Pain Tolerance".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Pain Gain.".GetLocalizedText() + "</I></B> " + "(All interactions)".GetLocalizedText() + "\n - <B><I>" + "Pain Gain".GetLocalizedText() + "</I></B> " + "Modifiers for each Body Part.".GetLocalizedText() + "\n - <B><I>" + "Pain Gain".GetLocalizedText() + "</I></B> " + "vs Pleasure.".GetLocalizedText() + "\n - <B><I>" + "Pain Gain".GetLocalizedText() + "</I></B> " + "vs Horniness.".GetLocalizedText();
		}

		private string ShowGuide_slutness(out float widthMod, int index)
		{
			widthMod = 2f;
			return "<B><I>" + "Horniness".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Pleasure Gain.".GetLocalizedText() + "</I></B> " + "(All interactions)".GetLocalizedText() + "\n - <B><I>" + "Favorability Gain.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Max Pleasure".GetLocalizedText() + "</I></B> " + "for each Body Part.".GetLocalizedText() + "\n - <B><I>" + "Max Pleasure".GetLocalizedText() + "</I></B> " + "for each Body Part vs Horniness(emotion).".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "(Looking at Hero's Body) for each Body Part.".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "(Fondling) for each Body Part.".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "(Forcing Undress).".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> (Forcing Pose)." + "\n".GetLocalizedText() + " - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "(Sex) for each \"Body Part\".".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "vs Horniness.".GetLocalizedText();
		}

		private string ShowGuide_exhibitionism(out float widthMod, int index)
		{
			widthMod = 2f;
			return "<B><I>" + "Exhibitionism".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "(Being Watched by Hero) for each Body Part.".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "(Asking Undress).".GetLocalizedText() + "\n - <B><I>" + "Favorability Requirement".GetLocalizedText() + "</I></B> " + "(Asking Pose).".GetLocalizedText();
		}

		private string ShowGuide_servicing(out float widthMod, int index)
		{
			widthMod = 1.5f;
			return "<B><I>" + "Servicing".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Desire Initial:".GetLocalizedText() + "</I></B> " + "Oral, Vaginal, Anal.".GetLocalizedText() + "\n - <B><I>" + "Desire Gain:".GetLocalizedText() + "</I></B> " + "Oral, Vaginal, Anal.".GetLocalizedText() + "\n - <B><I>" + "Desire Gain by each Stimulus Type:".GetLocalizedText() + "</I></B> " + "Oral, Vaginal, Anal.".GetLocalizedText();
		}

		private string ShowGuide_summarizing(out float widthMod, int index)
		{
			widthMod = 2f;
			return "<B><I>" + "Ignoring her looks:".GetLocalizedText() + "</I></B> " + "Do you think she is fit for a \"modeling\" career?".GetLocalizedText() + "\n " + "- Minor aspects of the personality, such as rudeness, submission, etc.".GetLocalizedText();
		}
	}
}
