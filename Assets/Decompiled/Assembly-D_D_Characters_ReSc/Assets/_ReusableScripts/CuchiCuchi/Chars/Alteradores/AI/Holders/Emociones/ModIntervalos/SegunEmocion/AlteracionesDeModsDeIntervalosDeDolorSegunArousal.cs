using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public sealed class AlteracionesDeModsDeIntervalosDeDolorSegunArousal : AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion
	{
		public static readonly Dictionary<string, string> nombresDeAlteradores;

		public const string porCaricias = "porCaricias";

		public const string porPenetracion = "porPenetracion";

		public const string porPenetracionAnchura = "porPenetracionAnchura";

		public const string porPenetracionApertura = "porPenetracionApertura";

		public const string porPenetracionMovimiento = "porPenetracionMovimiento";

		public const string porPenetracionProfundidad = "porPenetracionProfundidad";

		public const ReaccionHumana Emocion = ReaccionHumana.dolor;

		public const ReaccionHumana VsEmocion = ReaccionHumana.arousal;

		public override ReaccionHumana emocion => ReaccionHumana.dolor;

		public override ReaccionHumana vsEmocion => ReaccionHumana.arousal;

		static AlteracionesDeModsDeIntervalosDeDolorSegunArousal()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("porCaricias", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.arousal, "porCaricias"));
			nombresDeAlteradores.Add("porPenetracion", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.arousal, "porPenetracion"));
			nombresDeAlteradores.Add("porPenetracionAnchura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.arousal, "porPenetracionAnchura"));
			nombresDeAlteradores.Add("porPenetracionApertura", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.arousal, "porPenetracionApertura"));
			nombresDeAlteradores.Add("porPenetracionMovimiento", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.arousal, "porPenetracionMovimiento"));
			nombresDeAlteradores.Add("porPenetracionProfundidad", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.dolor, ReaccionHumana.arousal, "porPenetracionProfundidad"));
		}

		protected override void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result)
		{
			diccNames = nombresDeAlteradores;
			result.Add(("porCaricias", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porCaricias.vsArousal));
			result.Add(("porPenetracion", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracion.vsArousal));
			result.Add(("porPenetracionAnchura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionAnchura.vsArousal));
			result.Add(("porPenetracionApertura", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionApertura.vsArousal));
			result.Add(("porPenetracionMovimiento", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionMovimiento.vsArousal));
			result.Add(("porPenetracionProfundidad", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.dolor.porPenetracionProfundidad.vsArousal));
		}
	}
}
