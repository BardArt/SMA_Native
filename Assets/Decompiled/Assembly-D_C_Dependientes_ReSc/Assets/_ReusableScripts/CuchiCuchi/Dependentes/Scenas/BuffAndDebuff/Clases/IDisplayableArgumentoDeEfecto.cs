namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public interface IDisplayableArgumentoDeEfecto
	{
		bool AlwaysUpdateNonLocalizedText { get; set; }

		bool flagUpdateNonLocalizedTextV2 { get; set; }

		string NonLocalizedText(DisplayableBuff buff);
	}
}
