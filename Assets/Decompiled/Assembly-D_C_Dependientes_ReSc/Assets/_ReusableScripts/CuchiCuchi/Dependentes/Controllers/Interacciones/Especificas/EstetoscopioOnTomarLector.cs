using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Cadenas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.Miscellaneous.Transforms;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	[Obsolete("hay q actializar", true)]
	[RequireComponent(typeof(InteractionObjectV2))]
	public sealed class EstetoscopioOnTomarLector : InteraccionObjectCallBacksPauseOnHalfTime
	{
		public Side side;

		public Transform pivot;

		public InteractionTarget interactionTarget;

		public EstetoscopioInteractions interactions;

		public CollidersParaCadenaLinearDeLargoVariable colliders;

		public Rigidbody lector;

		public TrasnformCopiadorManual copiadorDePivot;

		public List<Collider> extraColliders = new List<Collider>();

		[ReadOnlyUI]
		[SerializeField]
		private MatrixFollower m_follower;

		private InteractionObjectV2 m_InteractionObjectV2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionObjectV2 = GetComponent<InteractionObjectV2>();
			m_InteractionObjectV2.stared += M_InteractionObjectV2_stared;
			m_InteractionObjectV2.stoped += M_InteractionObjectV2_stoped;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_InteractionObjectV2.stared -= M_InteractionObjectV2_stared;
			m_InteractionObjectV2.stoped -= M_InteractionObjectV2_stoped;
		}

		private void M_InteractionObjectV2_stared(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			if (interactions?.currentUser?.character != null)
			{
				if (colliders != null)
				{
					interactions.currentUser.character.IgnorarCollosionesConManos(colliders.colliders, ignore: true);
				}
				interactions.currentUser.character.IgnorarCollosionesConManos((IReadOnlyList<Collider>)extraColliders, ignore: true);
			}
		}

		private void M_InteractionObjectV2_stoped(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			if (interactions?.currentUser?.character != null)
			{
				if (colliders != null)
				{
					interactions.currentUser.character.IgnorarCollosionesConManos(colliders.colliders, ignore: false);
				}
				interactions.currentUser.character.IgnorarCollosionesConManos((IReadOnlyList<Collider>)extraColliders, ignore: false);
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (side != Side.R && side != Side.L)
			{
				throw new InvalidOperationException();
			}
		}

		private void DestroyFollower()
		{
			if ((bool)m_follower)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			m_follower = null;
		}

		public override void OnPause()
		{
			DestroyFollower();
			if (copiadorDePivot != null)
			{
				copiadorDePivot.enabled = false;
			}
			if (!(pivot == null) && !(lector == null) && !(interactionTarget == null) && interactions?.currentUser?.character != null)
			{
				lector.isKinematic = true;
				Transform parent = lector.transform.parent;
				copiadorDePivot.target.parent = null;
				lector.transform.parent = null;
				copiadorDePivot.target.parent = parent;
				lector.transform.parent = copiadorDePivot.target;
				copiadorDePivot.target.SetPositionAndRotation(pivot.position, pivot.rotation);
				copiadorDePivot.target.parent = null;
				lector.transform.parent = null;
				copiadorDePivot.target.parent = lector.transform;
				lector.transform.parent = parent;
				Transform boneTransform = interactions.currentUser.character.bodyAnimator.GetBoneTransform((side == Side.R) ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand);
				m_follower = lector.gameObject.AddComponent<MatrixFollower>();
				m_follower.target = boneTransform;
				m_follower.initType = MatrixFollowerBase.InitType.custom;
				m_follower.followScale = false;
				m_follower.updateEvent = GlobalUpdater.UpdateType.afterAnimationConstraints;
				m_follower.Init();
				m_follower.ResetDefaultOffsets();
				m_follower.localOffset = interactionTarget.transform.InverseTransformPoint(lector.transform.position);
				m_follower.localRotOffset = Quaternion.Inverse(interactionTarget.transform.rotation) * lector.transform.rotation;
			}
		}

		public override void OnResume()
		{
			DestroyFollower();
			if (lector != null)
			{
				lector.isKinematic = false;
			}
			if (copiadorDePivot != null)
			{
				copiadorDePivot.enabled = true;
			}
		}

		protected override void OnStaring(InteractionSystem interactionSystem)
		{
		}
	}
}
