using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnMinFavorabilityValueLayer2Arg : DisplayableArgumentoDeEfecto<BuffOnMinFavorabilityValueLayer2Arg>
	{
		public float value;

		public string towardID;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.favorability;

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			MemoriaDeNpc.TryGetNombres(GlobalSingletonV2<MemoriaJson>.instance, towardID, out var _, out var _, out var nombreCompleto);
			return "toward".GetLocalizedText() + " " + (string.IsNullOrWhiteSpace(nombreCompleto) ? "Forgotten".GetLocalizedText() : nombreCompleto) + "\n" + "Minimum".GetLocalizedText() + " +" + value.ToString("0.0");
		}
	}
}
