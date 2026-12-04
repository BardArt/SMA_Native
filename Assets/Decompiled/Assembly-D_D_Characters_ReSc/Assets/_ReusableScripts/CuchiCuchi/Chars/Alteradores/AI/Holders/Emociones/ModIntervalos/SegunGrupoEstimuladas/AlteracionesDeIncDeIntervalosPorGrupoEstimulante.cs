using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunGrupoEstimuladas
{
	public sealed class AlteracionesDeIncDeIntervalosPorGrupoEstimulante : AlteracionesDeValorPorGrupo
	{
		public const string erogenoPorCaricias = "ErogenoPorCaricias";

		public const string erogenoPorPenetracion = "ErogenoPorPenetracion";

		public const string privacidadPorCaricias = "PrivacidadPorCaricias";

		public const string privacidadPorPenetracion = "PrivacidadPorPenetracion";

		public const string sensibilidadPorCaricias = "SensibilidadPorCaricias";

		public const string sensibilidadPorPenetracion = "SensibilidadPorPenetracion";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresErogenos;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresPrivacidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresSensibilidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresTodos;

		public const string nombrePrefijo = "Personalidad_Inc_InterPorGrupoEstimulante_";

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradoresTodos;

		protected override float minValor => 2f / 3f;

		protected override float maxValor => 1.5f;

		protected override bool minValoresSonModDeInicial => true;

		protected override bool maxValoresSonModDeInicial => true;

		public override string nombrePrefijoDeAlteraciones => "Personalidad_Inc_InterPorGrupoEstimulante_";

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.erogeno.porCaricias.incremento;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.erogeno.porPenetracion.incremento;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.privacidad.incPorCaricias;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.privacidad.incPorPenetracion;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.sensibilidad.porCaricias.incremento;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.sensibilidad.porPenetracion.incremento;

		protected override string nombreA => "ErogenoPorCaricias";

		protected override string nombreB => "ErogenoPorPenetracion";

		protected override string nombreC => "PrivacidadPorCaricias";

		protected override string nombreD => "PrivacidadPorPenetracion";

		protected override string nombreE => "SensibilidadPorCaricias";

		protected override string nombreF => "SensibilidadPorPenetracion";

		static AlteracionesDeIncDeIntervalosPorGrupoEstimulante()
		{
			nombresDeAlteradoresErogenos = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresPrivacidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresSensibilidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogenos, "Personalidad_Inc_InterPorGrupoEstimulante_", "ErogenoPorCaricias");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogenos, "Personalidad_Inc_InterPorGrupoEstimulante_", "ErogenoPorPenetracion");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresPrivacidad, "Personalidad_Inc_InterPorGrupoEstimulante_", "PrivacidadPorCaricias");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresPrivacidad, "Personalidad_Inc_InterPorGrupoEstimulante_", "PrivacidadPorPenetracion");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_Inc_InterPorGrupoEstimulante_", "SensibilidadPorCaricias");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_Inc_InterPorGrupoEstimulante_", "SensibilidadPorPenetracion");
			nombresDeAlteradoresTodos = nombresDeAlteradoresErogenos.Union(nombresDeAlteradoresPrivacidad).Union(nombresDeAlteradoresSensibilidad).ToDictionary((KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Key, (KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Value);
		}
	}
}
