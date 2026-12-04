using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[Serializable]
	public struct InteraccionStartParamsModificadores
	{
		public float duracion;

		public float initialVelocidadIn;

		public float velocidadIn;

		public float velocidadOut;

		public static InteraccionStartParamsModificadores @default => new InteraccionStartParamsModificadores
		{
			duracion = 1f,
			initialVelocidadIn = 1f,
			velocidadIn = 1f,
			velocidadOut = 1f
		};
	}
}
