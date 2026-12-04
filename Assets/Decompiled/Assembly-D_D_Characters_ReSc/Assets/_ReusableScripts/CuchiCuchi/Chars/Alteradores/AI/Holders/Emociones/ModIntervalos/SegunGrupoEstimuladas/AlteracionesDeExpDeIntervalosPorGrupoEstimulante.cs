using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunGrupoEstimuladas
{
	public sealed class AlteracionesDeExpDeIntervalosPorGrupoEstimulante : AlteracionesDeValorPorGrupo
	{
		public const string erogenoPorCaricias = "ErogenoPorCaricias";

		public const string erogenoPorPenetracion = "ErogenoPorPenetracion";

		public const string sensibilidadPorCaricias = "SensibilidadPorCaricias";

		public const string sensibilidadPorPenetracion = "SensibilidadPorPenetracion";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresErogeno;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresSensibilidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresTodos;

		public const string nombrePrefijo = "Personalidad_Exp_InterPorGrupoEstimulante_";

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradoresTodos;

		protected override float minValor => 2f / 3f;

		protected override float maxValor => 1.5f;

		protected override bool minValoresSonModDeInicial => true;

		protected override bool maxValoresSonModDeInicial => true;

		public override string nombrePrefijoDeAlteraciones => "Personalidad_Exp_InterPorGrupoEstimulante_";

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.erogeno.porCaricias.expancion;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.erogeno.porPenetracion.expancion;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.sensibilidad.porCaricias.expancion;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupoEstimulante.sensibilidad.porPenetracion.expancion;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => null;

		protected override string nombreA => "ErogenoPorCaricias";

		protected override string nombreB => "ErogenoPorPenetracion";

		protected override string nombreC => "SensibilidadPorCaricias";

		protected override string nombreD => "SensibilidadPorPenetracion";

		protected override string nombreE => null;

		protected override string nombreF => null;

		static AlteracionesDeExpDeIntervalosPorGrupoEstimulante()
		{
			nombresDeAlteradoresErogeno = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresSensibilidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogeno, "Personalidad_Exp_InterPorGrupoEstimulante_", "ErogenoPorCaricias");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogeno, "Personalidad_Exp_InterPorGrupoEstimulante_", "ErogenoPorPenetracion");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_Exp_InterPorGrupoEstimulante_", "SensibilidadPorCaricias");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_Exp_InterPorGrupoEstimulante_", "SensibilidadPorPenetracion");
			nombresDeAlteradoresTodos = nombresDeAlteradoresErogeno.Union(nombresDeAlteradoresSensibilidad).ToDictionary((KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Key, (KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Value);
		}
	}
}
