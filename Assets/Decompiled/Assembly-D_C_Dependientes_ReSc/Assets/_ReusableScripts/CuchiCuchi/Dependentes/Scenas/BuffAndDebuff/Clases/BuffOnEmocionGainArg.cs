using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.UI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnEmocionGainArg : DisplayableArgumentoDeEfecto<BuffOnEmocionGainArg>
	{
		public float gainMod;

		public Emotion emo;

		public override DisplayableBuffCategory displayableBuffType => emo.ParseToCategory();

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(emo, SmaLanguage.en) + " " + (gainMod * 100f - 100f).ToString("0.0") + "%";
		}
	}
}
