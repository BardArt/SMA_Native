using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public class PhonemeDelegadoB3 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float open = 20f;

			public float bocaOpen = 40f;
		}

		public Config config = new Config();

		private ModificadorDeFloat open;

		private ModificadorDeFloat bocaOpen;

		public override Phoneme phoneme => Phoneme.B3;

		protected override void LoadOrdenesDeShapeController()
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Lip_Open__RL_8__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Mouth_Open__RL_44__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID.modificable.LoadModificador(ref open, this);
			ordenesDeID2.modificable.LoadModificador(ref bocaOpen, this);
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			open?.TryRemoverDeOwner(limpiarOwner: false);
			bocaOpen?.TryRemoverDeOwner(limpiarOwner: false);
		}

		protected override void OnWeightChanded()
		{
			open.valor.valor = config.open * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			bocaOpen.valor.valor = config.bocaOpen * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}
	}
}
