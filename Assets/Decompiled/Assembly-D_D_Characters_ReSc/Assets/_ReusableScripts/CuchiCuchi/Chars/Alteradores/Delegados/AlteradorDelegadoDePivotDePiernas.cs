using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Delegados
{
	public sealed class AlteradorDelegadoDePivotDePiernas : CustomMonobehaviour
	{
		[Tooltip("si el personaje tiene puppet, es mejor arreglar la rodilla, de lo contratio es mejor false")]
		public bool fixKnee = true;

		public Vector3 offsetLocalDesdeLegR;

		public Vector3 offsetLocalDesdeLegL;

		private FemaleChar m_character;

		[SerializeField]
		[ReadOnlyUI]
		private Bone m_legL;

		[SerializeField]
		[ReadOnlyUI]
		private Bone m_legR;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_kneeR;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_kneeL;

		private IIKUpdater m_IIKUpdater;

		public event Action<AlteradorDelegadoDePivotDePiernas, Vector3> updatedR;

		public event Action<AlteradorDelegadoDePivotDePiernas, Vector3> updatedL;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<FemaleChar>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_IIKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			m_IIKUpdater.onFixingTransforms += M_IIKUpdater_iKsFixedTransforms;
			m_IIKUpdater.onAllIKsUpdating += M_IIKUpdater_onAllIKsUpdating;
			m_character.stared += M_character_stared;
		}

		private void M_character_stared(object obj)
		{
			_ = Singleton<MapasDeHuesos>.instance.mapas.femaleBodyConstaintsBonesNamesMap;
			Transform boneTransform = m_character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
			m_legL = m_character.bodyAnimator.GetBoneTransform(HumanBodyBones.LeftUpperLeg)?.GetComponentNotNull<Bone, BoneHijo>();
			m_legR = boneTransform?.GetComponentNotNull<Bone, BoneHijo>();
			m_kneeR = m_character.bodyAnimator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
			m_kneeL = m_character.bodyAnimator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
			if (m_legL == null)
			{
				throw new ArgumentNullException("m_l", "m_l null reference.");
			}
			if (m_legR == null)
			{
				throw new ArgumentNullException("m_r", "m_r null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onFixingTransforms -= M_IIKUpdater_iKsFixedTransforms;
				m_IIKUpdater.onAllIKsUpdating -= M_IIKUpdater_onAllIKsUpdating;
			}
		}

		private void M_IIKUpdater_iKsFixedTransforms(IIKUpdater obj)
		{
			if ((bool)m_legL)
			{
				m_legL.ResetRotation();
				m_legL.ResetPosition();
			}
			if ((bool)m_legR)
			{
				m_legR.ResetRotation();
				m_legR.ResetPosition();
			}
		}

		private void M_IIKUpdater_onAllIKsUpdating(IIKUpdater obj)
		{
			ApplyTo(m_legL, offsetLocalDesdeLegL, m_kneeL, fixKnee);
			ApplyTo(m_legR, offsetLocalDesdeLegR, m_kneeR, fixKnee);
			this.updatedR?.Invoke(this, offsetLocalDesdeLegR);
			this.updatedL?.Invoke(this, offsetLocalDesdeLegL);
		}

		private static void ApplyTo(Bone bone, Vector3 offSet, Transform knee, bool fixKnee)
		{
			Transform transform = bone.transform;
			Transform parent = transform.parent;
			Quaternion rotation = knee.rotation;
			Vector3 vector = parent.TransformPoint(offSet + bone.initialLocalPosition);
			Quaternion rotation2 = Quaternion.LookRotation(knee.position - vector, transform.up);
			transform.SetPositionAndRotation(vector, rotation2);
			if (fixKnee)
			{
				knee.rotation = rotation;
			}
		}
	}
}
