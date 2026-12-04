using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.RageMods
{
	public sealed class AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2 : AlteracionesDeConcentRequeridoPorTipoDeEstimulo
	{
		public const string visualrecibida = "visual-recibida";

		public const string peticionDesvestidurarecibida = "peticionDesvestidura-recibida";

		public const string peticionEjecucionDePoserecibida = "peticionEjecucionDePose-recibida";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresTodos;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresVisualRecibida;

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradoresTodos;

		protected override float minValor => 0f;

		protected override float maxValor => 90f;

		protected override bool minValoresSonModDeInicial => false;

		protected override bool maxValoresSonModDeInicial => false;

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.concentRequeridoPorGrupo;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorSiMismo.concentRequeridoPorGrupo;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorSiMismo.concentRequeridoPorGrupo;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => null;

		protected override string nombreA => "visual-recibida";

		protected override string nombreB => "peticionDesvestidura-recibida";

		protected override string nombreC => "peticionEjecucionDePose-recibida";

		protected override string nombreD => null;

		protected override string nombreE => null;

		protected override string nombreF => null;

		static AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRageParte2()
		{
			nombresDeAlteradoresTodos = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "peticionEjecucionDePose-recibida");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "peticionDesvestidura-recibida");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "visual-recibida");
			nombresDeAlteradoresVisualRecibida = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresVisualRecibida, "Personalidad_ConcentRequerido_", "visual-recibida");
		}
	}
}
