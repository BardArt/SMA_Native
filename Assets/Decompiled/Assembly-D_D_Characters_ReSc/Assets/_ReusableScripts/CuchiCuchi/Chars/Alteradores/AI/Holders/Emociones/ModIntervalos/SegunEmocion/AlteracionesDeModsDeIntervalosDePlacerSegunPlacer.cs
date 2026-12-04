using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public sealed class AlteracionesDeModsDeIntervalosDePlacerSegunPlacer : AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion
	{
		public static readonly Dictionary<string, string> nombresDeAlteradores;

		public const string porCaricias = "porCaricias";

		public const string porPenetracion = "porPenetracion";

		public const string porPenetracionAnchura = "porPenetracionAnchura";

		public const string porPenetracionApertura = "porPenetracionApertura";

		public const string porPenetracionMovimiento = "porPenetracionMovimiento";

		public const string porPenetracionProfundidad = "porPenetracionProfundidad";

		public const string porVer = "porVer";

		public const string porSiendoVisto = "porSiendoVisto";

		public const ReaccionHumana Emocion = ReaccionHumana.placer;

		public const ReaccionHumana VsEmocion = ReaccionHumana.placer;

		public override ReaccionHumana emocion => ReaccionHumana.placer;

		public override ReaccionHumana vsEmocion => ReaccionHumana.placer;

		protected override bool EsMismaEmocionCompatible => true;

		static AlteracionesDeModsDeIntervalosDePlacerSegunPlacer()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("porCaricias", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porCaricias"));
			nombresDeAlteradores.Add("porPenetracion", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porPenetracion"));
			nombresDeAlteradores.Add("porPenetracionAnchura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porPenetracionAnchura"));
			nombresDeAlteradores.Add("porPenetracionApertura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porPenetracionApertura"));
			nombresDeAlteradores.Add("porPenetracionMovimiento", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porPenetracionMovimiento"));
			nombresDeAlteradores.Add("porPenetracionProfundidad", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porPenetracionProfundidad"));
			nombresDeAlteradores.Add("porVer", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porVer"));
			nombresDeAlteradores.Add("porSiendoVisto", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.placer, "porSiendoVisto"));
		}

		protected override void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result)
		{
			diccNames = nombresDeAlteradores;
			result.Add(("porCaricias", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porCaricias.vsPlacer));
			result.Add(("porPenetracion", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracion.vsPlacer));
			result.Add(("porPenetracionAnchura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionAnchura.vsPlacer));
			result.Add(("porPenetracionApertura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionApertura.vsPlacer));
			result.Add(("porPenetracionMovimiento", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionMovimiento.vsPlacer));
			result.Add(("porPenetracionProfundidad", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionProfundidad.vsPlacer));
			result.Add(("porVer", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porVer.vsPlacer));
			result.Add(("porSiendoVisto", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porSiendoVisto.vsPlacer));
		}
	}
}
