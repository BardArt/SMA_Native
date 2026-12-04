using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[RequireComponent(typeof(PenisLinearChain))]
	public sealed class Finger : Penetrador
	{
		public const float disminucionDeMasa = 15f;

		private IFingerLookAtTargetProividor m_IFingerLookAtTargetProividor;

		public override Renderer mainRenderer => null;

		public override IReadOnlyList<Renderer> allRenderer => null;

		public override Transform lookAtTarget
		{
			get
			{
				if (!(m_IFingerLookAtTargetProividor?.lookAtTarget == null))
				{
					return m_IFingerLookAtTargetProividor.lookAtTarget;
				}
				return base.@base.physicBone.transform;
			}
		}

		public override bool IsBlocked()
		{
			return false;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IFingerLookAtTargetProividor = GetComponent<IFingerLookAtTargetProividor>();
			if (m_IFingerLookAtTargetProividor == null)
			{
				Debug.LogWarning("Finger no tiene lookat target provider, se usara el target por defecto", this);
			}
			ModificadorDeMasaDeContactosUser componentNotNull = this.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
			componentNotNull.InitializedIgnoring();
			componentNotNull.GetAgaintsLayerModificable(12).ObtenerModificadorNotNull(this).valor.valor = 1f / 15f;
			componentNotNull.GetAgaintsLayerModificable(14).ObtenerModificadorNotNull(this).valor.valor = 1f / 150f;
			componentNotNull.GetAgaintsLayerModificable(18).ObtenerModificadorNotNull(this).valor.valor = 1f / 150f;
			componentNotNull.GetAgaintsLayerModificable(24).ObtenerModificadorNotNull(this).valor.valor = 0.5f;
		}
	}
}
