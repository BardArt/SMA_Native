using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorSlave<TPadre> : ReactorPadre where TPadre : ReactorSegundario
	{
		private TPadre m_padre;

		public TPadre padre => m_padre;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_padre = base.transform.parent.GetComponent<TPadre>();
			if (m_padre == null)
			{
				throw new ArgumentNullException("m_padre", "m_padre null reference.");
			}
		}
	}
}
