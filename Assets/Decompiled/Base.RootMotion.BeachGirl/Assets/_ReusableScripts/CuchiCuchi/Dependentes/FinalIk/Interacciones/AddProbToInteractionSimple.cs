using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.Miscellaneous.Transforms;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Animations;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public sealed class AddProbToInteractionSimple : InteraccionObjectComienzaTerminaCallBacks
	{
		[SerializeField]
		private bool m_changeParent = true;

		[SerializeField]
		private bool m_instanciarPrefab;

		[SerializeField]
		private GameObject m_prefab;

		[Header("es el bone o transfrom de la interaccion, se seguira la representacion de este transform, pero del character")]
		[SerializeField]
		private Transform m_initialTransform;

		[Space]
		[Space]
		[SerializeField]
		private Vector3 m_positionOffSet;

		[SerializeField]
		private Vector3 m_rotationOffSet;

		[SerializeField]
		private bool m_followHunanBone;

		[SerializeField]
		private HumanBodyBones m_humnaBone;

		[Header("si no es HumanBodyBones")]
		[SerializeField]
		private Transform m_toFollow;

		[Header("Opcional")]
		[SerializeField]
		private Transform m_PointAtTarget;

		private MatrixFollower m_follower;

		private LookAtConstraint m_LookAtConstraint;

		private GameObject m_clone;

		private Vector3 m_defOffset;

		private Quaternion m_defOffsetRot;

		public MatrixFollower follower => m_follower;

		protected override void OnStaring(InteractionSystem interactionSystem)
		{
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_prefab == null)
			{
				throw new ArgumentNullException("m_prefab", "m_prefab null reference.");
			}
			if (m_instanciarPrefab)
			{
				if (m_changeParent)
				{
					m_clone = UnityEngine.Object.Instantiate(m_prefab, base.transform, worldPositionStays: false);
				}
				else
				{
					m_clone = UnityEngine.Object.Instantiate(m_prefab);
				}
			}
			else
			{
				m_clone = m_prefab;
				if (m_changeParent)
				{
					m_clone.transform.parent = base.transform;
				}
			}
			m_clone.SetActive(value: true);
			m_clone.SetActive(value: false);
			if (m_initialTransform == null)
			{
				throw new ArgumentNullException("m_initialTransform", "m_initialTransform null reference.");
			}
			m_defOffset = m_initialTransform.InverseTransformPoint(m_clone.transform.position);
			m_defOffsetRot = Quaternion.Inverse(m_initialTransform.rotation) * m_clone.transform.rotation;
		}

		protected override void OnComienza()
		{
			if ((bool)m_follower)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			if ((bool)m_LookAtConstraint)
			{
				UnityEngine.Object.Destroy(m_LookAtConstraint);
			}
			m_clone.SetActive(value: true);
			m_follower = m_clone.AddComponent<MatrixFollower>();
			m_follower.initType = MatrixFollowerBase.InitType.custom;
			m_follower.followOnEnable = true;
			if (!m_followHunanBone)
			{
				m_follower.target = m_toFollow;
			}
			else
			{
				Transform boneTransform = (GetComponentInParent<ICharacter>() ?? throw new ArgumentNullException("charr", "charr null reference.")).bodyAnimator.GetBoneTransform(m_humnaBone);
				m_follower.target = boneTransform;
			}
			m_clone.transform.position = m_follower.target.TransformPoint(m_defOffset);
			m_clone.transform.rotation = m_follower.target.rotation * m_defOffsetRot;
			m_follower.updateEvent = GlobalUpdater.UpdateType.lateUpdateCameraController;
			m_follower.localOffset = m_positionOffSet;
			m_follower.localRotOffset = Quaternion.Euler(m_rotationOffSet);
			m_follower.followScale = false;
			m_follower.Init();
			m_follower.Follow();
			if (m_PointAtTarget != null)
			{
				m_LookAtConstraint = m_clone.transform.GetComponentNotNull<LookAtConstraint>();
				m_LookAtConstraint.AddSource(new ConstraintSource
				{
					weight = 1f,
					sourceTransform = m_PointAtTarget
				});
			}
		}

		protected override void OnTermina()
		{
			if ((bool)m_LookAtConstraint)
			{
				UnityEngine.Object.Destroy(m_LookAtConstraint);
			}
			if ((bool)m_follower)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			m_clone.SetActive(value: false);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_LookAtConstraint)
			{
				UnityEngine.Object.Destroy(m_LookAtConstraint);
			}
			if ((bool)m_follower)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			if ((bool)m_clone)
			{
				UnityEngine.Object.Destroy(m_clone);
			}
		}
	}
}
