using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public sealed class AlteracionesDeModsDeIntervalosDeRageSegunArousal : AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion
	{
		public static readonly Dictionary<string, string> nombresDeAlteradores;

		public const string porCaricias = "porCaricias";

		public const string porPenetracion = "porPenetracion";

		public const string porGolpes = "porGolpes";

		public const string porVistas = "porVistas";

		public const ReaccionHumana Emocion = ReaccionHumana.rabia;

		public const ReaccionHumana VsEmocion = ReaccionHumana.arousal;

		public override ReaccionHumana emocion => ReaccionHumana.rabia;

		public override ReaccionHumana vsEmocion => ReaccionHumana.arousal;

		static AlteracionesDeModsDeIntervalosDeRageSegunArousal()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("porCaricias", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.rabia, ReaccionHumana.arousal, "porCaricias"));
			nombresDeAlteradores.Add("porPenetracion", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.rabia, ReaccionHumana.arousal, "porPenetracion"));
			nombresDeAlteradores.Add("porGolpes", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.rabia, ReaccionHumana.arousal, "porGolpes"));
			nombresDeAlteradores.Add("porVistas", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.rabia, ReaccionHumana.arousal, "porVistas"));
		}

		protected override void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result)
		{
			diccNames = nombresDeAlteradores;
			result.Add(("porCaricias", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.cambioVsArousal));
			result.Add(("porPenetracion", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.cambioVsArousal));
			result.Add(("porGolpes", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage_Golpes.porCaricias.vsArousal));
			result.Add(("porVistas", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.cambioVsArousal));
		}
	}
}
