using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	[Serializable]
	public abstract class InteraccionDeCharacter
	{
		public Interaccion instancia;

		public bool setInitial;

		public abstract int id { get; set; }

		public abstract int layer { get; set; }
	}
}
