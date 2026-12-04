using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public class PhonemeDelegadoB2 : PhonemeDelegado
	{
		[Serializable]
		public class Config
		{
			public float dental = 100f;

			public float explo = 20f;

			public float open2 = 20f;
		}

		public Config config = new Config();

		private ModificadorDeFloat dental;

		private ModificadorDeFloat explo;

		private ModificadorDeFloat open2;

		public override Phoneme phoneme => Phoneme.B2;

		protected override void LoadOrdenesDeShapeController()
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Explosive__RL_2__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Dental_Lip__RL_3__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controlladorShapes.ObtenerOrdenesDeID(m_mapa.Expresion_Open__RL_1__, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio);
			ordenesDeID2.modificable.LoadModificador(ref dental, this);
			ordenesDeID.modificable.LoadModificador(ref explo, this);
			ordenesDeID3.modificable.LoadModificador(ref open2, this);
		}

		protected override void RemoverOrdenesDeShapeController()
		{
			dental?.TryRemoverDeOwner(limpiarOwner: false);
			explo?.TryRemoverDeOwner(limpiarOwner: false);
			open2?.TryRemoverDeOwner(limpiarOwner: false);
		}

		protected override void OnWeightChanded()
		{
			dental.valor.valor = config.dental * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			explo.valor.valor = config.explo * weight * ModPorBocaAbierta() * ModPorBocaApretada();
			open2.valor.valor = config.open2 * weight * ModPorBocaAbierta() * ModPorBocaApretada();
		}
	}
}
