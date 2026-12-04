using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModsGeneradas
{
	public sealed class AlteracionesDeEstimulosGeneradosPorGrupoEstimulantes : AlteracionesDeValorPorGrupo
	{
		public const string erogeno = "Erogeno";

		public const string privacidad = "Privacidad";

		public const string sensibilidad = "Sensibilidad";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresErogeno;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresPrivacidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresSensibilidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresTodos;

		public const string nombrePrefijo = "Personalidad_EstGenPorGruEstimulantes_";

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradoresTodos;

		protected override float minValor => 0.4f;

		protected override float maxValor => 2.5f;

		protected override bool minValoresSonModDeInicial => true;

		protected override bool maxValoresSonModDeInicial => true;

		public override string nombrePrefijoDeAlteraciones => "Personalidad_EstGenPorGruEstimulantes_";

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.erogenoEstimulantes;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.privacidadEstimulantes;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulantes;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => null;

		protected override string nombreA => "Erogeno";

		protected override string nombreB => "Privacidad";

		protected override string nombreC => "Sensibilidad";

		protected override string nombreD => null;

		protected override string nombreE => null;

		protected override string nombreF => null;

		static AlteracionesDeEstimulosGeneradosPorGrupoEstimulantes()
		{
			nombresDeAlteradoresErogeno = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresPrivacidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresSensibilidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogeno, "Personalidad_EstGenPorGruEstimulantes_", "Erogeno");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresPrivacidad, "Personalidad_EstGenPorGruEstimulantes_", "Privacidad");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_EstGenPorGruEstimulantes_", "Sensibilidad");
			nombresDeAlteradoresTodos = nombresDeAlteradoresErogeno.Union(nombresDeAlteradoresPrivacidad).Union(nombresDeAlteradoresSensibilidad).ToDictionary((KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Key, (KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Value);
		}
	}
}
