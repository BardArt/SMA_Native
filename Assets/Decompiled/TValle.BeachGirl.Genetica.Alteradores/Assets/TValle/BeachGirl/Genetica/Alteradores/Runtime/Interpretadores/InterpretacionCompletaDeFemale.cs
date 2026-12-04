using System;
using Assets.Base.Plugins.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	public struct InterpretacionCompletaDeFemale
	{
		[PanelLayout(alturaMinima = 550f, alturaPreferida = 550f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Personality", "US")]
		public InterpretacionDePersonalidad interpretacionDePersonalidad;

		[PanelLayout(alturaMinima = 1040f, alturaPreferida = 1040f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Desires", "US")]
		public InterpretacionDeGustos interpretacionDeGustos;

		[PanelLayout(alturaMinima = 300f, alturaPreferida = 300f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Hair", "US")]
		public InterpretacionDeHair interpretacionDeHair;

		[PanelLayout(alturaMinima = 230f, alturaPreferida = 230f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Pubic Hair", "US")]
		public InterpretacionDePubicHair interpretacionDePubicHair;

		[PanelLayout(alturaMinima = 560f, alturaPreferida = 560f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Body", "US")]
		public InterpretacionDeBodySuperficial interpretacionDeBodySuperficial;

		[PanelLayout(alturaMinima = 790f, alturaPreferida = 790f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Body Skin", "US")]
		public InterpretacionDeBodySkin interpretacionDeBodySkin;

		[PanelLayout(alturaMinima = 320f, alturaPreferida = 320f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Face", "US")]
		public InterpretacionDeRostro interpretacionDeRostro;

		[PanelLayout(alturaMinima = 530f, alturaPreferida = 530f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Face Skin", "US")]
		public InterpretacionDeFacialSkin interpretacionDeFacialSkin;

		[PanelLayout(alturaMinima = 400f, alturaPreferida = 400f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Eyebrows", "US")]
		public InterpretacionDeEyebrows interpretacionDeEyebrows;

		[PanelLayout(alturaMinima = 850f, alturaPreferida = 850f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Eyes", "US")]
		public InterpretacionDeEyes interpretacionDeEyes;

		[PanelLayout(alturaMinima = 200f, alturaPreferida = 200f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Cheeks", "US")]
		public InterpretacionDeCheeks interpretacionDeCheeks;

		[PanelLayout(alturaMinima = 840f, alturaPreferida = 840f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Nose", "US")]
		public InterpretacionDeNose interpretacionDeNose;

		[PanelLayout(alturaMinima = 1230f, alturaPreferida = 1230f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Mouth", "US")]
		public InterpretacionDeMouth interpretacionDeMouth;

		[PanelLayout(alturaMinima = 480f, alturaPreferida = 480f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Jaw", "US")]
		public InterpretacionDeJaw interpretacionDeJaw;

		[PanelLayout(alturaMinima = 740f, alturaPreferida = 740f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Breasts", "US")]
		public InterpretacionDeSenos interpretacionDeSenos;

		[PanelLayout(alturaMinima = 520f, alturaPreferida = 520f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Buttocks", "US")]
		public InterpretacionDeAss interpretacionDeAss;

		[PanelLayout(alturaMinima = 670f, alturaPreferida = 670f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Vagina", "US")]
		public InterpretacionDeVag interpretacionDeVag;

		[PanelLayout(alturaMinima = 550f, alturaPreferida = 550f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleRight, fontSize = 20)]
		[Modelo]
		[LabelLocalizado("Anus", "US")]
		public InterpretacionDeAnus interpretacionDeAnus;

		[LabelLocalizado("Demographic Traits", "US")]
		public InterpretacionDeRaza interpretacionDeRaza;
	}
}
