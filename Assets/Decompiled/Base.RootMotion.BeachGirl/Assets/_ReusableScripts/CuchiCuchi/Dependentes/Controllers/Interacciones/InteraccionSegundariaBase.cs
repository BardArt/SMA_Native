using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public abstract class InteraccionSegundariaBase : Interaccion
	{
		public bool followScalePose = true;

		[SerializeField]
		private int m_Tipo = 1;

		public sealed override int Tipo => m_Tipo;
	}
}
