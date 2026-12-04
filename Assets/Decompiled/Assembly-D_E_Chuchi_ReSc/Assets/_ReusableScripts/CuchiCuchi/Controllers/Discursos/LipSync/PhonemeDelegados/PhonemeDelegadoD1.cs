using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public class PhonemeDelegadoD1 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float jawAngle = 6f;

			public float tight = 20f;

			public float tightO = 50f;

			public float affri = 20f;

			public float lenguaRaise = 20f;
		}

		public Config config = new Config();

		private ModificadorDeFloat tight;

		private ModificadorDeFloat tightO;

		private ModificadorDeFloat affri;

		private ModificadorDeFloat lenguaRaise;

		public override Phoneme phoneme => Phoneme.D1;

		protected override void LoadOrdenesDeShapeController()
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Tight__RL_5__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Tight_O__RL_4__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Affricate__RL_7__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID4 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.ExpresionTongue_Raise__RL_10__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID.modificable.LoadModificador(ref tight, this);
			ordenesDeID2.modificable.LoadModificador(ref tightO, this);
			ordenesDeID3.modificable.LoadModificador(ref affri, this);
			ordenesDeID4.modificable.LoadModificador(ref lenguaRaise, this);
		}

		protected override void OnWeightChanded()
		{
			jawOpenOrden.valor.valor = config.jawAngle * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			tight.valor.valor = config.tight * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			tightO.valor.valor = config.tightO * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			affri.valor.valor = config.affri * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			lenguaRaise.valor.valor = config.lenguaRaise * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			tight?.TryRemoverDeOwner(limpiarOwner: false);
			tightO?.TryRemoverDeOwner(limpiarOwner: false);
			affri?.TryRemoverDeOwner(limpiarOwner: false);
			lenguaRaise?.TryRemoverDeOwner(limpiarOwner: false);
		}
	}
}
