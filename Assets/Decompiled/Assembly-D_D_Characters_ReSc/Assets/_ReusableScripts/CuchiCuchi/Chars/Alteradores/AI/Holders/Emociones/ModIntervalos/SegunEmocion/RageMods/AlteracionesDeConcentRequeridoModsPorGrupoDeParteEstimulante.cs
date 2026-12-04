using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.RageMods
{
	public sealed class AlteracionesDeConcentRequeridoModsPorGrupoDeParteEstimulante : AlteracionesDeConcentRequeridoPorTipoDeEstimulo
	{
		public const string tactil = "tactil-PorGrupoEstimulante";

		public const string coital = "coital-PorGrupoEstimulante";

		public const string visual = "visual-PorGrupoEstimulante";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradores;

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradores;

		protected override float minValor => 0.333f;

		protected override float maxValor => 3f;

		protected override bool minValoresSonModDeInicial => true;

		protected override bool maxValoresSonModDeInicial => true;

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.modificadorDeConcentRequeridoPorGrupoEstimulante;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.modificadorDeConcentRequeridoPorGrupoEstimulante;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.modificadorDeConcentRequeridoPorGrupoEstimulante;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => null;

		protected override string nombreA => "tactil-PorGrupoEstimulante";

		protected override string nombreB => "coital-PorGrupoEstimulante";

		protected override string nombreC => "visual-PorGrupoEstimulante";

		protected override string nombreD => null;

		protected override string nombreE => null;

		protected override string nombreF => null;

		static AlteracionesDeConcentRequeridoModsPorGrupoDeParteEstimulante()
		{
			nombresDeAlteradores = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradores, "Personalidad_ConcentRequerido_", "tactil-PorGrupoEstimulante");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradores, "Personalidad_ConcentRequerido_", "coital-PorGrupoEstimulante");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradores, "Personalidad_ConcentRequerido_", "visual-PorGrupoEstimulante");
		}
	}
}
