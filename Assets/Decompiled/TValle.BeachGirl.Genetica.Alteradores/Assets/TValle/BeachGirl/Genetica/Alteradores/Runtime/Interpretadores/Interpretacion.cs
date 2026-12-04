using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class Interpretacion
	{
		public enum CantidadContable
		{
			[LabelLocalizado("too few", "US")]
			tooFew = -2,
			[LabelLocalizado("few", "US")]
			few,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("many", "US")]
			many,
			[LabelLocalizado("too many", "US")]
			tooMany
		}

		public enum CantidadNoContable
		{
			[LabelLocalizado("very little", "US")]
			veryLittle = -2,
			[LabelLocalizado("little", "US")]
			little,
			[LabelLocalizado("some amount", "US")]
			some,
			[LabelLocalizado("a lot", "US")]
			aLot,
			[LabelLocalizado("too much", "US")]
			tooMuch
		}

		public enum Capacidad
		{
			[LabelLocalizado("very low", "US")]
			veryLow = -2,
			[LabelLocalizado("low", "US")]
			low,
			[LabelLocalizado("medium", "US")]
			medium,
			[LabelLocalizado("high", "US")]
			high,
			[LabelLocalizado("very high", "US")]
			veryHigh
		}

		public enum AngleDirection
		{
			[LabelLocalizado("very downwards", "US")]
			veryDownwards = -2,
			[LabelLocalizado("downwards", "US")]
			downwards,
			[LabelLocalizado("medium", "US")]
			medium,
			[LabelLocalizado("upwards", "US")]
			upwards,
			[LabelLocalizado("very upwards", "US")]
			veryUpwards
		}

		public enum Tono
		{
			[LabelLocalizado("very dark", "US")]
			veryDark = -2,
			[LabelLocalizado("dark", "US")]
			dark,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("light", "US")]
			light,
			[LabelLocalizado("very light", "US")]
			veryLight
		}

		public enum Size
		{
			[LabelLocalizado("very small", "US")]
			verySmall = -2,
			[LabelLocalizado("small", "US")]
			small,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("large", "US")]
			large,
			[LabelLocalizado("very large", "US")]
			veryLarge
		}

		public enum Tightness
		{
			[LabelLocalizado("very loose", "US")]
			veryLoose = -2,
			[LabelLocalizado("loose", "US")]
			loose,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("tight", "US")]
			tight,
			[LabelLocalizado("very tight", "US")]
			veryTight
		}

		public enum Depth
		{
			[LabelLocalizado("very shallow", "US")]
			veryShallow = -2,
			[LabelLocalizado("shallow", "US")]
			shallow,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("deep", "US")]
			deep,
			[LabelLocalizado("very deep", "US")]
			veryDeep
		}

		public enum HoleDepth
		{
			[LabelLocalizado("very narrow", "US")]
			veryNarrow = -2,
			[LabelLocalizado("narrow", "US")]
			narrow,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("deep", "US")]
			deep,
			[LabelLocalizado("very deep", "US")]
			veryDeep
		}

		public enum Height
		{
			[LabelLocalizado("very short", "US")]
			veryShort = -2,
			[LabelLocalizado("short", "US")]
			@short,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("tall", "US")]
			tall,
			[LabelLocalizado("very tall", "US")]
			veryTall
		}

		public enum Thickness
		{
			[LabelLocalizado("very narrow", "US")]
			veryNarrow = -2,
			[LabelLocalizado("narrow", "US")]
			narrow,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("thick", "US")]
			thick,
			[LabelLocalizado("very thick", "US")]
			veryThick
		}

		public enum Length
		{
			[LabelLocalizado("very short", "US")]
			veryShort = -2,
			[LabelLocalizado("short", "US")]
			@short,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("long", "US")]
			@long,
			[LabelLocalizado("very long", "US")]
			veryLong
		}

		public enum Distance
		{
			[LabelLocalizado("very close. ", "US")]
			veryClose = -2,
			[LabelLocalizado("close", "US")]
			close,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("distant", "US")]
			distant,
			[LabelLocalizado("far distant", "US")]
			veryDistant
		}

		public enum Opening
		{
			[LabelLocalizado("very closed", "US")]
			veryClosed = -2,
			[LabelLocalizado("closed", "US")]
			closed,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("open", "US")]
			open,
			[LabelLocalizado("very open", "US")]
			veryOpen
		}

		public enum Clarity
		{
			[LabelLocalizado("very dark", "US")]
			veryDark = -2,
			[LabelLocalizado("dark", "US")]
			dark,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("light", "US")]
			light,
			[LabelLocalizado("very light", "US")]
			veryLight
		}

		public enum Amplitude
		{
			[LabelLocalizado("very thin", "US")]
			veryThin = -2,
			[LabelLocalizado("thin", "US")]
			thin,
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("wide", "US")]
			wide,
			[LabelLocalizado("very wide", "US")]
			veryWide
		}

		public enum SkinTone
		{
			[LabelLocalizado("Light Pale", "US")]
			lightPale,
			[LabelLocalizado("Pale", "US")]
			pale,
			[LabelLocalizado("Olive", "US")]
			olive,
			[LabelLocalizado("Reddish", "US")]
			reddish,
			[LabelLocalizado("Pale Dark", "US")]
			paleDark,
			[LabelLocalizado("Brown", "US")]
			brown,
			[LabelLocalizado("Dark Reddish", "US")]
			darkReddish,
			[LabelLocalizado("Light Black", "US")]
			lightBlack,
			[LabelLocalizado("Black", "US")]
			black
		}

		public enum BodyType
		{
			[LabelLocalizado("normal", "US")]
			normal,
			[LabelLocalizado("slender", "US")]
			slender,
			[LabelLocalizado("curvy", "US")]
			curvy,
			[LabelLocalizado("chubby", "US")]
			chubby,
			[LabelLocalizado("fat", "US")]
			fat,
			[LabelLocalizado("athletic", "US")]
			athletic,
			[LabelLocalizado("voluptuous", "US")]
			voluptuous,
			[LabelLocalizado("pear", "US")]
			pear,
			[LabelLocalizado("milker", "US")]
			milker,
			[LabelLocalizado("milky Pear", "US")]
			milkyPear,
			[LabelLocalizado("strong", "US")]
			strong
		}

		[Obsolete]
		public enum FaceType
		{
			[LabelLocalizado("oval", "US")]
			oval,
			[LabelLocalizado("square", "US")]
			square,
			[LabelLocalizado("round", "US")]
			round,
			[LabelLocalizado("pear", "US")]
			pear,
			[LabelLocalizado("oblong", "US")]
			oblong,
			[LabelLocalizado("rectangle", "US")]
			rectangle,
			[LabelLocalizado("triangle", "US")]
			triangle,
			[LabelLocalizado("diamond", "US")]
			diamond,
			[LabelLocalizado("heart", "US")]
			heart
		}

		public enum FaceTypeV2
		{
			[LabelLocalizado("caucasian", "US")]
			caucasian,
			[LabelLocalizado("african", "US")]
			afreican,
			[LabelLocalizado("asian", "US")]
			asian,
			[LabelLocalizado("latina", "US")]
			latina,
			[LabelLocalizado("cartoonish", "US")]
			toon
		}

		public enum PersonalidadType
		{
			[LabelLocalizado("respectful", "US")]
			respectful = 0,
			[LabelLocalizado("perverted", "US")]
			perverted = 1,
			[LabelLocalizado("shy", "US")]
			shy = 2,
			[LabelLocalizado("rude", "US")]
			rude = 3,
			[LabelLocalizado("outgoing", "US")]
			extroverted = 4,
			[LabelLocalizado("avarage", "US")]
			none = 99
		}
	}
}
