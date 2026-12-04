using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnAlteratorValueChangeArg : DisplayableArgumentoDeEfecto<BuffOnAlteratorValueChangeArg>
	{
		public float value;

		public string alteradorID;

		public int index;

		public float addedValue;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.other;

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			string text;
			if (DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.memberDeNombre.TryGetValue(alteradorID, out var fieldInfo))
			{
				TextoLocalizadoAttribute currentLocalization = DibujadorDynamico.instance.GetCurrentLocalization<LabelLocalizadoAttribute>(fieldInfo);
				text = ((currentLocalization == null || string.IsNullOrWhiteSpace(currentLocalization.text)) ? alteradorID : currentLocalization.text.GetLocalizedText());
			}
			else
			{
				text = alteradorID;
			}
			string text2 = ((index >= 0) ? ("." + (char)(97 + index)) : string.Empty);
			return "\"" + text + text2 + "\" " + value.ToString("0.00") + " " + "Points Added".GetLocalizedText();
		}
	}
}
