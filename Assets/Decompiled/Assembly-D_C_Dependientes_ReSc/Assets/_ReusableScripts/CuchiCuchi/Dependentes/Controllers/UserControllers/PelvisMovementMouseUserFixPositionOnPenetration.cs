using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.UserControllers
{
	[RequireComponent(typeof(PelvisMovementLimitSegunHoleFondo))]
	[RequireComponent(typeof(PelvisMovementMouseUserController))]
	public sealed class PelvisMovementMouseUserFixPositionOnPenetration : CustomMonobehaviour
	{
		private PelvisMovementMouseUserController m_PelvisMovementMouseUserController;

		private PelvisMovementLimitSegunHoleFondo m_PelvisMovementLimitSegunHoleFondo;

		public bool debugDraw;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PelvisMovementMouseUserController = GetComponent<PelvisMovementMouseUserController>();
			m_PelvisMovementLimitSegunHoleFondo = GetComponent<PelvisMovementLimitSegunHoleFondo>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_PelvisMovementMouseUserController.userWorldPositionCalculed += M_PelvisMovementMouseUserController_userWorldPositionCalculed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_PelvisMovementMouseUserController)
			{
				m_PelvisMovementMouseUserController.userWorldPositionCalculed -= M_PelvisMovementMouseUserController_userWorldPositionCalculed;
			}
		}

		private void M_PelvisMovementMouseUserController_userWorldPositionCalculed(ref Vector3 userWorldPositiob, PelvisMovementMouseUserController sender)
		{
			if (m_PelvisMovementLimitSegunHoleFondo.peneAdentro)
			{
				userWorldPositiob = Math3d.ProjectPointOnConeSurfaceOrInside(m_PelvisMovementLimitSegunHoleFondo.hole.worldOutHoleDirection, m_PelvisMovementLimitSegunHoleFondo.hole.entrada.position, m_PelvisMovementLimitSegunHoleFondo.configPelvis.maxAngleConeDificulty, userWorldPositiob, debugDraw);
			}
		}
	}
}
