using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public sealed class AlteracionesDeModsDeIntervalosDeDolorSegunPlacer : AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion
	{
		public static readonly Dictionary<string, string> nombresDeAlteradores;

		public const string porCaricias = "porCaricias";

		public const string porPenetracion = "porPenetracion";

		public const string porPenetracionAnchura = "porPenetracionAnchura";

		public const string porPenetracionApertura = "porPenetracionApertura";

		public const string porPenetracionMovimiento = "porPenetracionMovimiento";

		public const string porPenetracionProfundidad = "porPenetracionProfundidad";

		public const ReaccionHumana Emocion = ReaccionHumana.dolor;

		public const ReaccionHumana VsEmocion = ReaccionHumana.placer;

		public override ReaccionHumana emocion => ReaccionHumana.dolor;

		public override ReaccionHumana vsEmocion => ReaccionHumana.placer;

		static AlteracionesDeModsDeIntervalosDeDolorSegunPlacer()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("porCaricias", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.placer, "porCaricias"));
			nombresDeAlteradores.Add("porPenetracion", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.placer, "porPenetracion"));
			nombresDeAlteradores.Add("porPenetracionAnchura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.placer, "porPenetracionAnchura"));
			nombresDeAlteradores.Add("porPenetracionApertura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.placer, "porPenetracionApertura"));
			nombresDeAlteradores.Add("porPenetracionMovimiento", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.placer, "porPenetracionMovimiento"));
			nombresDeAlteradores.Add("porPenetracionProfundidad", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.placer, "porPenetracionProfundidad"));
		}

		protected override void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result)
		{
			diccNames = nombresDeAlteradores;
			result.Add(("porCaricias", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porCaricias.vsPlacer));
			result.Add(("porPenetracion", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracion.vsPlacer));
			result.Add(("porPenetracionAnchura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionAnchura.vsPlacer));
			result.Add(("porPenetracionApertura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionApertura.vsPlacer));
			result.Add(("porPenetracionMovimiento", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionMovimiento.vsPlacer));
			result.Add(("porPenetracionProfundidad", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionProfundidad.vsPlacer));
		}
	}
}
