using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	public sealed class PeneCambiarRotationOnApplyingIntObj : InteraccionObjectCallBacks
	{
		public float maxAngle = 20f;

		public float outPower = 1f;

		protected override void OnStaring(InteractionSystem interactionSystem)
		{
		}

		protected override void SetCallBacks()
		{
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_InteractionObject.applying += M_InteractionObject_applying;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_InteractionObject.applying -= M_InteractionObject_applying;
		}

		private void M_InteractionObject_applying(IKSolverFullBodyBiped solver, InteractionEffector interactionEffector, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
		{
			Penis penis = (MainChar.current as MaleChar)?.pene;
			if (!(penis == null))
			{
				float num = Mathf.InverseLerp(0f, base.currentDuration, timer);
				num = ((num > 0.5f) ? (1f - num) : num);
				num *= 2f;
				num = num.OutPow(outPower);
				float currentAngleAgainsGravity = Mathf.Lerp(0f, maxAngle, num);
				penis.currentAngleAgainsGravity = currentAngleAgainsGravity;
			}
		}
	}
}
