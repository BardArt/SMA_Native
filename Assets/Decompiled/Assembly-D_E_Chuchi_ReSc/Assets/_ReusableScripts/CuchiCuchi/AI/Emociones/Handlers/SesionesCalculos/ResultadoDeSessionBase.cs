using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public abstract class ResultadoDeSessionBase
	{
		public enum Estado
		{
			fuera,
			comenzando,
			activa,
			terminando
		}

		[SerializeField]
		[ReadOnlyUI]
		protected Estado m_estado;

		public Estado estado => m_estado;

		protected virtual void Clear()
		{
			m_estado = Estado.fuera;
		}
	}
}
