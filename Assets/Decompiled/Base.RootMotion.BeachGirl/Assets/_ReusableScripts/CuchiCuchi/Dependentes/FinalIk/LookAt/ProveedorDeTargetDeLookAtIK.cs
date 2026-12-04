using Assets.FinalIk;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt
{
	[RequireComponent(typeof(LookAtIKTargets))]
	public sealed class ProveedorDeTargetDeLookAtIK : CustomMonobehaviour, LookAtIK_TargetTransformer.IProveedorDeTarget, ILookAtHeadTargets
	{
		private LookAtIKTargets m_targets;

		public LookAtTargetWieghtParCollection primariosCollection => m_targets.primariosCollection;

		public LookAtTargetWieghtParCollection segundariosCollection => m_targets.segundariosCollection;

		public LookAtIKTargets.Targets primarios => m_targets.primarios;

		public LookAtIKTargets.Targets segundarios => m_targets.segundarios;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_targets = GetComponent<LookAtIKTargets>();
		}

		public bool TryObtener(LookAtTargetWieghtParCollection.EvaluadorDeRango evaluadorEnRango, Vector3 bodyForward, Vector3 posicionGlobalOrigen, float minDistance, out Vector3 targetPosition, out float velocityMod, out float w)
		{
			return LookAtTargetWieghtParCollection.CalcularCurrentTargetConPrioridad(primariosCollection, segundariosCollection, evaluadorEnRango, bodyForward, posicionGlobalOrigen, out targetPosition, out w, out velocityMod, minDistance);
		}
	}
}
