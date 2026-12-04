using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public sealed class AlteracionesDeModsDeIntervalosDeRageSegunPlacer : AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion
	{
		public static readonly Dictionary<string, string> nombresDeAlteradores;

		public const string porGolpes = "porGolpes";

		public const ReaccionHumana Emocion = ReaccionHumana.rabia;

		public const ReaccionHumana VsEmocion = ReaccionHumana.placer;

		public override ReaccionHumana emocion => ReaccionHumana.rabia;

		public override ReaccionHumana vsEmocion => ReaccionHumana.placer;

		static AlteracionesDeModsDeIntervalosDeRageSegunPlacer()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("porGolpes", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.rabia, ReaccionHumana.placer, "porGolpes"));
		}

		protected override void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result)
		{
			diccNames = nombresDeAlteradores;
			result.Add(("porGolpes", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage_Golpes.porCaricias.vsPlacer));
		}
	}
}
