using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion.Abstracts
{
	public abstract class AlteracionesDeConcentRequeridoPorTipoDeEstimulo : AlteracionesDeValorPorGrupo
	{
		public const string nombrePrefijo = "Personalidad_ConcentRequerido_";

		public override string nombrePrefijoDeAlteraciones => "Personalidad_ConcentRequerido_";

		protected override bool alteradoresSonSensibles => true;
	}
}
