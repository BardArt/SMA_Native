using System;
using Assets.Base.Plugins.Runtime.UI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Serializable]
	[UnTittle]
	public struct InterpretacionSimple
	{
		[DescripcionLocalizado("Many individuals believe that models at a medium difficulty level is already extremely difficult.")]
		[LabelLocalizado("Difficulty", "US")]
		public Interpretacion.Capacidad difficulty;

		[LabelLocalizado("Personality Type", "US")]
		public Interpretacion.PersonalidadType personalityType;

		[LabelLocalizado("Height", "US")]
		public Interpretacion.Height height;

		[LabelLocalizado("Body Type", "US")]
		public Interpretacion.BodyType bodyType;

		[LabelLocalizado("Skin Tone", "US")]
		public Interpretacion.SkinTone skinTone;

		[LabelLocalizado("Face Type", "US")]
		public Interpretacion.FaceTypeV2 faceTypeV2;

		[LabelLocalizado("Makeup Amount", "US")]
		public Interpretacion.CantidadNoContable makeUpAmount;

		[PanelLayout(alturaMinima = 130f, alturaPreferida = 130f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft, fontSize = 15)]
		[LayoutConfigUI(height = 20)]
		[LabelLocalizado("Eye Color", "US")]
		public FreeColor eyeColor;

		[PanelLayout(alturaMinima = 130f, alturaPreferida = 130f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft, fontSize = 15)]
		[LayoutConfigUI(height = 20)]
		[LabelLocalizado("Nipple Color", "US")]
		public FreeColor nippleColor;

		[LabelLocalizado("Hair Length", "US")]
		public Interpretacion.Length hairLength;

		[LabelLocalizado("Hair Curls", "US")]
		public Interpretacion.Capacidad hairCurls;

		[PanelLayout(alturaMinima = 130f, alturaPreferida = 130f)]
		[FontProConfigUI(alignmentUnity = TextAnchor.MiddleLeft, fontSize = 15)]
		[LayoutConfigUI(height = 20)]
		[LabelLocalizado("Hair Color", "US")]
		public FreeColor hairColor;

		[Ignore]
		[LabelLocalizado("Vag Experience", "US")]
		public Interpretacion.Capacidad vagExperience;

		[Ignore]
		[LabelLocalizado("Anus Experience", "US")]
		public Interpretacion.Capacidad anusExperience;

		[Ignore]
		[LabelLocalizado("Mouth Experience", "US")]
		public Interpretacion.Capacidad mouthExperience;

		public static InterpretacionCompletaDeFemale defaultCompleta
		{
			get
			{
				InterpretacionSimple interpretacionSimple = @default;
				InterpretacionCompletaDeFemale completa = default(InterpretacionCompletaDeFemale);
				interpretacionSimple.ConvertirA(ref completa);
				return completa;
			}
		}

		public static InterpretacionSimple @default => new InterpretacionSimple
		{
			difficulty = Interpretacion.Capacidad.medium,
			personalityType = Interpretacion.PersonalidadType.none,
			height = Interpretacion.Height.normal,
			bodyType = Interpretacion.BodyType.normal,
			skinTone = Interpretacion.SkinTone.pale,
			nippleColor = new FreeColor
			{
				hue = Hue.rojo,
				saturation = Interpretacion.Capacidad.high,
				brightness = Interpretacion.Capacidad.high
			},
			hairLength = Interpretacion.Length.veryLong,
			hairCurls = Interpretacion.Capacidad.veryLow,
			hairColor = new FreeColor
			{
				hue = Hue.naranja,
				saturation = Interpretacion.Capacidad.veryHigh,
				brightness = Interpretacion.Capacidad.veryLow
			},
			faceTypeV2 = Interpretacion.FaceTypeV2.caucasian,
			makeUpAmount = Interpretacion.CantidadNoContable.some,
			eyeColor = new FreeColor
			{
				hue = Hue.naranja,
				saturation = Interpretacion.Capacidad.medium,
				brightness = Interpretacion.Capacidad.low
			},
			vagExperience = Interpretacion.Capacidad.low,
			anusExperience = Interpretacion.Capacidad.veryLow,
			mouthExperience = Interpretacion.Capacidad.medium
		};

		public void ConvertirA(ref InterpretacionCompletaDeFemale completa)
		{
			completa.interpretacionDeBodySuperficial.altura = height;
			switch (bodyType)
			{
			case Interpretacion.BodyType.normal:
				completa.interpretacionDeAss.size = Interpretacion.Size.normal;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.normal;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.medium;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.medium;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.normal;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.medium;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.size = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.medium;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.normal;
				break;
			case Interpretacion.BodyType.slender:
				completa.interpretacionDeAss.size = Interpretacion.Size.small;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.normal;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.low;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.veryLong;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.medium;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.small;
				completa.interpretacionDeSenos.size = Interpretacion.Size.small;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.close;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.small;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.small;
				break;
			case Interpretacion.BodyType.curvy:
				completa.interpretacionDeAss.size = Interpretacion.Size.large;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.small;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.high;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.medium;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.normal;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.veryLarge;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.small;
				completa.interpretacionDeSenos.size = Interpretacion.Size.large;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.high;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.large;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.large;
				break;
			case Interpretacion.BodyType.chubby:
				completa.interpretacionDeAss.size = Interpretacion.Size.large;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.high;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.small;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.high;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.high;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.normal;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.small;
				completa.interpretacionDeSenos.size = Interpretacion.Size.large;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.high;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.large;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.large;
				break;
			case Interpretacion.BodyType.fat:
				completa.interpretacionDeAss.size = Interpretacion.Size.normal;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.verySmall;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.normal;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.high;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.size = Interpretacion.Size.large;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.high;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.distant;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.large;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.large;
				break;
			case Interpretacion.BodyType.athletic:
				completa.interpretacionDeAss.size = Interpretacion.Size.normal;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.low;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.veryLarge;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.@long;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.low;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.large;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeSenos.size = Interpretacion.Size.small;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.low;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.close;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.verySmall;
				break;
			case Interpretacion.BodyType.voluptuous:
				completa.interpretacionDeAss.size = Interpretacion.Size.large;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.high;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.normal;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.high;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.medium;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.@long;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.low;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.large;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeSenos.size = Interpretacion.Size.large;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.close;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.normal;
				break;
			case Interpretacion.BodyType.pear:
				completa.interpretacionDeAss.size = Interpretacion.Size.veryLarge;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.verySmall;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.low;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.@short;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.veryLarge;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeSenos.size = Interpretacion.Size.verySmall;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.close;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.verySmall;
				break;
			case Interpretacion.BodyType.milker:
				completa.interpretacionDeAss.size = Interpretacion.Size.small;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.low;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.normal;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.low;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.@long;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.small;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.size = Interpretacion.Size.veryLarge;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.low;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.distant;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.high;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.veryLarge;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.veryLarge;
				break;
			case Interpretacion.BodyType.milkyPear:
				completa.interpretacionDeAss.size = Interpretacion.Size.veryLarge;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.verySmall;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.low;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.@short;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.veryLarge;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeSenos.size = Interpretacion.Size.veryLarge;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.low;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.distant;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.high;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.veryLarge;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.veryLarge;
				break;
			case Interpretacion.BodyType.strong:
				completa.interpretacionDeAss.size = Interpretacion.Size.large;
				completa.interpretacionDeAss.projection = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeAss.anusGap = Interpretacion.Size.normal;
				completa.interpretacionDeAss.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.bodyfat = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeBodySuperficial.ribcageThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.headsize = Interpretacion.Size.verySmall;
				completa.interpretacionDeBodySuperficial.neckThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.neckLength = Interpretacion.Length.@short;
				completa.interpretacionDeBodySuperficial.armsThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.forearmsThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.handsSize = Interpretacion.Size.normal;
				completa.interpretacionDeBodySuperficial.cinturaThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeBodySuperficial.caderaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeBodySuperficial.caderaAltura = Interpretacion.Capacidad.high;
				completa.interpretacionDeBodySuperficial.thighgap = Interpretacion.Size.large;
				completa.interpretacionDeBodySuperficial.thighThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.calfThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeBodySuperficial.feetSize = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.size = Interpretacion.Size.normal;
				completa.interpretacionDeSenos.projection = Interpretacion.Capacidad.low;
				completa.interpretacionDeSenos.distance = Interpretacion.Distance.close;
				completa.interpretacionDeSenos.sagginess = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeSenos.nippleSize = Interpretacion.Size.small;
				completa.interpretacionDeSenos.areolaSize = Interpretacion.Size.small;
				break;
			default:
				throw new ArgumentOutOfRangeException(bodyType.ToString());
			}
			completa.interpretacionDeBodySkin.skinTone = skinTone;
			completa.interpretacionDeSenos.nippleColor = nippleColor;
			completa.interpretacionDeHair.color = hairColor;
			completa.interpretacionDeHair.curls = hairCurls;
			completa.interpretacionDeHair.length = hairLength;
			completa.interpretacionDeEyebrows.color = hairColor.ConvertToAlpha();
			completa.interpretacionDePubicHair.color = hairColor;
			switch (faceTypeV2)
			{
			case Interpretacion.FaceTypeV2.caucasian:
				completa.interpretacionDeRaza.african = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.nordic = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeRaza.asian = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.hispanic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.elf = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRostro.collapse = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.aging = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.thickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeRostro.square = Interpretacion.Capacidad.high;
				completa.interpretacionDeRostro.heart = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.round = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.foreHeadWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeRostro.foreHeadProjection = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeEyebrows.height = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyebrows.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyebrows.thickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeEyebrows.length = Interpretacion.Length.normal;
				completa.interpretacionDeEyebrows.ridgeSize = Interpretacion.Size.normal;
				completa.interpretacionDeEyebrows.angle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeEyes.size = Interpretacion.Size.normal;
				completa.interpretacionDeEyes.height = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyes.depth = Interpretacion.Depth.normal;
				completa.interpretacionDeEyes.amplitude = Interpretacion.Amplitude.normal;
				completa.interpretacionDeEyes.angle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeEyes.irisSize = Interpretacion.Size.normal;
				completa.interpretacionDeEyes.eyelidHeavy = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeEyes.eyelidDistance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyes.eyelidDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeEyes.upperEyelidSmooth = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.upperEyelidHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelidTopFlat = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidTopInHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.lowerEyelidHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelidBottomDefine = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidBottomOutHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.wrinkleInner = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelashesLength = Interpretacion.Length.normal;
				completa.interpretacionDeEyes.lacrimalDistance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyes.lacrimalExposure = Interpretacion.Capacidad.medium;
				completa.interpretacionDeCheeks.cheekBonesSize = Interpretacion.Size.large;
				completa.interpretacionDeCheeks.cheekBonesHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeCheeks.fat = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeCheeks.sink = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.size = Interpretacion.Size.normal;
				completa.interpretacionDeNose.height = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.proyection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.pinch = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.chisel = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.bridgeThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeNose.bridgeHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.bridgeDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeNose.bridgeSmoothness = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.ridgeBump = Interpretacion.Size.normal;
				completa.interpretacionDeNose.ridgeSlope = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.tipRoundness = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeNose.tipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeNose.tipDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeNose.tipHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.tipSlope = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.nostrilThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeNose.nostrilDepth = Interpretacion.Depth.veryShallow;
				completa.interpretacionDeNose.nostrilAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeNose.nostrilSize = Interpretacion.Size.normal;
				completa.interpretacionDeNose.nostrilCollapse = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.nostrilHeight = Interpretacion.Height.normal;
				completa.interpretacionDeNose.septumWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.septumHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.philtrumConcave = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.normal;
				completa.interpretacionDeMouth.angle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeMouth.cornerAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeMouth.curves = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.heart = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeMouth.edgeDefine = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.topPeak = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.upperCurves = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.upperLipMiddleThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeMouth.lowerLipWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeMouth.lowerDepth = Interpretacion.Depth.veryDeep;
				completa.interpretacionDeMouth.grooveDepth = Interpretacion.Depth.veryShallow;
				completa.interpretacionDeMouth.grooveAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeMouth.grooveTone = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.grooveWidth = Interpretacion.CantidadNoContable.some;
				break;
			case Interpretacion.FaceTypeV2.afreican:
				completa.interpretacionDeRaza.african = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeRaza.nordic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.asian = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.hispanic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.elf = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRostro.collapse = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.aging = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.thickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeRostro.square = Interpretacion.Capacidad.high;
				completa.interpretacionDeRostro.heart = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.round = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.foreHeadWidth = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeRostro.foreHeadProjection = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeEyebrows.height = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyebrows.distance = Interpretacion.Distance.distant;
				completa.interpretacionDeEyebrows.thickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeEyebrows.length = Interpretacion.Length.normal;
				completa.interpretacionDeEyebrows.ridgeSize = Interpretacion.Size.large;
				completa.interpretacionDeEyebrows.angle = Interpretacion.AngleDirection.upwards;
				completa.interpretacionDeEyes.size = Interpretacion.Size.large;
				completa.interpretacionDeEyes.height = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyes.depth = Interpretacion.Depth.normal;
				completa.interpretacionDeEyes.amplitude = Interpretacion.Amplitude.normal;
				completa.interpretacionDeEyes.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeEyes.irisSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeEyes.eyelidHeavy = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeEyes.eyelidDistance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyes.eyelidDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeEyes.upperEyelidSmooth = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.upperEyelidHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.eyelidTopFlat = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidTopInHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyes.lowerEyelidHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelidBottomDefine = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidBottomOutHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.wrinkleInner = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelashesLength = Interpretacion.Length.normal;
				completa.interpretacionDeEyes.lacrimalDistance = Interpretacion.Distance.close;
				completa.interpretacionDeEyes.lacrimalExposure = Interpretacion.Capacidad.low;
				completa.interpretacionDeCheeks.cheekBonesSize = Interpretacion.Size.large;
				completa.interpretacionDeCheeks.cheekBonesHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeCheeks.fat = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeCheeks.sink = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.size = Interpretacion.Size.large;
				completa.interpretacionDeNose.height = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.proyection = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.pinch = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.chisel = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.bridgeThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeNose.bridgeHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.bridgeDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeNose.bridgeSmoothness = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.ridgeBump = Interpretacion.Size.normal;
				completa.interpretacionDeNose.ridgeSlope = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.tipRoundness = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeNose.tipThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeNose.tipDepth = Interpretacion.Depth.deep;
				completa.interpretacionDeNose.tipHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.tipSlope = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeNose.nostrilThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeNose.nostrilDepth = Interpretacion.Depth.shallow;
				completa.interpretacionDeNose.nostrilAngle = Interpretacion.AngleDirection.upwards;
				completa.interpretacionDeNose.nostrilSize = Interpretacion.Size.large;
				completa.interpretacionDeNose.nostrilCollapse = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.nostrilHeight = Interpretacion.Height.tall;
				completa.interpretacionDeNose.septumWidth = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeNose.septumHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.philtrumConcave = Interpretacion.Capacidad.low;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.wide;
				completa.interpretacionDeMouth.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeMouth.cornerAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeMouth.curves = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.heart = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.edgeDefine = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.topPeak = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.upperCurves = Interpretacion.Capacidad.low;
				completa.interpretacionDeMouth.upperLipMiddleThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeMouth.lowerLipWidth = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeMouth.lowerDepth = Interpretacion.Depth.veryShallow;
				completa.interpretacionDeMouth.grooveDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeMouth.grooveAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeMouth.grooveTone = Interpretacion.Capacidad.low;
				completa.interpretacionDeMouth.grooveWidth = Interpretacion.CantidadNoContable.some;
				break;
			case Interpretacion.FaceTypeV2.asian:
				completa.interpretacionDeRaza.african = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.nordic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.asian = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeRaza.hispanic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.elf = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRostro.collapse = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.aging = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.thickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeRostro.square = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.heart = Interpretacion.Capacidad.high;
				completa.interpretacionDeRostro.round = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.foreHeadWidth = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeRostro.foreHeadProjection = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeEyebrows.height = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyebrows.distance = Interpretacion.Distance.distant;
				completa.interpretacionDeEyebrows.thickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeEyebrows.length = Interpretacion.Length.normal;
				completa.interpretacionDeEyebrows.ridgeSize = Interpretacion.Size.small;
				completa.interpretacionDeEyebrows.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeEyes.size = Interpretacion.Size.large;
				completa.interpretacionDeEyes.height = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.distance = Interpretacion.Distance.close;
				completa.interpretacionDeEyes.depth = Interpretacion.Depth.shallow;
				completa.interpretacionDeEyes.amplitude = Interpretacion.Amplitude.normal;
				completa.interpretacionDeEyes.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeEyes.irisSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeEyes.eyelidHeavy = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeEyes.eyelidDistance = Interpretacion.Distance.distant;
				completa.interpretacionDeEyes.eyelidDepth = Interpretacion.Depth.shallow;
				completa.interpretacionDeEyes.upperEyelidSmooth = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyes.upperEyelidHeight = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidTopFlat = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidTopInHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyes.lowerEyelidHeight = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeEyes.eyelidBottomDefine = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeEyes.eyelidBottomOutHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyes.wrinkleInner = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.eyelashesLength = Interpretacion.Length.@short;
				completa.interpretacionDeEyes.lacrimalDistance = Interpretacion.Distance.distant;
				completa.interpretacionDeEyes.lacrimalExposure = Interpretacion.Capacidad.low;
				completa.interpretacionDeCheeks.cheekBonesSize = Interpretacion.Size.small;
				completa.interpretacionDeCheeks.cheekBonesHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeCheeks.fat = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeCheeks.sink = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeNose.size = Interpretacion.Size.normal;
				completa.interpretacionDeNose.height = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.proyection = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.pinch = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.chisel = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.bridgeThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeNose.bridgeHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.bridgeDepth = Interpretacion.Depth.deep;
				completa.interpretacionDeNose.bridgeSmoothness = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.ridgeBump = Interpretacion.Size.small;
				completa.interpretacionDeNose.ridgeSlope = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.tipRoundness = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeNose.tipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeNose.tipDepth = Interpretacion.Depth.deep;
				completa.interpretacionDeNose.tipHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.tipSlope = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeNose.nostrilThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeNose.nostrilDepth = Interpretacion.Depth.shallow;
				completa.interpretacionDeNose.nostrilAngle = Interpretacion.AngleDirection.upwards;
				completa.interpretacionDeNose.nostrilSize = Interpretacion.Size.large;
				completa.interpretacionDeNose.nostrilCollapse = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.nostrilHeight = Interpretacion.Height.normal;
				completa.interpretacionDeNose.septumWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.septumHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.philtrumConcave = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.normal;
				completa.interpretacionDeMouth.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeMouth.cornerAngle = Interpretacion.AngleDirection.upwards;
				completa.interpretacionDeMouth.curves = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeMouth.heart = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeMouth.edgeDefine = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.topPeak = Interpretacion.Capacidad.low;
				completa.interpretacionDeMouth.upperCurves = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.upperLipMiddleThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.lowerLipWidth = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeMouth.lowerDepth = Interpretacion.Depth.veryDeep;
				completa.interpretacionDeMouth.grooveDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeMouth.grooveAngle = Interpretacion.AngleDirection.upwards;
				completa.interpretacionDeMouth.grooveTone = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.grooveWidth = Interpretacion.CantidadNoContable.little;
				break;
			case Interpretacion.FaceTypeV2.latina:
				completa.interpretacionDeRaza.african = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.nordic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.asian = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.hispanic = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeRaza.elf = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRostro.collapse = Interpretacion.Capacidad.high;
				completa.interpretacionDeRostro.aging = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.thickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeRostro.square = Interpretacion.Capacidad.high;
				completa.interpretacionDeRostro.heart = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.round = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.foreHeadWidth = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeRostro.foreHeadProjection = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeEyebrows.height = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyebrows.distance = Interpretacion.Distance.close;
				completa.interpretacionDeEyebrows.thickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeEyebrows.length = Interpretacion.Length.@short;
				completa.interpretacionDeEyebrows.ridgeSize = Interpretacion.Size.large;
				completa.interpretacionDeEyebrows.angle = Interpretacion.AngleDirection.upwards;
				completa.interpretacionDeEyes.size = Interpretacion.Size.large;
				completa.interpretacionDeEyes.height = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyes.depth = Interpretacion.Depth.shallow;
				completa.interpretacionDeEyes.amplitude = Interpretacion.Amplitude.normal;
				completa.interpretacionDeEyes.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeEyes.irisSize = Interpretacion.Size.verySmall;
				completa.interpretacionDeEyes.eyelidHeavy = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeEyes.eyelidDistance = Interpretacion.Distance.close;
				completa.interpretacionDeEyes.eyelidDepth = Interpretacion.Depth.shallow;
				completa.interpretacionDeEyes.upperEyelidSmooth = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.upperEyelidHeight = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidTopFlat = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.eyelidTopInHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.lowerEyelidHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelidBottomDefine = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.eyelidBottomOutHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.wrinkleInner = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelashesLength = Interpretacion.Length.normal;
				completa.interpretacionDeEyes.lacrimalDistance = Interpretacion.Distance.distant;
				completa.interpretacionDeEyes.lacrimalExposure = Interpretacion.Capacidad.low;
				completa.interpretacionDeCheeks.cheekBonesSize = Interpretacion.Size.large;
				completa.interpretacionDeCheeks.cheekBonesHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeCheeks.fat = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeCheeks.sink = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeNose.size = Interpretacion.Size.normal;
				completa.interpretacionDeNose.height = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.proyection = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.pinch = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.chisel = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.bridgeThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeNose.bridgeHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.bridgeDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeNose.bridgeSmoothness = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.ridgeBump = Interpretacion.Size.small;
				completa.interpretacionDeNose.ridgeSlope = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeNose.tipRoundness = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeNose.tipThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeNose.tipDepth = Interpretacion.Depth.deep;
				completa.interpretacionDeNose.tipHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.tipSlope = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.nostrilThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeNose.nostrilDepth = Interpretacion.Depth.veryShallow;
				completa.interpretacionDeNose.nostrilAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeNose.nostrilSize = Interpretacion.Size.large;
				completa.interpretacionDeNose.nostrilCollapse = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.nostrilHeight = Interpretacion.Height.normal;
				completa.interpretacionDeNose.septumWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.septumHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.philtrumConcave = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.normal;
				completa.interpretacionDeMouth.angle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeMouth.cornerAngle = Interpretacion.AngleDirection.upwards;
				completa.interpretacionDeMouth.curves = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.heart = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.edgeDefine = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.topPeak = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.upperCurves = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.upperLipMiddleThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.lowerLipWidth = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeMouth.lowerDepth = Interpretacion.Depth.veryDeep;
				completa.interpretacionDeMouth.grooveDepth = Interpretacion.Depth.shallow;
				completa.interpretacionDeMouth.grooveAngle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeMouth.grooveTone = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.grooveWidth = Interpretacion.CantidadNoContable.some;
				break;
			case Interpretacion.FaceTypeV2.toon:
				completa.interpretacionDeRaza.african = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.nordic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.asian = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.hispanic = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeRaza.elf = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeRostro.collapse = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.aging = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.thickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeRostro.square = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.heart = Interpretacion.Capacidad.high;
				completa.interpretacionDeRostro.round = Interpretacion.Capacidad.medium;
				completa.interpretacionDeRostro.foreHeadWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeRostro.foreHeadProjection = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeEyebrows.height = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyebrows.distance = Interpretacion.Distance.normal;
				completa.interpretacionDeEyebrows.thickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeEyebrows.length = Interpretacion.Length.veryLong;
				completa.interpretacionDeEyebrows.ridgeSize = Interpretacion.Size.normal;
				completa.interpretacionDeEyebrows.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeEyes.size = Interpretacion.Size.veryLarge;
				completa.interpretacionDeEyes.height = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.distance = Interpretacion.Distance.veryDistant;
				completa.interpretacionDeEyes.depth = Interpretacion.Depth.veryDeep;
				completa.interpretacionDeEyes.amplitude = Interpretacion.Amplitude.normal;
				completa.interpretacionDeEyes.angle = Interpretacion.AngleDirection.downwards;
				completa.interpretacionDeEyes.irisSize = Interpretacion.Size.normal;
				completa.interpretacionDeEyes.eyelidHeavy = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeEyes.eyelidDistance = Interpretacion.Distance.distant;
				completa.interpretacionDeEyes.eyelidDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeEyes.upperEyelidSmooth = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyes.upperEyelidHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.eyelidTopFlat = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidTopInHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyes.lowerEyelidHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeEyes.eyelidBottomDefine = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeEyes.eyelidBottomOutHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeEyes.wrinkleInner = Interpretacion.Capacidad.medium;
				completa.interpretacionDeEyes.eyelashesLength = Interpretacion.Length.normal;
				completa.interpretacionDeEyes.lacrimalDistance = Interpretacion.Distance.close;
				completa.interpretacionDeEyes.lacrimalExposure = Interpretacion.Capacidad.low;
				completa.interpretacionDeCheeks.cheekBonesSize = Interpretacion.Size.normal;
				completa.interpretacionDeCheeks.cheekBonesHeight = Interpretacion.Capacidad.low;
				completa.interpretacionDeCheeks.fat = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeCheeks.sink = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeNose.size = Interpretacion.Size.small;
				completa.interpretacionDeNose.height = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.proyection = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.pinch = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.chisel = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.bridgeThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeNose.bridgeHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.bridgeDepth = Interpretacion.Depth.deep;
				completa.interpretacionDeNose.bridgeSmoothness = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.ridgeBump = Interpretacion.Size.normal;
				completa.interpretacionDeNose.ridgeSlope = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.tipRoundness = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeNose.tipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeNose.tipDepth = Interpretacion.Depth.normal;
				completa.interpretacionDeNose.tipHeight = Interpretacion.Capacidad.high;
				completa.interpretacionDeNose.tipSlope = Interpretacion.Capacidad.low;
				completa.interpretacionDeNose.nostrilThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeNose.nostrilDepth = Interpretacion.Depth.veryShallow;
				completa.interpretacionDeNose.nostrilAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeNose.nostrilSize = Interpretacion.Size.normal;
				completa.interpretacionDeNose.nostrilCollapse = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.nostrilHeight = Interpretacion.Height.normal;
				completa.interpretacionDeNose.septumWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeNose.septumHeight = Interpretacion.Capacidad.medium;
				completa.interpretacionDeNose.philtrumConcave = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.thin;
				completa.interpretacionDeMouth.angle = Interpretacion.AngleDirection.veryDownwards;
				completa.interpretacionDeMouth.cornerAngle = Interpretacion.AngleDirection.veryUpwards;
				completa.interpretacionDeMouth.curves = Interpretacion.Capacidad.low;
				completa.interpretacionDeMouth.heart = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeMouth.edgeDefine = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.topPeak = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.upperCurves = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.upperLipMiddleThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.lowerLipWidth = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeMouth.lowerDepth = Interpretacion.Depth.veryDeep;
				completa.interpretacionDeMouth.grooveDepth = Interpretacion.Depth.veryShallow;
				completa.interpretacionDeMouth.grooveAngle = Interpretacion.AngleDirection.medium;
				completa.interpretacionDeMouth.grooveTone = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.grooveWidth = Interpretacion.CantidadNoContable.some;
				break;
			default:
				throw new ArgumentOutOfRangeException(faceTypeV2.ToString());
			}
			switch (makeUpAmount)
			{
			case Interpretacion.CantidadNoContable.veryLittle:
				completa.interpretacionDeFacialSkin.makeUpMaxAmount = makeUpAmount;
				completa.interpretacionDeFacialSkin.makeUpOnCheeks = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeFacialSkin.makeUpEyeshadow = Interpretacion.Capacidad.veryLow;
				break;
			case Interpretacion.CantidadNoContable.little:
				completa.interpretacionDeFacialSkin.makeUpMaxAmount = makeUpAmount;
				completa.interpretacionDeFacialSkin.makeUpOnCheeks = Interpretacion.Capacidad.low;
				completa.interpretacionDeFacialSkin.makeUpEyeshadow = Interpretacion.Capacidad.low;
				break;
			case Interpretacion.CantidadNoContable.some:
				completa.interpretacionDeFacialSkin.makeUpMaxAmount = makeUpAmount;
				completa.interpretacionDeFacialSkin.makeUpOnCheeks = Interpretacion.Capacidad.medium;
				completa.interpretacionDeFacialSkin.makeUpEyeshadow = Interpretacion.Capacidad.medium;
				break;
			case Interpretacion.CantidadNoContable.aLot:
				completa.interpretacionDeFacialSkin.makeUpMaxAmount = makeUpAmount;
				completa.interpretacionDeFacialSkin.makeUpOnCheeks = Interpretacion.Capacidad.high;
				completa.interpretacionDeFacialSkin.makeUpEyeshadow = Interpretacion.Capacidad.high;
				break;
			case Interpretacion.CantidadNoContable.tooMuch:
				completa.interpretacionDeFacialSkin.makeUpMaxAmount = makeUpAmount;
				completa.interpretacionDeFacialSkin.makeUpOnCheeks = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeFacialSkin.makeUpEyeshadow = Interpretacion.Capacidad.veryHigh;
				break;
			default:
				throw new ArgumentOutOfRangeException(makeUpAmount.ToString());
			}
			completa.interpretacionDeEyes.irisColor = eyeColor;
			switch (difficulty)
			{
			case Interpretacion.Capacidad.veryLow:
			{
				completa.interpretacionDeGustos.deseoByVisual = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.deseoByVerbal = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.deseoByTouch = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.deseoByExposure = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.deseoByCoital = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.deseoGainIndirecto = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.corruptionByDesires = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.deseosResiliance = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorPervertidos = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorTimidos = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorAutistas = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorHumildad = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorGordos = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorViejos = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorDelgados = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorConfiados = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorPatanes = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorIntelectuales = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorDinero = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorMusculosos = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.gustoPorJovenes = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.patience = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.estandaresAltos = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.traits.honest = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.traits.exhibitionist = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.traits.optimistic = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.traits.submissive = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.traits.passive = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.traits.masochist = Interpretacion.Capacidad.veryHigh;
				ref SkinDifficulty reference185 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference186 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference187 = ref completa.interpretacionDeBodySkin.difficulty;
				Interpretacion.Capacidad capacidad = (completa.interpretacionDeAss.difficulty.painSensitivity = Interpretacion.Capacidad.veryLow);
				Interpretacion.Capacidad capacidad3 = (reference187.painSensitivity = capacidad);
				Interpretacion.Capacidad painSensitivity = (reference186.painSensitivity = capacidad3);
				reference185.painSensitivity = painSensitivity;
				ref SkinDifficulty reference188 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference189 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference190 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureSensitivity = Interpretacion.Capacidad.veryHigh);
				capacidad3 = (reference190.pleasureSensitivity = capacidad);
				painSensitivity = (reference189.pleasureSensitivity = capacidad3);
				reference188.pleasureSensitivity = painSensitivity;
				ref SkinDifficulty reference191 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference192 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference193 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.painGain = Interpretacion.Capacidad.veryLow);
				capacidad3 = (reference193.painGain = capacidad);
				painSensitivity = (reference192.painGain = capacidad3);
				reference191.painGain = painSensitivity;
				ref SkinDifficulty reference194 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference195 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference196 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureGain = Interpretacion.Capacidad.veryHigh);
				capacidad3 = (reference196.pleasureGain = capacidad);
				painSensitivity = (reference195.pleasureGain = capacidad3);
				reference194.pleasureGain = painSensitivity;
				ref SkinDifficulty reference197 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference198 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference199 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.anoyanceGain = Interpretacion.Capacidad.veryLow);
				capacidad3 = (reference199.anoyanceGain = capacidad);
				painSensitivity = (reference198.anoyanceGain = capacidad3);
				reference197.anoyanceGain = painSensitivity;
				ref SkinDifficulty reference200 = ref completa.interpretacionDeSenos.difficulty;
				painSensitivity = (completa.interpretacionDeAss.difficulty.maxPleasure = Interpretacion.Capacidad.veryHigh);
				reference200.maxPleasure = painSensitivity;
				ref SkinDifficulty reference201 = ref completa.interpretacionDeFacialSkin.difficulty;
				painSensitivity = (completa.interpretacionDeBodySkin.difficulty.maxPleasure = Interpretacion.Capacidad.high);
				reference201.maxPleasure = painSensitivity;
				ref SkinDifficulty reference202 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference203 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference204 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.veryLow);
				capacidad3 = (reference204.favorabilityRequirementVisual = capacidad);
				painSensitivity = (reference203.favorabilityRequirementVisual = capacidad3);
				reference202.favorabilityRequirementVisual = painSensitivity;
				ref SkinDifficulty reference205 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference206 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference207 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.veryLow);
				capacidad3 = (reference207.favorabilityRequirementTactile = capacidad);
				painSensitivity = (reference206.favorabilityRequirementTactile = capacidad3);
				reference205.favorabilityRequirementTactile = painSensitivity;
				ref SkinDifficulty reference208 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference209 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference210 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.veryLow);
				capacidad3 = (reference210.favorabilityRequirementExposure = capacidad);
				painSensitivity = (reference209.favorabilityRequirementExposure = capacidad3);
				reference208.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference211 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference212 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painSensitivity = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference212.painSensitivity = capacidad3);
				reference211.painSensitivity = painSensitivity;
				ref HoleDifficulty reference213 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference214 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureSensitivity = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference214.pleasureSensitivity = capacidad3);
				reference213.pleasureSensitivity = painSensitivity;
				ref HoleDifficulty reference215 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference216 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painGain = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference216.painGain = capacidad3);
				reference215.painGain = painSensitivity;
				ref HoleDifficulty reference217 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference218 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureGain = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference218.pleasureGain = capacidad3);
				reference217.pleasureGain = painSensitivity;
				ref HoleDifficulty reference219 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference220 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.anoyanceGain = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference220.anoyanceGain = capacidad3);
				reference219.anoyanceGain = painSensitivity;
				ref HoleDifficulty reference221 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference222 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.maxPleasure = Interpretacion.Capacidad.high);
				painSensitivity = (reference222.maxPleasure = capacidad3);
				reference221.maxPleasure = painSensitivity;
				ref HoleDifficulty reference223 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference224 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference224.favorabilityRequirementVisual = capacidad3);
				reference223.favorabilityRequirementVisual = painSensitivity;
				ref HoleDifficulty reference225 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference226 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference226.favorabilityRequirementTactile = capacidad3);
				reference225.favorabilityRequirementTactile = painSensitivity;
				ref HoleDifficulty reference227 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference228 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference228.favorabilityRequirementExposure = capacidad3);
				reference227.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference229 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference230 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementCoital = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference230.favorabilityRequirementCoital = capacidad3);
				reference229.favorabilityRequirementCoital = painSensitivity;
				break;
			}
			case Interpretacion.Capacidad.low:
			{
				completa.interpretacionDeGustos.deseoByVisual = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.deseoByVerbal = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.deseoByTouch = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.deseoByExposure = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.deseoByCoital = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.deseoGainIndirecto = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.corruptionByDesires = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.deseosResiliance = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorPervertidos = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorTimidos = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorAutistas = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorHumildad = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorGordos = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorViejos = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorDelgados = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorConfiados = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorPatanes = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorIntelectuales = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorDinero = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorMusculosos = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.gustoPorJovenes = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.patience = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.estandaresAltos = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.traits.honest = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.traits.exhibitionist = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.traits.optimistic = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.traits.submissive = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.traits.passive = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.traits.masochist = Interpretacion.Capacidad.high;
				ref SkinDifficulty reference139 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference140 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference141 = ref completa.interpretacionDeBodySkin.difficulty;
				Interpretacion.Capacidad capacidad = (completa.interpretacionDeAss.difficulty.painSensitivity = Interpretacion.Capacidad.low);
				Interpretacion.Capacidad capacidad3 = (reference141.painSensitivity = capacidad);
				Interpretacion.Capacidad painSensitivity = (reference140.painSensitivity = capacidad3);
				reference139.painSensitivity = painSensitivity;
				ref SkinDifficulty reference142 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference143 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference144 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureSensitivity = Interpretacion.Capacidad.high);
				capacidad3 = (reference144.pleasureSensitivity = capacidad);
				painSensitivity = (reference143.pleasureSensitivity = capacidad3);
				reference142.pleasureSensitivity = painSensitivity;
				ref SkinDifficulty reference145 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference146 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference147 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.painGain = Interpretacion.Capacidad.low);
				capacidad3 = (reference147.painGain = capacidad);
				painSensitivity = (reference146.painGain = capacidad3);
				reference145.painGain = painSensitivity;
				ref SkinDifficulty reference148 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference149 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference150 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureGain = Interpretacion.Capacidad.high);
				capacidad3 = (reference150.pleasureGain = capacidad);
				painSensitivity = (reference149.pleasureGain = capacidad3);
				reference148.pleasureGain = painSensitivity;
				ref SkinDifficulty reference151 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference152 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference153 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.anoyanceGain = Interpretacion.Capacidad.low);
				capacidad3 = (reference153.anoyanceGain = capacidad);
				painSensitivity = (reference152.anoyanceGain = capacidad3);
				reference151.anoyanceGain = painSensitivity;
				ref SkinDifficulty reference154 = ref completa.interpretacionDeSenos.difficulty;
				painSensitivity = (completa.interpretacionDeAss.difficulty.maxPleasure = Interpretacion.Capacidad.high);
				reference154.maxPleasure = painSensitivity;
				ref SkinDifficulty reference155 = ref completa.interpretacionDeFacialSkin.difficulty;
				painSensitivity = (completa.interpretacionDeBodySkin.difficulty.maxPleasure = Interpretacion.Capacidad.high);
				reference155.maxPleasure = painSensitivity;
				ref SkinDifficulty reference156 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference157 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference158 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.low);
				capacidad3 = (reference158.favorabilityRequirementVisual = capacidad);
				painSensitivity = (reference157.favorabilityRequirementVisual = capacidad3);
				reference156.favorabilityRequirementVisual = painSensitivity;
				ref SkinDifficulty reference159 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference160 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference161 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.low);
				capacidad3 = (reference161.favorabilityRequirementTactile = capacidad);
				painSensitivity = (reference160.favorabilityRequirementTactile = capacidad3);
				reference159.favorabilityRequirementTactile = painSensitivity;
				ref SkinDifficulty reference162 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference163 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference164 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.low);
				capacidad3 = (reference164.favorabilityRequirementExposure = capacidad);
				painSensitivity = (reference163.favorabilityRequirementExposure = capacidad3);
				reference162.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference165 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference166 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painSensitivity = Interpretacion.Capacidad.low);
				painSensitivity = (reference166.painSensitivity = capacidad3);
				reference165.painSensitivity = painSensitivity;
				ref HoleDifficulty reference167 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference168 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureSensitivity = Interpretacion.Capacidad.high);
				painSensitivity = (reference168.pleasureSensitivity = capacidad3);
				reference167.pleasureSensitivity = painSensitivity;
				ref HoleDifficulty reference169 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference170 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painGain = Interpretacion.Capacidad.low);
				painSensitivity = (reference170.painGain = capacidad3);
				reference169.painGain = painSensitivity;
				ref HoleDifficulty reference171 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference172 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureGain = Interpretacion.Capacidad.high);
				painSensitivity = (reference172.pleasureGain = capacidad3);
				reference171.pleasureGain = painSensitivity;
				ref HoleDifficulty reference173 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference174 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.anoyanceGain = Interpretacion.Capacidad.low);
				painSensitivity = (reference174.anoyanceGain = capacidad3);
				reference173.anoyanceGain = painSensitivity;
				ref HoleDifficulty reference175 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference176 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.maxPleasure = Interpretacion.Capacidad.medium);
				painSensitivity = (reference176.maxPleasure = capacidad3);
				reference175.maxPleasure = painSensitivity;
				ref HoleDifficulty reference177 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference178 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.low);
				painSensitivity = (reference178.favorabilityRequirementVisual = capacidad3);
				reference177.favorabilityRequirementVisual = painSensitivity;
				ref HoleDifficulty reference179 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference180 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.low);
				painSensitivity = (reference180.favorabilityRequirementTactile = capacidad3);
				reference179.favorabilityRequirementTactile = painSensitivity;
				ref HoleDifficulty reference181 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference182 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.low);
				painSensitivity = (reference182.favorabilityRequirementExposure = capacidad3);
				reference181.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference183 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference184 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementCoital = Interpretacion.Capacidad.low);
				painSensitivity = (reference184.favorabilityRequirementCoital = capacidad3);
				reference183.favorabilityRequirementCoital = painSensitivity;
				break;
			}
			case Interpretacion.Capacidad.medium:
			{
				completa.interpretacionDeGustos.deseoByVisual = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.deseoByVerbal = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.deseoByTouch = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.deseoByExposure = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.deseoByCoital = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.deseoGainIndirecto = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.corruptionByDesires = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.deseosResiliance = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorPervertidos = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorTimidos = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorAutistas = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorHumildad = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorGordos = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorViejos = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorDelgados = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorConfiados = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorPatanes = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorIntelectuales = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorDinero = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorMusculosos = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.gustoPorJovenes = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.patience = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.estandaresAltos = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.traits.honest = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.traits.exhibitionist = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.traits.optimistic = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.traits.submissive = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.traits.passive = Interpretacion.Capacidad.medium;
				completa.interpretacionDePersonalidad.traits.masochist = Interpretacion.Capacidad.medium;
				ref SkinDifficulty reference93 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference94 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference95 = ref completa.interpretacionDeBodySkin.difficulty;
				Interpretacion.Capacidad capacidad = (completa.interpretacionDeAss.difficulty.painSensitivity = Interpretacion.Capacidad.medium);
				Interpretacion.Capacidad capacidad3 = (reference95.painSensitivity = capacidad);
				Interpretacion.Capacidad painSensitivity = (reference94.painSensitivity = capacidad3);
				reference93.painSensitivity = painSensitivity;
				ref SkinDifficulty reference96 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference97 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference98 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureSensitivity = Interpretacion.Capacidad.medium);
				capacidad3 = (reference98.pleasureSensitivity = capacidad);
				painSensitivity = (reference97.pleasureSensitivity = capacidad3);
				reference96.pleasureSensitivity = painSensitivity;
				ref SkinDifficulty reference99 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference100 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference101 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.painGain = Interpretacion.Capacidad.medium);
				capacidad3 = (reference101.painGain = capacidad);
				painSensitivity = (reference100.painGain = capacidad3);
				reference99.painGain = painSensitivity;
				ref SkinDifficulty reference102 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference103 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference104 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureGain = Interpretacion.Capacidad.medium);
				capacidad3 = (reference104.pleasureGain = capacidad);
				painSensitivity = (reference103.pleasureGain = capacidad3);
				reference102.pleasureGain = painSensitivity;
				ref SkinDifficulty reference105 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference106 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference107 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.anoyanceGain = Interpretacion.Capacidad.medium);
				capacidad3 = (reference107.anoyanceGain = capacidad);
				painSensitivity = (reference106.anoyanceGain = capacidad3);
				reference105.anoyanceGain = painSensitivity;
				ref SkinDifficulty reference108 = ref completa.interpretacionDeSenos.difficulty;
				painSensitivity = (completa.interpretacionDeAss.difficulty.maxPleasure = Interpretacion.Capacidad.medium);
				reference108.maxPleasure = painSensitivity;
				ref SkinDifficulty reference109 = ref completa.interpretacionDeFacialSkin.difficulty;
				painSensitivity = (completa.interpretacionDeBodySkin.difficulty.maxPleasure = Interpretacion.Capacidad.medium);
				reference109.maxPleasure = painSensitivity;
				ref SkinDifficulty reference110 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference111 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference112 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.medium);
				capacidad3 = (reference112.favorabilityRequirementVisual = capacidad);
				painSensitivity = (reference111.favorabilityRequirementVisual = capacidad3);
				reference110.favorabilityRequirementVisual = painSensitivity;
				ref SkinDifficulty reference113 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference114 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference115 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.medium);
				capacidad3 = (reference115.favorabilityRequirementTactile = capacidad);
				painSensitivity = (reference114.favorabilityRequirementTactile = capacidad3);
				reference113.favorabilityRequirementTactile = painSensitivity;
				ref SkinDifficulty reference116 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference117 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference118 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.medium);
				capacidad3 = (reference118.favorabilityRequirementExposure = capacidad);
				painSensitivity = (reference117.favorabilityRequirementExposure = capacidad3);
				reference116.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference119 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference120 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painSensitivity = Interpretacion.Capacidad.medium);
				painSensitivity = (reference120.painSensitivity = capacidad3);
				reference119.painSensitivity = painSensitivity;
				ref HoleDifficulty reference121 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference122 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureSensitivity = Interpretacion.Capacidad.medium);
				painSensitivity = (reference122.pleasureSensitivity = capacidad3);
				reference121.pleasureSensitivity = painSensitivity;
				ref HoleDifficulty reference123 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference124 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painGain = Interpretacion.Capacidad.medium);
				painSensitivity = (reference124.painGain = capacidad3);
				reference123.painGain = painSensitivity;
				ref HoleDifficulty reference125 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference126 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureGain = Interpretacion.Capacidad.medium);
				painSensitivity = (reference126.pleasureGain = capacidad3);
				reference125.pleasureGain = painSensitivity;
				ref HoleDifficulty reference127 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference128 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.anoyanceGain = Interpretacion.Capacidad.medium);
				painSensitivity = (reference128.anoyanceGain = capacidad3);
				reference127.anoyanceGain = painSensitivity;
				ref HoleDifficulty reference129 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference130 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.maxPleasure = Interpretacion.Capacidad.medium);
				painSensitivity = (reference130.maxPleasure = capacidad3);
				reference129.maxPleasure = painSensitivity;
				ref HoleDifficulty reference131 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference132 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.medium);
				painSensitivity = (reference132.favorabilityRequirementVisual = capacidad3);
				reference131.favorabilityRequirementVisual = painSensitivity;
				ref HoleDifficulty reference133 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference134 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.medium);
				painSensitivity = (reference134.favorabilityRequirementTactile = capacidad3);
				reference133.favorabilityRequirementTactile = painSensitivity;
				ref HoleDifficulty reference135 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference136 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.medium);
				painSensitivity = (reference136.favorabilityRequirementExposure = capacidad3);
				reference135.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference137 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference138 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementCoital = Interpretacion.Capacidad.medium);
				painSensitivity = (reference138.favorabilityRequirementCoital = capacidad3);
				reference137.favorabilityRequirementCoital = painSensitivity;
				break;
			}
			case Interpretacion.Capacidad.high:
			{
				completa.interpretacionDeGustos.deseoByVisual = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.deseoByVerbal = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.deseoByTouch = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.deseoByExposure = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.deseoByCoital = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.deseoGainIndirecto = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.corruptionByDesires = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.deseosResiliance = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorPervertidos = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorTimidos = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorAutistas = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorHumildad = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorGordos = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorViejos = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorDelgados = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorConfiados = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorPatanes = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorIntelectuales = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorDinero = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorMusculosos = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.gustoPorJovenes = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.patience = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.estandaresAltos = Interpretacion.Capacidad.high;
				completa.interpretacionDePersonalidad.traits.honest = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.traits.exhibitionist = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.traits.optimistic = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.traits.submissive = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.traits.passive = Interpretacion.Capacidad.low;
				completa.interpretacionDePersonalidad.traits.masochist = Interpretacion.Capacidad.low;
				ref SkinDifficulty reference47 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference48 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference49 = ref completa.interpretacionDeBodySkin.difficulty;
				Interpretacion.Capacidad capacidad = (completa.interpretacionDeAss.difficulty.painSensitivity = Interpretacion.Capacidad.high);
				Interpretacion.Capacidad capacidad3 = (reference49.painSensitivity = capacidad);
				Interpretacion.Capacidad painSensitivity = (reference48.painSensitivity = capacidad3);
				reference47.painSensitivity = painSensitivity;
				ref SkinDifficulty reference50 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference51 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference52 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureSensitivity = Interpretacion.Capacidad.low);
				capacidad3 = (reference52.pleasureSensitivity = capacidad);
				painSensitivity = (reference51.pleasureSensitivity = capacidad3);
				reference50.pleasureSensitivity = painSensitivity;
				ref SkinDifficulty reference53 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference54 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference55 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.painGain = Interpretacion.Capacidad.high);
				capacidad3 = (reference55.painGain = capacidad);
				painSensitivity = (reference54.painGain = capacidad3);
				reference53.painGain = painSensitivity;
				ref SkinDifficulty reference56 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference57 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference58 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureGain = Interpretacion.Capacidad.low);
				capacidad3 = (reference58.pleasureGain = capacidad);
				painSensitivity = (reference57.pleasureGain = capacidad3);
				reference56.pleasureGain = painSensitivity;
				ref SkinDifficulty reference59 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference60 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference61 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.anoyanceGain = Interpretacion.Capacidad.high);
				capacidad3 = (reference61.anoyanceGain = capacidad);
				painSensitivity = (reference60.anoyanceGain = capacidad3);
				reference59.anoyanceGain = painSensitivity;
				ref SkinDifficulty reference62 = ref completa.interpretacionDeSenos.difficulty;
				painSensitivity = (completa.interpretacionDeAss.difficulty.maxPleasure = Interpretacion.Capacidad.medium);
				reference62.maxPleasure = painSensitivity;
				ref SkinDifficulty reference63 = ref completa.interpretacionDeFacialSkin.difficulty;
				painSensitivity = (completa.interpretacionDeBodySkin.difficulty.maxPleasure = Interpretacion.Capacidad.low);
				reference63.maxPleasure = painSensitivity;
				ref SkinDifficulty reference64 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference65 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference66 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.high);
				capacidad3 = (reference66.favorabilityRequirementVisual = capacidad);
				painSensitivity = (reference65.favorabilityRequirementVisual = capacidad3);
				reference64.favorabilityRequirementVisual = painSensitivity;
				ref SkinDifficulty reference67 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference68 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference69 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.high);
				capacidad3 = (reference69.favorabilityRequirementTactile = capacidad);
				painSensitivity = (reference68.favorabilityRequirementTactile = capacidad3);
				reference67.favorabilityRequirementTactile = painSensitivity;
				ref SkinDifficulty reference70 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference71 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference72 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.high);
				capacidad3 = (reference72.favorabilityRequirementExposure = capacidad);
				painSensitivity = (reference71.favorabilityRequirementExposure = capacidad3);
				reference70.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference73 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference74 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painSensitivity = Interpretacion.Capacidad.high);
				painSensitivity = (reference74.painSensitivity = capacidad3);
				reference73.painSensitivity = painSensitivity;
				ref HoleDifficulty reference75 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference76 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureSensitivity = Interpretacion.Capacidad.low);
				painSensitivity = (reference76.pleasureSensitivity = capacidad3);
				reference75.pleasureSensitivity = painSensitivity;
				ref HoleDifficulty reference77 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference78 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painGain = Interpretacion.Capacidad.high);
				painSensitivity = (reference78.painGain = capacidad3);
				reference77.painGain = painSensitivity;
				ref HoleDifficulty reference79 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference80 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureGain = Interpretacion.Capacidad.low);
				painSensitivity = (reference80.pleasureGain = capacidad3);
				reference79.pleasureGain = painSensitivity;
				ref HoleDifficulty reference81 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference82 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.anoyanceGain = Interpretacion.Capacidad.high);
				painSensitivity = (reference82.anoyanceGain = capacidad3);
				reference81.anoyanceGain = painSensitivity;
				ref HoleDifficulty reference83 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference84 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.maxPleasure = Interpretacion.Capacidad.medium);
				painSensitivity = (reference84.maxPleasure = capacidad3);
				reference83.maxPleasure = painSensitivity;
				ref HoleDifficulty reference85 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference86 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.high);
				painSensitivity = (reference86.favorabilityRequirementVisual = capacidad3);
				reference85.favorabilityRequirementVisual = painSensitivity;
				ref HoleDifficulty reference87 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference88 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.high);
				painSensitivity = (reference88.favorabilityRequirementTactile = capacidad3);
				reference87.favorabilityRequirementTactile = painSensitivity;
				ref HoleDifficulty reference89 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference90 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.high);
				painSensitivity = (reference90.favorabilityRequirementExposure = capacidad3);
				reference89.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference91 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference92 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementCoital = Interpretacion.Capacidad.high);
				painSensitivity = (reference92.favorabilityRequirementCoital = capacidad3);
				reference91.favorabilityRequirementCoital = painSensitivity;
				break;
			}
			case Interpretacion.Capacidad.veryHigh:
			{
				completa.interpretacionDeGustos.deseoByVisual = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.deseoByVerbal = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.deseoByTouch = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.deseoByExposure = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.deseoByCoital = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.deseoGainIndirecto = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.corruptionByDesires = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.deseosResiliance = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorPervertidos = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorTimidos = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorAutistas = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorHumildad = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorGordos = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorViejos = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorDelgados = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorConfiados = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorPatanes = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorIntelectuales = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorDinero = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorMusculosos = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.gustoPorJovenes = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.patience = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.estandaresAltos = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDePersonalidad.traits.honest = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.traits.exhibitionist = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.traits.optimistic = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.traits.submissive = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.traits.passive = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDePersonalidad.traits.masochist = Interpretacion.Capacidad.veryLow;
				ref SkinDifficulty reference = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference2 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference3 = ref completa.interpretacionDeBodySkin.difficulty;
				Interpretacion.Capacidad capacidad = (completa.interpretacionDeAss.difficulty.painSensitivity = Interpretacion.Capacidad.veryHigh);
				Interpretacion.Capacidad capacidad3 = (reference3.painSensitivity = capacidad);
				Interpretacion.Capacidad painSensitivity = (reference2.painSensitivity = capacidad3);
				reference.painSensitivity = painSensitivity;
				ref SkinDifficulty reference4 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference5 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference6 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureSensitivity = Interpretacion.Capacidad.veryLow);
				capacidad3 = (reference6.pleasureSensitivity = capacidad);
				painSensitivity = (reference5.pleasureSensitivity = capacidad3);
				reference4.pleasureSensitivity = painSensitivity;
				ref SkinDifficulty reference7 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference8 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference9 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.painGain = Interpretacion.Capacidad.veryHigh);
				capacidad3 = (reference9.painGain = capacidad);
				painSensitivity = (reference8.painGain = capacidad3);
				reference7.painGain = painSensitivity;
				ref SkinDifficulty reference10 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference11 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference12 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.pleasureGain = Interpretacion.Capacidad.veryLow);
				capacidad3 = (reference12.pleasureGain = capacidad);
				painSensitivity = (reference11.pleasureGain = capacidad3);
				reference10.pleasureGain = painSensitivity;
				ref SkinDifficulty reference13 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference14 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference15 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.anoyanceGain = Interpretacion.Capacidad.veryHigh);
				capacidad3 = (reference15.anoyanceGain = capacidad);
				painSensitivity = (reference14.anoyanceGain = capacidad3);
				reference13.anoyanceGain = painSensitivity;
				ref SkinDifficulty reference16 = ref completa.interpretacionDeSenos.difficulty;
				painSensitivity = (completa.interpretacionDeAss.difficulty.maxPleasure = Interpretacion.Capacidad.low);
				reference16.maxPleasure = painSensitivity;
				ref SkinDifficulty reference17 = ref completa.interpretacionDeFacialSkin.difficulty;
				painSensitivity = (completa.interpretacionDeBodySkin.difficulty.maxPleasure = Interpretacion.Capacidad.veryLow);
				reference17.maxPleasure = painSensitivity;
				ref SkinDifficulty reference18 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference19 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference20 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.veryHigh);
				capacidad3 = (reference20.favorabilityRequirementVisual = capacidad);
				painSensitivity = (reference19.favorabilityRequirementVisual = capacidad3);
				reference18.favorabilityRequirementVisual = painSensitivity;
				ref SkinDifficulty reference21 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference22 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference23 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.veryHigh);
				capacidad3 = (reference23.favorabilityRequirementTactile = capacidad);
				painSensitivity = (reference22.favorabilityRequirementTactile = capacidad3);
				reference21.favorabilityRequirementTactile = painSensitivity;
				ref SkinDifficulty reference24 = ref completa.interpretacionDeSenos.difficulty;
				ref SkinDifficulty reference25 = ref completa.interpretacionDeFacialSkin.difficulty;
				ref SkinDifficulty reference26 = ref completa.interpretacionDeBodySkin.difficulty;
				capacidad = (completa.interpretacionDeAss.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.veryHigh);
				capacidad3 = (reference26.favorabilityRequirementExposure = capacidad);
				painSensitivity = (reference25.favorabilityRequirementExposure = capacidad3);
				reference24.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference27 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference28 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painSensitivity = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference28.painSensitivity = capacidad3);
				reference27.painSensitivity = painSensitivity;
				ref HoleDifficulty reference29 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference30 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureSensitivity = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference30.pleasureSensitivity = capacidad3);
				reference29.pleasureSensitivity = painSensitivity;
				ref HoleDifficulty reference31 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference32 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.painGain = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference32.painGain = capacidad3);
				reference31.painGain = painSensitivity;
				ref HoleDifficulty reference33 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference34 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.pleasureGain = Interpretacion.Capacidad.veryLow);
				painSensitivity = (reference34.pleasureGain = capacidad3);
				reference33.pleasureGain = painSensitivity;
				ref HoleDifficulty reference35 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference36 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.anoyanceGain = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference36.anoyanceGain = capacidad3);
				reference35.anoyanceGain = painSensitivity;
				ref HoleDifficulty reference37 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference38 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.maxPleasure = Interpretacion.Capacidad.low);
				painSensitivity = (reference38.maxPleasure = capacidad3);
				reference37.maxPleasure = painSensitivity;
				ref HoleDifficulty reference39 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference40 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementVisual = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference40.favorabilityRequirementVisual = capacidad3);
				reference39.favorabilityRequirementVisual = painSensitivity;
				ref HoleDifficulty reference41 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference42 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementTactile = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference42.favorabilityRequirementTactile = capacidad3);
				reference41.favorabilityRequirementTactile = painSensitivity;
				ref HoleDifficulty reference43 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference44 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementExposure = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference44.favorabilityRequirementExposure = capacidad3);
				reference43.favorabilityRequirementExposure = painSensitivity;
				ref HoleDifficulty reference45 = ref completa.interpretacionDeMouth.difficulty;
				ref HoleDifficulty reference46 = ref completa.interpretacionDeVag.difficulty;
				capacidad3 = (completa.interpretacionDeAnus.difficulty.favorabilityRequirementCoital = Interpretacion.Capacidad.veryHigh);
				painSensitivity = (reference46.favorabilityRequirementCoital = capacidad3);
				reference45.favorabilityRequirementCoital = painSensitivity;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(difficulty.ToString());
			}
			switch (personalityType)
			{
			case Interpretacion.PersonalidadType.respectful:
				completa.interpretacionDePersonalidad.traits.respectful = Interpretacion.Capacidad.veryHigh;
				break;
			case Interpretacion.PersonalidadType.perverted:
				completa.interpretacionDePersonalidad.traits.perverted = Interpretacion.Capacidad.veryHigh;
				break;
			case Interpretacion.PersonalidadType.shy:
				completa.interpretacionDePersonalidad.traits.shy = Interpretacion.Capacidad.veryHigh;
				break;
			case Interpretacion.PersonalidadType.rude:
				completa.interpretacionDePersonalidad.traits.rude = Interpretacion.Capacidad.veryHigh;
				break;
			case Interpretacion.PersonalidadType.extroverted:
				completa.interpretacionDePersonalidad.traits.extroverted = Interpretacion.Capacidad.veryHigh;
				break;
			default:
				throw new ArgumentOutOfRangeException(personalityType.ToString());
			case Interpretacion.PersonalidadType.none:
				break;
			}
			switch (vagExperience)
			{
			case Interpretacion.Capacidad.veryLow:
				completa.interpretacionDeGustos.crotchInitial = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeGustos.crotchGain = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.dispuestaARiding = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeVag.anchura = Interpretacion.Tightness.veryTight;
				completa.interpretacionDeVag.profundidad = Interpretacion.HoleDepth.veryNarrow;
				completa.interpretacionDeVag.lipsOpening = Interpretacion.Opening.veryClosed;
				completa.interpretacionDeVag.outerLabiaThickness = Interpretacion.Thickness.veryNarrow;
				completa.interpretacionDeVag.outerLabiaFat = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeVag.clitLength = Interpretacion.Length.veryShort;
				completa.interpretacionDeVag.clitExtrude = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeVag.innerLabiaThickness = Interpretacion.Thickness.veryNarrow;
				break;
			case Interpretacion.Capacidad.low:
				completa.interpretacionDeGustos.crotchInitial = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeGustos.crotchGain = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.dispuestaARiding = Interpretacion.Capacidad.low;
				completa.interpretacionDeVag.anchura = Interpretacion.Tightness.tight;
				completa.interpretacionDeVag.profundidad = Interpretacion.HoleDepth.narrow;
				completa.interpretacionDeVag.lipsOpening = Interpretacion.Opening.closed;
				completa.interpretacionDeVag.outerLabiaThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeVag.outerLabiaFat = Interpretacion.Capacidad.low;
				completa.interpretacionDeVag.clitLength = Interpretacion.Length.@short;
				completa.interpretacionDeVag.clitExtrude = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeVag.innerLabiaThickness = Interpretacion.Thickness.narrow;
				break;
			case Interpretacion.Capacidad.medium:
				completa.interpretacionDeGustos.crotchInitial = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeGustos.crotchGain = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.dispuestaARiding = Interpretacion.Capacidad.medium;
				completa.interpretacionDeVag.anchura = Interpretacion.Tightness.normal;
				completa.interpretacionDeVag.profundidad = Interpretacion.HoleDepth.normal;
				completa.interpretacionDeVag.lipsOpening = Interpretacion.Opening.normal;
				completa.interpretacionDeVag.outerLabiaThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeVag.outerLabiaFat = Interpretacion.Capacidad.medium;
				completa.interpretacionDeVag.clitLength = Interpretacion.Length.normal;
				completa.interpretacionDeVag.clitExtrude = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeVag.innerLabiaThickness = Interpretacion.Thickness.normal;
				break;
			case Interpretacion.Capacidad.high:
				completa.interpretacionDeGustos.crotchInitial = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeGustos.crotchGain = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.dispuestaARiding = Interpretacion.Capacidad.high;
				completa.interpretacionDeVag.anchura = Interpretacion.Tightness.loose;
				completa.interpretacionDeVag.profundidad = Interpretacion.HoleDepth.deep;
				completa.interpretacionDeVag.lipsOpening = Interpretacion.Opening.open;
				completa.interpretacionDeVag.outerLabiaThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeVag.outerLabiaFat = Interpretacion.Capacidad.high;
				completa.interpretacionDeVag.clitLength = Interpretacion.Length.@long;
				completa.interpretacionDeVag.clitExtrude = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeVag.innerLabiaThickness = Interpretacion.Thickness.thick;
				break;
			case Interpretacion.Capacidad.veryHigh:
				completa.interpretacionDeGustos.crotchInitial = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeGustos.crotchGain = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.dispuestaARiding = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeVag.anchura = Interpretacion.Tightness.veryLoose;
				completa.interpretacionDeVag.profundidad = Interpretacion.HoleDepth.veryDeep;
				completa.interpretacionDeVag.lipsOpening = Interpretacion.Opening.veryOpen;
				completa.interpretacionDeVag.outerLabiaThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeVag.outerLabiaFat = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeVag.clitLength = Interpretacion.Length.veryLong;
				completa.interpretacionDeVag.clitExtrude = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeVag.innerLabiaThickness = Interpretacion.Thickness.veryThick;
				break;
			default:
				throw new ArgumentOutOfRangeException(vagExperience.ToString());
			}
			switch (anusExperience)
			{
			case Interpretacion.Capacidad.veryLow:
				completa.interpretacionDeGustos.assInitial = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeGustos.assGain = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.dispuestaARidingAnal = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeAnus.size = Interpretacion.Size.verySmall;
				completa.interpretacionDeAnus.opening = Interpretacion.Opening.veryClosed;
				completa.interpretacionDeAnus.profundidad = Interpretacion.HoleDepth.veryNarrow;
				completa.interpretacionDeAnus.anchura = Interpretacion.Tightness.veryTight;
				break;
			case Interpretacion.Capacidad.low:
				completa.interpretacionDeGustos.assInitial = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeGustos.assGain = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.dispuestaARidingAnal = Interpretacion.Capacidad.low;
				completa.interpretacionDeAnus.size = Interpretacion.Size.small;
				completa.interpretacionDeAnus.opening = Interpretacion.Opening.closed;
				completa.interpretacionDeAnus.profundidad = Interpretacion.HoleDepth.narrow;
				completa.interpretacionDeAnus.anchura = Interpretacion.Tightness.tight;
				break;
			case Interpretacion.Capacidad.medium:
				completa.interpretacionDeGustos.assInitial = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeGustos.assGain = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.dispuestaARidingAnal = Interpretacion.Capacidad.medium;
				completa.interpretacionDeAnus.size = Interpretacion.Size.normal;
				completa.interpretacionDeAnus.opening = Interpretacion.Opening.normal;
				completa.interpretacionDeAnus.profundidad = Interpretacion.HoleDepth.normal;
				completa.interpretacionDeAnus.anchura = Interpretacion.Tightness.normal;
				break;
			case Interpretacion.Capacidad.high:
				completa.interpretacionDeGustos.assInitial = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeGustos.assGain = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.dispuestaARidingAnal = Interpretacion.Capacidad.high;
				completa.interpretacionDeAnus.size = Interpretacion.Size.large;
				completa.interpretacionDeAnus.opening = Interpretacion.Opening.open;
				completa.interpretacionDeAnus.profundidad = Interpretacion.HoleDepth.deep;
				completa.interpretacionDeAnus.anchura = Interpretacion.Tightness.loose;
				break;
			case Interpretacion.Capacidad.veryHigh:
				completa.interpretacionDeGustos.assInitial = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeGustos.assGain = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.dispuestaARidingAnal = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeAnus.size = Interpretacion.Size.veryLarge;
				completa.interpretacionDeAnus.opening = Interpretacion.Opening.veryOpen;
				completa.interpretacionDeAnus.profundidad = Interpretacion.HoleDepth.veryDeep;
				completa.interpretacionDeAnus.anchura = Interpretacion.Tightness.veryLoose;
				break;
			default:
				throw new ArgumentOutOfRangeException(anusExperience.ToString());
			}
			switch (mouthExperience)
			{
			case Interpretacion.Capacidad.veryLow:
				completa.interpretacionDeGustos.facialInitial = Interpretacion.CantidadNoContable.veryLittle;
				completa.interpretacionDeGustos.facialGain = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeGustos.dispuestaAChupar = Interpretacion.Capacidad.veryLow;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.thin;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.narrow;
				completa.interpretacionDeMouth.profundidad = Interpretacion.HoleDepth.veryNarrow;
				completa.interpretacionDeMouth.anchura = Interpretacion.Tightness.veryTight;
				break;
			case Interpretacion.Capacidad.low:
				completa.interpretacionDeGustos.facialInitial = Interpretacion.CantidadNoContable.little;
				completa.interpretacionDeGustos.facialGain = Interpretacion.Capacidad.low;
				completa.interpretacionDeGustos.dispuestaAChupar = Interpretacion.Capacidad.low;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.normal;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeMouth.profundidad = Interpretacion.HoleDepth.narrow;
				completa.interpretacionDeMouth.anchura = Interpretacion.Tightness.tight;
				break;
			case Interpretacion.Capacidad.medium:
				completa.interpretacionDeGustos.facialInitial = Interpretacion.CantidadNoContable.some;
				completa.interpretacionDeGustos.facialGain = Interpretacion.Capacidad.medium;
				completa.interpretacionDeGustos.dispuestaAChupar = Interpretacion.Capacidad.medium;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.normal;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.normal;
				completa.interpretacionDeMouth.profundidad = Interpretacion.HoleDepth.normal;
				completa.interpretacionDeMouth.anchura = Interpretacion.Tightness.normal;
				break;
			case Interpretacion.Capacidad.high:
				completa.interpretacionDeGustos.facialInitial = Interpretacion.CantidadNoContable.aLot;
				completa.interpretacionDeGustos.facialGain = Interpretacion.Capacidad.high;
				completa.interpretacionDeGustos.dispuestaAChupar = Interpretacion.Capacidad.high;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.wide;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.thick;
				completa.interpretacionDeMouth.profundidad = Interpretacion.HoleDepth.deep;
				completa.interpretacionDeMouth.anchura = Interpretacion.Tightness.loose;
				break;
			case Interpretacion.Capacidad.veryHigh:
				completa.interpretacionDeGustos.facialInitial = Interpretacion.CantidadNoContable.tooMuch;
				completa.interpretacionDeGustos.facialGain = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeGustos.dispuestaAChupar = Interpretacion.Capacidad.veryHigh;
				completa.interpretacionDeMouth.width = Interpretacion.Amplitude.veryWide;
				completa.interpretacionDeMouth.upperLipThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeMouth.lowerLipThickness = Interpretacion.Thickness.veryThick;
				completa.interpretacionDeMouth.profundidad = Interpretacion.HoleDepth.veryDeep;
				completa.interpretacionDeMouth.anchura = Interpretacion.Tightness.veryLoose;
				break;
			default:
				throw new ArgumentOutOfRangeException(mouthExperience.ToString());
			}
		}
	}
}
