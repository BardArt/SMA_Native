using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunGrupoEstimuladas
{
	public sealed class AlteracionesDeIncDeIntervalosPorGrupoEstimuladoP2 : AlteracionesDeValorPorGrupo
	{
		public const string erogenoPorPenetracionAnc = "ErogenoPorPenetracionAnc";

		public const string erogenoPorPenetracionPro = "ErogenoPorPenetracionPro";

		public const string sensibilidadPorPenetracionAnc = "SensibilidadPorPenetracionAnc";

		public const string sensibilidadPorPenetracionPro = "SensibilidadPorPenetracionPro";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresErogenos;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresSensibilidad;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresTodos;

		public const string nombrePrefijo = "Personalidad_Inc_InterPorGrupoEstimuladoP2_";

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradoresTodos;

		protected override float minValor => 5f / 6f;

		protected override float maxValor => 1.2f;

		protected override bool minValoresSonModDeInicial => true;

		protected override bool maxValoresSonModDeInicial => true;

		public override string nombrePrefijoDeAlteraciones => "Personalidad_Inc_InterPorGrupoEstimuladoP2_";

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionAnchura.incremento;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupo.erogeno.porPenetracionProfundidad.incremento;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionAnchura.incremento;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunGrupo.sensibilidad.porPenetracionProfundidad.incremento;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => null;

		protected override string nombreA => "ErogenoPorPenetracionAnc";

		protected override string nombreB => "ErogenoPorPenetracionPro";

		protected override string nombreC => "SensibilidadPorPenetracionAnc";

		protected override string nombreD => "SensibilidadPorPenetracionPro";

		protected override string nombreE => null;

		protected override string nombreF => null;

		static AlteracionesDeIncDeIntervalosPorGrupoEstimuladoP2()
		{
			nombresDeAlteradoresErogenos = new Dictionary<(string, GrupoQueCompartenValores), string>();
			nombresDeAlteradoresSensibilidad = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogenos, "Personalidad_Inc_InterPorGrupoEstimuladoP2_", "ErogenoPorPenetracionAnc");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresErogenos, "Personalidad_Inc_InterPorGrupoEstimuladoP2_", "ErogenoPorPenetracionPro");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_Inc_InterPorGrupoEstimuladoP2_", "SensibilidadPorPenetracionAnc");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresSensibilidad, "Personalidad_Inc_InterPorGrupoEstimuladoP2_", "SensibilidadPorPenetracionPro");
			nombresDeAlteradoresTodos = nombresDeAlteradoresErogenos.Union(nombresDeAlteradoresSensibilidad).ToDictionary((KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Key, (KeyValuePair<(string, GrupoQueCompartenValores), string> kvp) => kvp.Value);
		}
	}
}
