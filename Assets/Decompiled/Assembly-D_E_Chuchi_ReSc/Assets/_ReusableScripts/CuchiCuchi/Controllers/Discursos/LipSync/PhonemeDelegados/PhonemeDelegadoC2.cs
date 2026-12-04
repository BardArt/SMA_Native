using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public class PhonemeDelegadoC2 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float jawAngle = 3f;

			public float open = 40f;

			public float open2 = 40f;

			public float lenguaRaise = 20f;

			public float lenguaOut = 100f;
		}

		public Config config = new Config();

		private ModificadorDeFloat open;

		private ModificadorDeFloat open2;

		private ModificadorDeFloat lenguaRaise;

		private ModificadorDeFloat lenguaOut;

		public override Phoneme phoneme => Phoneme.C2;

		protected override void LoadOrdenesDeShapeController()
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Lip_Open__RL_8__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Open__RL_1__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.ExpresionTongue_Raise__RL_10__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID4 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.ExpresionTongue_Out__RL_11__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID.modificable.LoadModificador(ref open, this);
			ordenesDeID2.modificable.LoadModificador(ref open2, this);
			ordenesDeID3.modificable.LoadModificador(ref lenguaRaise, this);
			ordenesDeID4.modificable.LoadModificador(ref lenguaOut, this);
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			open?.TryRemoverDeOwner(limpiarOwner: false);
			open2?.TryRemoverDeOwner(limpiarOwner: false);
			lenguaRaise?.TryRemoverDeOwner(limpiarOwner: false);
			lenguaOut?.TryRemoverDeOwner(limpiarOwner: false);
		}

		protected override void OnWeightChanded()
		{
			jawOpenOrden.valor.valor = config.jawAngle * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			open.valor.valor = config.open * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			open2.valor.valor = config.open2 * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			lenguaRaise.valor.valor = config.lenguaRaise * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			lenguaOut.valor.valor = config.lenguaOut * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}
	}
}
