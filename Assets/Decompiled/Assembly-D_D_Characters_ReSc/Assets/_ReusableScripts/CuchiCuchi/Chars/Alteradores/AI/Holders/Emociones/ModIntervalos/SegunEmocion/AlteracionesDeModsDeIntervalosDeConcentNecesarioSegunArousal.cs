using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public sealed class AlteracionesDeModsDeIntervalosDeConcentNecesarioSegunArousal : AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion
	{
		public static readonly Dictionary<string, string> nombresDeAlteradores;

		public const string porCaricias = "porCaricias";

		public const string porPenetracion = "porPenetracion";

		public const string porVer = "porVer";

		public const string porSiendoVisto = "porSiendoVisto";

		public const string porSerDesvestidoPorOtro = "porSerDesvestidoPorOtro";

		public const string porSerDesvestidoPorSiMismo = "porSerDesvestidoPorSiMismo";

		public const string porEjecucionDePosePorOtro = "porEjecucionDePosePorOtro";

		public const string porEjecucionDePosePorSiMismo = "porEjecucionDePosePorSiMismo";

		public const ReaccionHumana Emocion = ReaccionHumana.concentToHero;

		public const ReaccionHumana VsEmocion = ReaccionHumana.arousal;

		public override ReaccionHumana emocion => ReaccionHumana.concentToHero;

		public override ReaccionHumana vsEmocion => ReaccionHumana.arousal;

		static AlteracionesDeModsDeIntervalosDeConcentNecesarioSegunArousal()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("porCaricias", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porCaricias"));
			nombresDeAlteradores.Add("porPenetracion", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porPenetracion"));
			nombresDeAlteradores.Add("porVer", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porVer"));
			nombresDeAlteradores.Add("porSiendoVisto", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porSiendoVisto"));
			nombresDeAlteradores.Add("porSerDesvestidoPorOtro", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porSerDesvestidoPorOtro"));
			nombresDeAlteradores.Add("porSerDesvestidoPorSiMismo", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porSerDesvestidoPorSiMismo"));
			nombresDeAlteradores.Add("porEjecucionDePosePorOtro", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porEjecucionDePosePorOtro"));
			nombresDeAlteradores.Add("porEjecucionDePosePorSiMismo", AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion.GetAlteradorName(ReaccionHumana.concentToHero, ReaccionHumana.arousal, "porEjecucionDePosePorSiMismo"));
		}

		protected override void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result)
		{
			diccNames = nombresDeAlteradores;
			result.Add(("porCaricias", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentVsArousal));
			result.Add(("porPenetracion", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.concentVsArousal));
			result.Add(("porSiendoVisto", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.concentVsArousal));
			result.Add(("porVer", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porVer.concentVsArousal));
			result.Add(("porSerDesvestidoPorOtro", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorOtro.concentVsArousal));
			result.Add(("porSerDesvestidoPorSiMismo", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentVsArousal));
			result.Add(("porEjecucionDePosePorOtro", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorOtro.concentVsArousal));
			result.Add(("porEjecucionDePosePorSiMismo", () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentVsArousal));
		}
	}
}
