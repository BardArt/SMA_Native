using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.IK;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt
{
	[RequireComponent(typeof(ILookAtHeadTargets))]
	public sealed class LookAtIK_version3 : CustomMonobehaviour, ILookAtIK, ILookAtSolverIK, ILookAt, IComponentStartable
	{
		[SerializeField]
		private LookAtIK_TargetTransformer m_Spine;

		[SerializeField]
		private LookAtIK_TargetTransformer m_NeckAndHead;

		[SerializeField]
		[ReadOnlyUI]
		private FemaleAnimController m_FemaleAnimController;

		private ILookAtHeadTargets m_targets;

		public Vector3 preUpdateHeadPosition => m_NeckAndHead.preUpdateHeadPosition;

		public Quaternion preUpdateHeadRotation => m_NeckAndHead.preUpdateHeadRotation;

		public Vector3 preUpdateSpinePosition => m_NeckAndHead.preUpdateSpinePosition;

		public Quaternion preUpdateSpineRotation => m_NeckAndHead.preUpdateSpineRotation;

		public Vector3 postUpdateHeadPosition => m_NeckAndHead.postUpdateHeadPosition;

		public Quaternion postUpdateHeadRotation => m_NeckAndHead.postUpdateHeadRotation;

		public Vector3 postUpdateSpinePosition => m_NeckAndHead.postUpdateSpinePosition;

		public Quaternion postUpdateSpineRotation => m_NeckAndHead.postUpdateSpineRotation;

		public ILookAtHeadTargets targets => m_targets;

		public LookAtIK mainLookAtIK => m_NeckAndHead.lookAtIK;

		public LookAtEstadisticas estadisticasHaciaTarget => m_NeckAndHead.estadisticasHaciaTarget;

		public LookAtEstadisticas estadisticasHead => m_NeckAndHead.estadisticasHead;

		public float weight => m_NeckAndHead.weight;

		public bool estaMirando => weight > 0f;

		public Vector3 mirandoWorldPosition => m_NeckAndHead.lastProvidedTargetPosition;

		public bool estaMirandoIzquierda
		{
			get
			{
				if (estaMirando)
				{
					return m_NeckAndHead.estaMirandoIzquierda;
				}
				return false;
			}
		}

		public bool estaMirandoDerecha
		{
			get
			{
				if (estaMirando)
				{
					return m_NeckAndHead.estaMirandoDerecha;
				}
				return false;
			}
		}

		public event Action<ILookAtIK> updating;

		public event ILookAtHandlerHorizontalChange onCambioDeOrientacionHorizontal;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_Spine == null)
			{
				throw new ArgumentNullException("m_Spine", "m_Spine null reference.");
			}
			if (m_NeckAndHead == null)
			{
				throw new ArgumentNullException("m_NeckAndHead", "m_NeckAndHead null reference.");
			}
			m_targets = GetComponent<ILookAtHeadTargets>();
			if (m_targets == null)
			{
				throw new ArgumentNullException("m_targets", "m_targets null reference.");
			}
			m_FemaleAnimController = this.GetComponentEnRoot<FemaleAnimController>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_NeckAndHead.updating += OnHeadUpdating;
			m_NeckAndHead.onCambioDeOrientacionHorizontal += M_NeckAndHead_onCambioDeOrientacionHorizontal;
			m_Spine.updating += M_Spine_updating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_NeckAndHead)
			{
				m_NeckAndHead.updating -= OnHeadUpdating;
				m_NeckAndHead.onCambioDeOrientacionHorizontal -= M_NeckAndHead_onCambioDeOrientacionHorizontal;
			}
			if ((bool)m_Spine)
			{
				m_Spine.updating -= M_Spine_updating;
			}
		}

		private void M_NeckAndHead_onCambioDeOrientacionHorizontal(LookAtIK_TargetTransformer obj)
		{
			this.onCambioDeOrientacionHorizontal?.Invoke(this);
		}

		private void OnHeadUpdating(LookAtIK_TargetTransformer obj)
		{
			this.updating?.Invoke(this);
		}

		private void M_Spine_updating(LookAtIK_TargetTransformer obj)
		{
			if (m_FemaleAnimController.animatedPoseID == FemaleAnimatedPoseIDs.None && m_FemaleAnimController.EstaEnLocomotion())
			{
				m_Spine.TransformerWeight = 1f;
			}
			else
			{
				m_Spine.TransformerWeight = 0f;
			}
		}
	}
}
