using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public class PhonemeDelegadoA2 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float jawAngle = 0.5f;

			public float tight = 10f;

			public float open = 40f;

			public float open2 = 10f;

			public float lenguaRaise = 100f;

			public float lenguaNarrow = 100f;
		}

		public Config config = new Config();

		private ModificadorDeFloat tight;

		private ModificadorDeFloat open;

		private ModificadorDeFloat open2;

		private ModificadorDeFloat lenguaRaise;

		private ModificadorDeFloat lenguaNarrow;

		public override Phoneme phoneme => Phoneme.A2;

		protected override void LoadOrdenesDeShapeController()
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Tight__RL_5__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Lip_Open__RL_8__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Open__RL_1__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID4 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.ExpresionTongue_Raise__RL_10__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID5 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.ExpresionTongue_Narrow__RL_12__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID.modificable.LoadModificador(ref tight, this);
			ordenesDeID2.modificable.LoadModificador(ref open, this);
			ordenesDeID3.modificable.LoadModificador(ref open2, this);
			ordenesDeID4.modificable.LoadModificador(ref lenguaRaise, this);
			ordenesDeID5.modificable.LoadModificador(ref lenguaNarrow, this);
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			tight?.TryRemoverDeOwner(limpiarOwner: false);
			open?.TryRemoverDeOwner(limpiarOwner: false);
			open2?.TryRemoverDeOwner(limpiarOwner: false);
			lenguaRaise?.TryRemoverDeOwner(limpiarOwner: false);
			lenguaNarrow?.TryRemoverDeOwner(limpiarOwner: false);
		}

		protected override void OnWeightChanded()
		{
			jawOpenOrden.valor.valor = config.jawAngle * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			tight.valor.valor = config.tight * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			open2.valor.valor = config.open2 * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			open.valor.valor = config.open * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			lenguaRaise.valor.valor = config.lenguaRaise * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			lenguaNarrow.valor.valor = config.lenguaNarrow * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}
	}
}
