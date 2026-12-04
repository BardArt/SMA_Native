using System.Collections;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	[RequireComponent(typeof(HandUserController))]
	public class FingerInHoleDepthMotionFixer : CustomMonobehaviour
	{
		public float axisMod = 1f;

		public float offsetDisminucionVelocity = 2f;

		public Vector3 currentOffset;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastMod;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_isPenetrating;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_flagDoFix;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastAxis;

		private HandCameraControllerV2 m_HandCameraController;

		private Finger m_finger;

		private FingerPhyscisController m_FingerPhyscisController;

		private HandUserController m_HandUserController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HandUserController = GetComponent<HandUserController>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_finger == null || m_HandCameraController == null || m_FingerPhyscisController == null)
			{
				if (m_HandCameraController == null)
				{
					m_HandCameraController = GetComponent<HandCameraControllerV2>();
				}
				if (m_finger == null)
				{
					m_finger = this.GetComponentEnRoot<Finger>(includeInactive: true);
				}
				if (m_FingerPhyscisController == null)
				{
					m_FingerPhyscisController = this.GetComponentEnRoot<FingerPhyscisController>(includeInactive: true);
				}
				yield return null;
			}
			m_HandUserController.canMoveAwayDelegates += M_HandUserController_canMoveAwayDelegates;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_HandUserController)
			{
				m_HandUserController.canMoveAwayDelegates -= M_HandUserController_canMoveAwayDelegates;
			}
		}

		private void M_HandUserController_canMoveAwayDelegates(ref bool canUpdate, ref float axis, HandUserController sender)
		{
			if (base.isActiveAndEnabled && m_finger.isPenetrating && m_finger.penetratingLengthMod >= 0.75f && axis > 0f)
			{
				m_lastMod = Mathf.InverseLerp(0.95f, 0.75f, m_finger.penetratingLengthMod).InPow(4f);
				axis *= m_lastMod;
			}
		}
	}
}
