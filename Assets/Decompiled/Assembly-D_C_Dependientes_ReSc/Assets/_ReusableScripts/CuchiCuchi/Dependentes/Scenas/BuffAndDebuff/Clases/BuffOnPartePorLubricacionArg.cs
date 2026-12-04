using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.UI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnPartePorLubricacionArg : DisplayableArgumentoDeEfecto<BuffOnPartePorLubricacionArg>
	{
		public SensitiveBodyPart parte;

		public float weight;

		public float pleasureReductionWeight;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.other;

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return TValleUILocalTextAttribute.Localizado(parte, SmaLanguage.en) + " = " + weight.ToString("p0");
		}
	}
}
