using System;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnFavorabilityTowardCharacterValueArg : DisplayableArgumentoDeEfecto<BuffOnFavorabilityTowardCharacterValueArg>
	{
		public string towardID;

		public float add;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.favorability;

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			if (string.IsNullOrWhiteSpace(towardID))
			{
				return string.Empty;
			}
			MemoriaDeNpc.TryGetNombres(GlobalSingletonV2<MemoriaJson>.instance, towardID, out var _, out var _, out var nombreCompleto);
			return (string.IsNullOrWhiteSpace(nombreCompleto) ? "Forgotten".GetLocalizedText() : nombreCompleto) + " +" + add.ToString("0.0");
		}
	}
}
