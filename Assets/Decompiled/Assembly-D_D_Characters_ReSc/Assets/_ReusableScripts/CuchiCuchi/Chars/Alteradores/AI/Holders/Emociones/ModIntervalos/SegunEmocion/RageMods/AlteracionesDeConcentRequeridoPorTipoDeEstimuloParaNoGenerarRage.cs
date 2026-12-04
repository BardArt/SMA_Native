using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.RageMods
{
	public sealed class AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage : AlteracionesDeConcentRequeridoPorTipoDeEstimulo
	{
		public const string tactilrecibida = "tactil-recibida";

		public const string coitalrecibida = "coital-recibida";

		public const string visualdada = "visual-dada";

		public const string desvestidurarecibida = "desvestidura-recibida";

		public const string ejecucionDePoserecibida = "ejecucionDePose-recibida";

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresTodos;

		public static readonly Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradoresVisualDada;

		protected override IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary => nombresDeAlteradoresTodos;

		protected override float minValor => 0f;

		protected override float maxValor => 135f;

		protected override bool minValoresSonModDeInicial => false;

		protected override bool maxValoresSonModDeInicial => false;

		protected override Func<FloatPorGrupoDicc> mapaGetterA => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.concentRequeridoPorGrupo;

		protected override Func<FloatPorGrupoDicc> mapaGetterB => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.concentRequeridoPorGrupo;

		protected override Func<FloatPorGrupoDicc> mapaGetterC => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porVer.concentRequeridoPorGrupo;

		protected override Func<FloatPorGrupoDicc> mapaGetterD => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porSerDesvestidoPorOtro.concentRequeridoPorGrupo;

		protected override Func<FloatPorGrupoDicc> mapaGetterE => () => m_Personalidad.currentPersonalidad.emociones.modificadoresDeIntervalosSegunEmocion.rage.porEjecucionDePosePorOtro.concentRequeridoPorGrupo;

		protected override string nombreA => "tactil-recibida";

		protected override string nombreB => "coital-recibida";

		protected override string nombreC => "visual-dada";

		protected override string nombreD => "desvestidura-recibida";

		protected override string nombreE => "ejecucionDePose-recibida";

		protected override string nombreF => null;

		protected override Func<FloatPorGrupoDicc> mapaGetterF => null;

		static AlteracionesDeConcentRequeridoPorTipoDeEstimuloParaNoGenerarRage()
		{
			nombresDeAlteradoresTodos = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "tactil-recibida");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "coital-recibida");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "visual-dada");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "desvestidura-recibida");
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresTodos, "Personalidad_ConcentRequerido_", "ejecucionDePose-recibida");
			nombresDeAlteradoresVisualDada = new Dictionary<(string, GrupoQueCompartenValores), string>();
			AlteracionesDeValorPorGrupo.ADDToDic(nombresDeAlteradoresVisualDada, "Personalidad_ConcentRequerido_", "visual-dada");
		}
	}
}
