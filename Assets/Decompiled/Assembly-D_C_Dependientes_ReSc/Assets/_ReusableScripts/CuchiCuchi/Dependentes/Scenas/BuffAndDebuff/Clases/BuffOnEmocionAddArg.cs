using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.UI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnEmocionAddArg : DisplayableArgumentoDeEfecto<BuffOnEmocionAddArg>
	{
		public float add;

		public Emotion emo;

		public override DisplayableBuffCategory displayableBuffType => emo.ParseToCategory();

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(emo, SmaLanguage.en) + " +" + add;
		}
	}
}
