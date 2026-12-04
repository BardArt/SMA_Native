using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	public struct HueConstraintModel
	{
		[LabelLocalizado("Red", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Red;

		[LabelLocalizado("Orange", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Orange;

		[LabelLocalizado("Yellow", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Yellow;

		[LabelLocalizado("Chartreuse", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Chartreuse;

		[LabelLocalizado("Green", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Green;

		[LabelLocalizado("Aquamarine", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Aquamarine;

		[LabelLocalizado("Aqua Blue", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool AquaBlue;

		[LabelLocalizado("Cobalt", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Cobalt;

		[LabelLocalizado("Blue", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Blue;

		[LabelLocalizado("Violet", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Violet;

		[LabelLocalizado("Purple", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Purple;

		[LabelLocalizado("Magenta", "US")]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.colorToggle)]
		public bool Magenta;

		[ModeloExtraData(para = "Red")]
		private object RedEnum => Hue.rojo;

		[ModeloExtraData(para = "Orange")]
		private object OrangeEnum => Hue.naranja;

		[ModeloExtraData(para = "Yellow")]
		private object YellowEnum => Hue.amarillo;

		[ModeloExtraData(para = "Chartreuse")]
		private object ChartreuseEnum => Hue.chartreuse;

		[ModeloExtraData(para = "Green")]
		private object GreenEnum => Hue.verde;

		[ModeloExtraData(para = "Aquamarine")]
		private object AquamarineEnum => Hue.acuamarino;

		[ModeloExtraData(para = "AquaBlue")]
		private object AquaBlueEnum => Hue.aquaBlue;

		[ModeloExtraData(para = "Cobalt")]
		private object CobaltEnum => Hue.cobalt;

		[ModeloExtraData(para = "Blue")]
		private object BlueEnum => Hue.azul;

		[ModeloExtraData(para = "Violet")]
		private object VioletEnum => Hue.violeta;

		[ModeloExtraData(para = "Purple")]
		private object PurpleEnum => Hue.morado;

		[ModeloExtraData(para = "Magenta")]
		private object MagentaEnum => Hue.magenta;

		public static HueConstraintModel Parce(ConfiguracionGeneralDeGamePlay.HueConstraint config)
		{
			return new HueConstraintModel
			{
				Red = config.Red,
				Orange = config.Orange,
				Yellow = config.Yellow,
				Chartreuse = config.Chartreuse,
				Green = config.Green,
				Aquamarine = config.Aquamarine,
				AquaBlue = config.AquaBlue,
				Cobalt = config.Cobalt,
				Blue = config.Blue,
				Violet = config.Violet,
				Purple = config.Purple,
				Magenta = config.Magenta
			};
		}

		public static ConfiguracionGeneralDeGamePlay.HueConstraint Parce(HueConstraintModel model)
		{
			return new ConfiguracionGeneralDeGamePlay.HueConstraint
			{
				Red = model.Red,
				Orange = model.Orange,
				Yellow = model.Yellow,
				Chartreuse = model.Chartreuse,
				Green = model.Green,
				Aquamarine = model.Aquamarine,
				AquaBlue = model.AquaBlue,
				Cobalt = model.Cobalt,
				Blue = model.Blue,
				Violet = model.Violet,
				Purple = model.Purple,
				Magenta = model.Magenta
			};
		}
	}
}
