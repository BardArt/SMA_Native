using System;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques
{
	[Serializable]
	public class SonidosUnaVezDeToquesBaseConfig
	{
		public bool reproducirSoloEnterToques = true;

		public float minVelocidadParaReproducirNoEnterToques = 3f;

		public bool debugDrawMaxAngle;

		public float maxAngleParaReproducirNoEnterToques = 60f;

		public float volModOnNoEnterToques = 1f;

		public float pitchModOnNoEnterToques = 1f;
	}
}
