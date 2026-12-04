using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnOxygenGainArg : DisplayableArgumentoDeEfecto<BuffOnOxygenGainArg>
	{
		public float gainMod;

		public bool justForCansamiento;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.other;

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return "Exertion Sensitivity".GetLocalizedText() + " " + (gainMod * 100f - 100f).ToString("0.0") + "%";
		}
	}
}
