using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.UI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnDeseoGainAndMaxValueArg : DisplayableArgumentoDeEfecto<BuffOnDeseoGainAndMaxValueArg>
	{
		public float mod;

		public Desires des;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.desires;

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return TValleUILocalTextAttribute.LocalizadoFirstCharToUpper(des, SmaLanguage.en) + " " + (mod * 100f - 100f).ToString("0.0") + "%";
		}
	}
}
