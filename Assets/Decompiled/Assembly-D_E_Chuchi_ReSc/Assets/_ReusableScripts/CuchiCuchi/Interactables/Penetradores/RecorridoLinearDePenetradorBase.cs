using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables.Penetradores
{
	[RequireComponent(typeof(InteraccionRootRecorridoLinear))]
	public abstract class RecorridoLinearDePenetradorBase : CustomMonobehaviour
	{
		protected InteraccionRootRecorridoLinear m_PuntosGuiasRecorridoLinear;

		public InteraccionRootRecorridoLinear recorrido => m_PuntosGuiasRecorridoLinear;

		public abstract Penetrador penetrador { get; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuntosGuiasRecorridoLinear = GetComponent<InteraccionRootRecorridoLinear>();
		}
	}
}
