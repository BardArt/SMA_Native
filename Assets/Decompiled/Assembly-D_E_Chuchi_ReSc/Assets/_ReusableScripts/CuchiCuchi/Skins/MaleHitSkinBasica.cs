using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class MaleHitSkinBasica : Skin, ISideable, IBoneReferenceable, IHitSkin
	{
		private bool m_IsHitSkinInit;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_boneTarget;

		[SerializeField]
		[ReadOnlyUI]
		private Skin m_visualSkin;

		Transform IBoneReferenceable.bone => boneTarget;

		public override bool skinMeshIsHidden => true;

		public Transform boneTarget => m_boneTarget;

		public Skin visualSkin => m_visualSkin;

		public bool isHitSkinInit => m_IsHitSkinInit;

		public abstract Rigidbody rigid { get; }

		public abstract Side side { get; }

		public abstract ParteQuePuedeEstimular parteQuePuedeEstimular { get; }

		public abstract List<Collider> skinColliders { get; }

		public abstract HashSet<Collider> skinCollidersSet { get; }

		public static MaleHitSkinBasica ObtenerSkinDeCollider(Collider arg1)
		{
			if (arg1.TryGetComponent<ColliderDeEmulatedMaleHitSkin>(out var component))
			{
				return component.owner;
			}
			Rigidbody attachedRigidbody = arg1.attachedRigidbody;
			if (attachedRigidbody != null && attachedRigidbody.TryGetComponent<MaleHitSkinBasica>(out var component2))
			{
				return component2;
			}
			return null;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		protected void InitBasica(Transform boneTarget, Skin VisualSkin)
		{
			if (boneTarget == null)
			{
				throw new ArgumentNullException("boneTarget", "boneTarget null reference.");
			}
			m_IsHitSkinInit = true;
			m_boneTarget = boneTarget;
			m_visualSkin = VisualSkin;
			Initialize();
			FollowTargetBone();
			ManualStart();
		}

		public void FollowTargetBone()
		{
			base.transform.position = m_boneTarget.position;
			base.transform.rotation = m_boneTarget.rotation;
		}

		public void IgnorarCollisiones(Collider other, bool ignore)
		{
			ExtendedMonoBehaviour.IgnorarCollisiones(other, skinColliders, ignore);
		}

		public abstract bool PointIsInside(Vector3 worldPoint);
	}
}
