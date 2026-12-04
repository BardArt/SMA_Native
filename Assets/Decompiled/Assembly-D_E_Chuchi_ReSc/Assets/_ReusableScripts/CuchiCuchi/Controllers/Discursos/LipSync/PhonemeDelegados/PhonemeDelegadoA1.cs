using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public sealed class PhonemeDelegadoA1 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float jawAngle = 6f;

			public float tight = 30f;

			public float open = 20f;

			public float lenguaRaise = 20f;
		}

		public Config config = new Config();

		private ModificadorDeFloat tight;

		private ModificadorDeFloat m_open;

		private ModificadorDeFloat lenguaRaise;

		public override Phoneme phoneme => Phoneme.A1;

		protected override void LoadOrdenesDeShapeController()
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Tight__RL_5__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Lip_Open__RL_8__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.ExpresionTongue_Raise__RL_10__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID.modificable.LoadModificador(ref tight, this);
			ordenesDeID2.modificable.LoadModificador(ref m_open, this);
			ordenesDeID3.modificable.LoadModificador(ref lenguaRaise, this);
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			tight?.TryRemoverDeOwner(limpiarOwner: false);
			m_open?.TryRemoverDeOwner(limpiarOwner: false);
			lenguaRaise?.TryRemoverDeOwner(limpiarOwner: false);
		}

		protected override void OnWeightChanded()
		{
			tight.valor.valor = config.tight * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			jawOpenOrden.valor.valor = config.jawAngle * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			m_open.valor.valor = config.open * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			lenguaRaise.valor.valor = config.lenguaRaise * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}
	}
}
