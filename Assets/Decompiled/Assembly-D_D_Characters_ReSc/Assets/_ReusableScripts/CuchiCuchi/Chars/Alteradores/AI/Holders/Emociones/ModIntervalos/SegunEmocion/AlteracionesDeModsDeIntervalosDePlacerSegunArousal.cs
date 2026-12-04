using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public sealed class AlteracionesDeModsDeIntervalosDePlacerSegunArousal : AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion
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

		public const ReaccionHumana VsEmocion = ReaccionHumana.arousal;

		public override ReaccionHumana emocion => ReaccionHumana.placer;

		public override ReaccionHumana vsEmocion => ReaccionHumana.arousal;

		static AlteracionesDeModsDeIntervalosDePlacerSegunArousal()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("porCaricias", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porCaricias"));
			nombresDeAlteradores.Add("porPenetracion", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porPenetracion"));
			nombresDeAlteradores.Add("porPenetracionAnchura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porPenetracionAnchura"));
			nombresDeAlteradores.Add("porPenetracionApertura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porPenetracionApertura"));
			nombresDeAlteradores.Add("porPenetracionMovimiento", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porPenetracionMovimiento"));
			nombresDeAlteradores.Add("porPenetracionProfundidad", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porPenetracionProfundidad"));
			nombresDeAlteradores.Add("porVer", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porVer"));
			nombresDeAlteradores.Add("porSiendoVisto", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.placer, ReaccionHumana.arousal, "porSiendoVisto"));
		}

		protected override void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result)
		{
			diccNames = nombresDeAlteradores;
			result.Add(("porCaricias", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porCaricias.vsArousal));
			result.Add(("porPenetracion", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracion.vsArousal));
			result.Add(("porPenetracionAnchura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionAnchura.vsArousal));
			result.Add(("porPenetracionApertura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionApertura.vsArousal));
			result.Add(("porPenetracionMovimiento", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionMovimiento.vsArousal));
			result.Add(("porPenetracionProfundidad", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porPenetracionProfundidad.vsArousal));
			result.Add(("porVer", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porVer.vsArousal));
			result.Add(("porSiendoVisto", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.placer.porSiendoVisto.vsArousal));
		}
	}
}
