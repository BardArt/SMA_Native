using Assets.FinalIk;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt.Testing
{
	public sealed class LookAtSetTargetToTransformadorTesting : CustomUpdatedMonobehaviourBase, LookAtIK_TargetTransformer.IProveedorDeTarget
	{
		public Transform target;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public bool TryObtener(LookAtTargetWieghtParCollection.EvaluadorDeRango evaluadorEnRango, Vector3 bodyForward, Vector3 posicionGlobalOrigen, float minDistance, out Vector3 targetPosition, out float velocityMod, out float w)
		{
			velocityMod = 1f;
			if (target == null)
			{
				targetPosition = Vector3.zero;
				w = 0f;
				return false;
			}
			targetPosition = target.position;
			w = 1f;
			return true;
		}
	}
}
