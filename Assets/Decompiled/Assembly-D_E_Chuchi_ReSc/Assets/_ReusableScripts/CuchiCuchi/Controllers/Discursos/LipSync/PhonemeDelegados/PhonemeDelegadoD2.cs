using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public class PhonemeDelegadoD2 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float explo = 100f;
		}

		public Config config = new Config();

		private ModificadorDeFloat explo;

		public override Phoneme phoneme => Phoneme.D2;

		protected override void LoadOrdenesDeShapeController()
		{
			m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Explosive__RL_2__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio).modificable.LoadModificador(ref explo, this);
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			explo?.TryRemoverDeOwner(limpiarOwner: false);
		}

		protected override void OnWeightChanded()
		{
			explo.valor.valor = config.explo * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}
	}
}
