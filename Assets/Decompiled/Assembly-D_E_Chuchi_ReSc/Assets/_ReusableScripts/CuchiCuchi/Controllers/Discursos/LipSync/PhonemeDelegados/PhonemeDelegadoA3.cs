using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public class PhonemeDelegadoA3 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float jawAngle = 2f;

			public float afri = 70f;

			public float tightO = 35f;

			public float lenguaRaise = 60f;
		}

		public Config config = new Config();

		private ModificadorDeFloat afri;

		private ModificadorDeFloat tightO;

		private ModificadorDeFloat lenguaRaise;

		public override Phoneme phoneme => Phoneme.A3;

		protected override void LoadOrdenesDeShapeController()
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Affricate__RL_7__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Tight_O__RL_4__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.ExpresionTongue_Raise__RL_10__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID.modificable.LoadModificador(ref afri, this);
			ordenesDeID2.modificable.LoadModificador(ref tightO, this);
			ordenesDeID3.modificable.LoadModificador(ref lenguaRaise, this);
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			afri?.TryRemoverDeOwner(limpiarOwner: false);
			tightO?.TryRemoverDeOwner(limpiarOwner: false);
			lenguaRaise?.TryRemoverDeOwner(limpiarOwner: false);
		}

		protected override void OnWeightChanded()
		{
			jawOpenOrden.valor.valor = config.jawAngle * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			afri.valor.valor = config.afri * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			tightO.valor.valor = config.tightO * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			lenguaRaise.valor.valor = config.lenguaRaise * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}
	}
}
