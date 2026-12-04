using System;
using Assets._ReusableScripts.UI.Interacciones.Donas;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.UI
{
	public class GreyOutOnInteraccionPlaying : CustomUpdatedMonobehaviourBase, ICheckerIsGreyOut
	{
		private IInteraccionesDeCharacter m_interacciones;

		bool ICheckerIsGreyOut.isGreyOut
		{
			get
			{
				if (m_interacciones == null)
				{
					return false;
				}
				for (int i = 0; i < m_interacciones.interaccionesPrimariasBases.Count; i++)
				{
					Interaccion interaccion = m_interacciones.interaccionesPrimariasBases[i]?.instancia;
					if (interaccion != null && interaccion.algunaEstaEjecutandose)
					{
						return true;
					}
				}
				return false;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interacciones = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_interacciones == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
		}
	}
}
