using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModsGeneradas
{
	public sealed class AlteracionesDeEstimulosGeneradosPorGrupoEstimulado : AlteracionesDeValorPorGrupo
	{
		public const string erogeno = "Erogeno";

		public const string erogenoVisual = "ErogenoVisual";

		public const string privacidad = "Privacidad";

		public const string privacidadVisual = "PrivacidadVisual";

		public const string sensibilidad = "Sensibilidad";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresErogeno;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresPrivacidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresSensibilidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresTodos;

		public const string nombrePrefijo = "Personalidad_EstGenPorGruEstimulado_";

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradoresTodos;

		protected override float minValor => 0.4f;

		protected override float maxValor => 2.5f;

		protected override bool minValoresSonModDeInicial => true;

		protected override bool maxValoresSonModDeInicial => true;

		public override string nombrePrefijoDeAlteraciones => "Personalidad_EstGenPorGruEstimulado_";

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.erogenoEstimulados;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.erogenoVisualEstimulados;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.privacidadEstimulados;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulados;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.privacidadVisualEstimulantes;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => null;

		protected override string nombreA => "Erogeno";

		protected override string nombreB => "ErogenoVisual";

		protected override string nombreC => "Privacidad";

		protected override string nombreD => "Sensibilidad";

		protected override string nombreE => "PrivacidadVisual";

		protected override string nombreF => null;

		static AlteracionesDeEstimulosGeneradosPorGrupoEstimulado()
		{
			nombresDeAlteradoresErogeno = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresPrivacidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresSensibilidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogeno, "Personalidad_EstGenPorGruEstimulado_", "Erogeno");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogeno, "Personalidad_EstGenPorGruEstimulado_", "ErogenoVisual");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresPrivacidad, "Personalidad_EstGenPorGruEstimulado_", "Privacidad");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresPrivacidad, "Personalidad_EstGenPorGruEstimulado_", "PrivacidadVisual");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_EstGenPorGruEstimulado_", "Sensibilidad");
			nombresDeAlteradoresTodos = nombresDeAlteradoresErogeno.Union(nombresDeAlteradoresPrivacidad).Union(nombresDeAlteradoresSensibilidad).ToDictionary((KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Key, (KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Value);
		}
	}
}
