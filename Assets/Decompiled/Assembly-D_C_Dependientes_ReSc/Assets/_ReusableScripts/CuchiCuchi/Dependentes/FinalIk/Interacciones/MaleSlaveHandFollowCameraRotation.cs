using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public class MaleSlaveHandFollowCameraRotation : CustomMonobehaviour
	{
		private Interaccion m_Interaccion;

		private HandControllerV2 m_handController;

		private Transform m_pivotCopy;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
			m_pivotCopy = base.transform.parent.CreateChild("PivotCopy", heredarLayer: true);
			m_pivotCopy.SetPositionAndRotation(base.transform.position, base.transform.rotation);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Object.Destroy(m_pivotCopy);
			m_pivotCopy = null;
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_Interaccion = GetComponentInParent<Interaccion>();
			m_handController = this.GetComponentEnRoot<HandControllerV2>();
			while (m_handController.handCameraController == null)
			{
				yield return null;
			}
			m_handController.handCameraController.updatedHandPosition += HandCameraController_updatedHandPosition;
		}

		private void HandCameraController_updatedHandPosition()
		{
			if (!m_Interaccion.currentEstado.ejecutandose)
			{
				base.transform.SetPositionAndRotation(m_pivotCopy.position, m_pivotCopy.rotation);
				return;
			}
			Vector3 forward = Math3d.ProjectVectorOnPlane((m_handController.handCameraController.cameraRotationOnHandTransformUpdate * Vector3.right).normalized, m_pivotCopy.forward);
			base.transform.rotation = Quaternion.LookRotation(forward, m_pivotCopy.up);
		}
	}
}
