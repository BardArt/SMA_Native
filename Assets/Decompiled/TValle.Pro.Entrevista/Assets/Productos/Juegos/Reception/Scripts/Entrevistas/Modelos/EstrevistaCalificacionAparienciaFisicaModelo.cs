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
	public class EstrevistaCalificacionAparienciaFisicaModelo
	{
		[Label("Height", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_height")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float height;

		[Label("Body", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_body")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float body;

		[Label("Skin", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_skin")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float skin;

		[Label("Hair", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_hair")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float hair;

		[Label("Head", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_head")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float head;

		[Label("Face", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_face")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float face;

		[Label("Eyes", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_eyes")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float eyes;

		[Label("Nose", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_nose")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float nose;

		[Label("Mouth", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_mouth")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float mouth;

		[Label("Breasts", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_breast")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float breast;

		[Label("Arms", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_arms")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float arms;

		[Label("Waist-Hip", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_waist_hip")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float waist_hip;

		[Label("Crotch", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_crotch")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float crotch;

		[Label("Buttocks", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_buttocks")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float buttocks;

		[Label("Legs", "US")]
		[DescripcionDinamica(dinamicoMethodTarget = "ShowGuide_legs")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 10f)]
		public float legs;

		public bool isDefaultValues
		{
			get
			{
				if (height == 0f && body == 0f && skin == 0f && hair == 0f && head == 0f && face == 0f && eyes == 0f && nose == 0f && mouth == 0f && breast == 0f && arms == 0f && waist_hip == 0f && crotch == 0f && buttocks == 0f)
				{
					return legs == 0f;
				}
				return false;
			}
		}

		public event Action<EstrevistaCalificacionAparienciaFisicaModelo> onOverallChanging;

		public event Action<EstrevistaCalificacionAparienciaFisicaModelo> onOverallChanged;

		public void GetScore(IDictionary<string, float> resultado)
		{
			resultado.AddOrReplase("height", Mathf.Clamp(height / 10f, 0f, 1f));
			resultado.AddOrReplase("body", Mathf.Clamp(body / 10f, 0f, 1f));
			resultado.AddOrReplase("skin", Mathf.Clamp(skin / 10f, 0f, 1f));
			resultado.AddOrReplase("hair", Mathf.Clamp(hair / 10f, 0f, 1f));
			resultado.AddOrReplase("head", Mathf.Clamp(head / 10f, 0f, 1f));
			resultado.AddOrReplase("face", Mathf.Clamp(face / 10f, 0f, 1f));
			resultado.AddOrReplase("eyes", Mathf.Clamp(eyes / 10f, 0f, 1f));
			resultado.AddOrReplase("nose", Mathf.Clamp(nose / 10f, 0f, 1f));
			resultado.AddOrReplase("mouth", Mathf.Clamp(mouth / 10f, 0f, 1f));
			resultado.AddOrReplase("breast", Mathf.Clamp(breast / 10f, 0f, 1f));
			resultado.AddOrReplase("arms", Mathf.Clamp(arms / 10f, 0f, 1f));
			resultado.AddOrReplase("waist_hip", Mathf.Clamp(waist_hip / 10f, 0f, 1f));
			resultado.AddOrReplase("crotch", Mathf.Clamp(crotch / 10f, 0f, 1f));
			resultado.AddOrReplase("buttocks", Mathf.Clamp(buttocks / 10f, 0f, 1f));
			resultado.AddOrReplase("legs", Mathf.Clamp(legs / 10f, 0f, 1f));
		}

		public void SetScore(IReadOnlyDictionary<string, IConjuntoDeGenes> data)
		{
			height = data["height"].fitnes * 10f;
			body = data["body"].fitnes * 10f;
			skin = data["skin"].fitnes * 10f;
			hair = data["hair"].fitnes * 10f;
			head = data["head"].fitnes * 10f;
			face = data["face"].fitnes * 10f;
			eyes = data["eyes"].fitnes * 10f;
			nose = data["nose"].fitnes * 10f;
			mouth = data["mouth"].fitnes * 10f;
			breast = data["breast"].fitnes * 10f;
			arms = data["arms"].fitnes * 10f;
			waist_hip = data["waist_hip"].fitnes * 10f;
			crotch = data["crotch"].fitnes * 10f;
			buttocks = data["buttocks"].fitnes * 10f;
			legs = data["legs"].fitnes * 10f;
		}

		private string ShowGuide_height(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Height".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Height".GetLocalizedText() + "...</I></B>";
		}

		private string ShowGuide_body(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Body".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Body Fat Percentage.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Rib cage thickness. ".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_skin(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Skin".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Skin color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Skin roughness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Skin glossiness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Amount of makeup. (cake face)".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_hair(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Hair".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Hair color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Hair curls.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Hair volume.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Pubic Hair color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Pubic Hair density.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_head(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Head".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Head size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Neck thickness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Neck length.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Forehead shape.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_face(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Face".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Face shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Facial aging.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Cheek shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Chin shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Jaw shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Eyebrow color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Eyebrow shape.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_eyes(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Eyes".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Eye size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Eye position.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Eye shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Eyelid shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Iris size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Iris type.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Iris color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Eyelash shape.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_nose(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Nose".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Nose size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Nose position.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Nose shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Nostril size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Nostril shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Septum shape.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_mouth(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Mouth".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Mouth size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Mouth shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Lips size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Lips shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Lips roughness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Lip groove shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Lipstick color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Lipstick gloss.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_breast(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Breasts".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Breasts size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Breasts position.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Breasts shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Breasts sagginess.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Nipple size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Nipple color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Nipple roughness .".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_arms(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Arms".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Arms thickness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Forearms thickness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Hands size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Fingers position .".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_waist_hip(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Waist-Hip".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Waist thickness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Hips shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Hips thickness.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_crotch(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Crotch".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Thigh gap.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Vagina size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Vagina position.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Vagina shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Vagina skin roughness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Vagina skin color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Vagina hole initial capacity.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_buttocks(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Buttocks".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Butt size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Butt shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Butt sagging .".GetLocalizedText() + "</I></B>\n - <B><I>" + "Anus butt gap.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Anus size.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Anus position.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Anus shape.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Anus skin color.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Anus skin roughness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Anus hole initial capacity.".GetLocalizedText() + "</I></B>";
		}

		private string ShowGuide_legs(out float widthMod, int index)
		{
			widthMod = 1f;
			return "<B><I>" + "Legs".GetLocalizedText() + "</I></B>. " + "The score for attributes:".GetLocalizedText() + "\n - <B><I>" + "Thigh thickness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Calf thickness.".GetLocalizedText() + "</I></B>\n - <B><I>" + "Feet size .".GetLocalizedText() + "</I></B>";
		}
	}
}
