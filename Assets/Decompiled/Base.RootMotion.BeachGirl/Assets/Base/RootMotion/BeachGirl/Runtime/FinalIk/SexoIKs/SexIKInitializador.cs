using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.Globales.Mapas;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	[RequireComponent(typeof(LookAtIK))]
	[RequireComponent(typeof(SexIKUpdater))]
	public class SexIKInitializador : CustomMonobehaviour, IIKInitializador
	{
		public bool aplicarPosicionesDeEffector = true;

		public Vector3 axisEurleOffset;

		public Vector3 userAxisEurleOffset = new Vector3(0f, 0f, 0f);

		public bool actualizarAxis = true;

		private SexIKUpdater m_updater;

		protected LookAtIK m_LookAtIK;

		protected ICharacter m_Character;

		protected IVagHole m_vag;

		protected IAnusHole m_ano;

		private Transform m_hipsBone;

		private Transform m_spine01Bone;

		private Transform m_thingsRBone;

		private Transform m_thingsLBone;

		private Transform m_vagEntradaBone;

		private Transform m_anoEntradaBone;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_spine01Proxy;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_hipsProxy;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_thingsRProxy;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_thingsLProxy;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_vagEntradaProxy;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_anoEntradaProxy;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_EntradaProxy;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_spine01Real;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_hipsReal;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_thingsRReal;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_thingsLReal;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_vagEntradaReal;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_anoEntradaReal;

		private bool m_initiated;

		Vector3 IIKInitializador.axisEurleOffset
		{
			get
			{
				return axisEurleOffset;
			}
			set
			{
				axisEurleOffset = value;
			}
		}

		public LookAtIK lookAtIK
		{
			get
			{
				if (m_LookAtIK == null)
				{
					m_LookAtIK = GetComponent<LookAtIK>();
					return m_LookAtIK;
				}
				return m_LookAtIK;
			}
		}

		public Transform lokingBone => m_EntradaProxy;

		public Transform spine01Bone => m_spine01Bone;

		public Transform hipsBone => m_hipsBone;

		public Transform thingsRBone => m_thingsRBone;

		public Transform thingsLBone => m_thingsLBone;

		public Transform vagEntradaBone => m_vagEntradaBone;

		public Transform anoEntradaBone => m_anoEntradaBone;

		public Transform spine01Proxy => m_spine01Proxy;

		public Transform hipsProxy => m_hipsProxy;

		public Transform thingsRProxy => m_thingsRProxy;

		public Transform thingsLProxy => m_thingsLProxy;

		public Transform vagEntradaProxy => m_vagEntradaProxy;

		public Transform anoEntradaProxy => m_anoEntradaProxy;

		public Transform EntradaProxy => m_EntradaProxy;

		public Transform hipsReal => m_hipsReal;

		public Transform spine01Real => m_spine01Real;

		public Transform thingsRReal => m_thingsRReal;

		public Transform thingsLReal => m_thingsLReal;

		public Transform vagEntradaReal => m_vagEntradaReal;

		public Transform anoEntradaReal => m_anoEntradaReal;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			SetDefaultCurve();
		}

		public void SetDefaultCurve()
		{
			LookAtIK lookAtIK = ((!(m_LookAtIK == null)) ? m_LookAtIK : GetComponent<LookAtIK>());
			Keyframe[] array = new Keyframe[2]
			{
				new Keyframe(0f, 0.2f),
				new Keyframe(1f, 1f)
			};
			array[1].inTangent = 1f;
			lookAtIK.solver.spineWeightCurve = new AnimationCurve(array);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = GetComponent<SexIKUpdater>();
			if (!m_updater.isAwaken)
			{
				m_updater.ManualAwake();
			}
			m_LookAtIK = GetComponent<LookAtIK>();
			m_LookAtIK.solver.IKPositionWeight = 0f;
			m_Character = GetComponentInParent<ICharacter>();
			m_vag = m_Character.GetComponentInChildren<IVagHole>();
			m_ano = m_Character.GetComponentInChildren<IAnusHole>();
			m_LookAtIK.SetAnimator(m_Character.bodyAnimator);
			m_Character.stared += Cha_stared;
			m_vag.stared += M_hole_stared;
			m_ano.stared += M_hole_stared;
			m_updater.updating += M_updater_updating;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_updater)
			{
				m_updater.updating -= M_updater_updating;
			}
		}

		private void M_hole_stared(object sender)
		{
			if (m_vag.isStared && m_ano.isStared && m_Character.isStared)
			{
				SetChain();
			}
		}

		protected void Cha_stared(object obj)
		{
			if (m_vag.isStared && m_ano.isStared && m_Character.isStared)
			{
				SetChain();
			}
		}

		private void SetChain()
		{
			if (!m_initiated)
			{
				Animator componentInChildren = m_Character.GetComponentInChildren<Animator>();
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				Transform parent = base.transform.CreateChild("RealRoot");
				Transform parent2 = base.transform.CreateChild("ProxyRoot");
				m_spine01Bone = TryGetBones(instance.Spine01, componentInChildren);
				m_hipsBone = TryGetBones(instance.Hip, componentInChildren);
				m_thingsRBone = TryGetBones(instance.Thigh_R, componentInChildren);
				m_thingsLBone = TryGetBones(instance.Thigh_L, componentInChildren);
				m_vagEntradaBone = m_vag.entrada;
				m_anoEntradaBone = m_ano.entrada;
				m_spine01Real = m_spine01Bone.CloneTransform();
				m_hipsReal = m_hipsBone.CloneTransform();
				m_thingsRReal = m_thingsRBone.CloneTransform();
				m_thingsLReal = m_thingsLBone.CloneTransform();
				m_vagEntradaReal = m_vagEntradaBone.CloneTransform();
				m_anoEntradaReal = m_anoEntradaBone.CloneTransform();
				m_spine01Real.parent = parent;
				m_hipsReal.parent = m_spine01Real;
				m_thingsRReal.parent = m_hipsReal;
				m_thingsLReal.parent = m_hipsReal;
				m_vagEntradaReal.parent = m_hipsReal;
				m_anoEntradaReal.parent = m_hipsReal;
				m_spine01Proxy = m_spine01Real.CloneTransform();
				m_hipsProxy = m_hipsReal.CloneTransform();
				m_thingsRProxy = m_thingsRReal.CloneTransform();
				m_thingsLProxy = m_thingsLReal.CloneTransform();
				m_vagEntradaProxy = m_vagEntradaReal.CloneTransform();
				m_anoEntradaProxy = m_anoEntradaReal.CloneTransform();
				m_spine01Proxy.parent = parent2;
				m_hipsProxy.parent = m_spine01Proxy;
				m_thingsRProxy.parent = m_hipsProxy;
				m_thingsLProxy.parent = m_hipsProxy;
				m_vagEntradaProxy.parent = m_hipsProxy;
				m_anoEntradaProxy.parent = m_hipsProxy;
				FollowReales();
				m_EntradaProxy = m_vagEntradaProxy;
				if (!m_LookAtIK.solver.SetChain(new Transform[1] { m_spine01Proxy }, m_hipsProxy, null, m_EntradaProxy))
				{
					throw new InvalidOperationException();
				}
				FixAxis(TipoDeSexIK.vag);
				m_initiated = true;
			}
		}

		private void M_updater_updating()
		{
			if (m_initiated)
			{
				FollowReales();
			}
		}

		public void FollowReales()
		{
			m_spine01Real.SetPositionAndRotation(m_spine01Bone.position, m_spine01Bone.rotation);
			m_hipsReal.SetPositionAndRotation(m_hipsBone.position, m_hipsBone.rotation);
			m_thingsRReal.SetPositionAndRotation(m_thingsRBone.position, m_thingsRBone.rotation);
			m_thingsLReal.SetPositionAndRotation(m_thingsLBone.position, m_thingsLBone.rotation);
			m_vagEntradaReal.SetPositionAndRotation(m_vagEntradaBone.position, m_vagEntradaBone.rotation);
			m_anoEntradaReal.SetPositionAndRotation(m_anoEntradaBone.position, m_anoEntradaBone.rotation);
			m_spine01Proxy.SetPositionAndRotation(m_spine01Bone.position, m_spine01Bone.rotation);
			m_hipsProxy.SetPositionAndRotation(m_hipsBone.position, m_hipsBone.rotation);
			m_thingsRProxy.SetPositionAndRotation(m_thingsRBone.position, m_thingsRBone.rotation);
			m_thingsLProxy.SetPositionAndRotation(m_thingsLBone.position, m_thingsLBone.rotation);
			m_vagEntradaProxy.SetPositionAndRotation(m_vagEntradaBone.position, m_vagEntradaBone.rotation);
			m_anoEntradaProxy.SetPositionAndRotation(m_anoEntradaBone.position, m_anoEntradaBone.rotation);
			if (aplicarPosicionesDeEffector)
			{
				IKEffector effector = m_updater.fullBodyBipedIK.solver.GetEffector(FullBodyBipedEffector.Body);
				Transform obj = m_spine01Real;
				Vector3 position = (m_spine01Proxy.position = Vector3.Lerp(m_spine01Real.position, effector.position, effector.positionWeight));
				obj.position = position;
				Vector3 vector2 = m_hipsProxy.position - (m_thingsRProxy.position + m_thingsLProxy.position) / 2f;
				IKEffector effector2 = m_updater.fullBodyBipedIK.solver.GetEffector(FullBodyBipedEffector.LeftThigh);
				IKEffector effector3 = m_updater.fullBodyBipedIK.solver.GetEffector(FullBodyBipedEffector.RightThigh);
				Vector3 vector3 = Vector3.Lerp(m_thingsLProxy.position, effector2.position, effector2.positionWeight);
				Vector3 vector4 = Vector3.Lerp(m_thingsRReal.position, effector3.position, effector3.positionWeight);
				Transform obj2 = m_hipsReal;
				position = (m_hipsProxy.position = (vector3 + vector4) / 2f + vector2);
				obj2.position = position;
			}
		}

		public void FixAxis(TipoDeSexIK tipo)
		{
			if (actualizarAxis)
			{
				IHole hole;
				switch (tipo)
				{
				case TipoDeSexIK.vag:
					hole = m_vag;
					m_EntradaProxy = m_vagEntradaProxy;
					break;
				case TipoDeSexIK.anal:
					hole = m_ano;
					m_EntradaProxy = m_anoEntradaProxy;
					break;
				default:
					throw new ArgumentOutOfRangeException(tipo.ToString());
				}
				Vector3 normalized = (hole.entrada.position - m_hipsBone.position).normalized;
				m_LookAtIK.solver.head.axis = Quaternion.Inverse(m_LookAtIK.solver.head.transform.rotation) * Quaternion.Euler(axisEurleOffset + userAxisEurleOffset) * normalized;
				for (int i = 0; i < m_LookAtIK.solver.spine.Length; i++)
				{
					IKSolverLookAt.LookAtBone obj = m_LookAtIK.solver.spine[i];
					obj.axis = Quaternion.Inverse(obj.transform.rotation) * Quaternion.Euler(axisEurleOffset + userAxisEurleOffset) * normalized;
				}
			}
		}

		private static void TryAddBonesToSpine(Transform bone, IList<Transform> target)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			target.Add(bone);
		}

		private static Transform TryGetBones(string boneName, Animator Animator)
		{
			if (string.IsNullOrEmpty(boneName))
			{
				return null;
			}
			return Animator.GetBoneTransform(boneName);
		}

		private void OnDrawGizmosSelected()
		{
			if (m_initiated && Application.isPlaying)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawSphere(m_spine01Proxy.position, 0.01f);
				Gizmos.DrawSphere(m_hipsProxy.position, 0.01f);
				Gizmos.DrawSphere(m_thingsRProxy.position, 0.01f);
				Gizmos.DrawSphere(m_thingsLProxy.position, 0.01f);
				Gizmos.DrawSphere(m_vagEntradaProxy.position, 0.01f);
				Gizmos.DrawSphere(m_anoEntradaProxy.position, 0.01f);
				Gizmos.DrawLine(m_spine01Proxy.position, m_hipsProxy.position);
				Gizmos.DrawLine(m_hipsProxy.position, m_thingsRProxy.position);
				Gizmos.DrawLine(m_hipsProxy.position, m_thingsLProxy.position);
				Gizmos.DrawLine(m_hipsProxy.position, m_vagEntradaProxy.position);
				Gizmos.DrawLine(m_hipsProxy.position, m_anoEntradaProxy.position);
				Gizmos.color = Color.magenta;
				Gizmos.DrawSphere(m_spine01Real.position, 0.01f);
				Gizmos.DrawSphere(m_hipsReal.position, 0.01f);
				Gizmos.DrawSphere(m_thingsRReal.position, 0.01f);
				Gizmos.DrawSphere(m_thingsLReal.position, 0.01f);
				Gizmos.DrawSphere(m_vagEntradaReal.position, 0.01f);
				Gizmos.DrawSphere(m_anoEntradaReal.position, 0.01f);
				Gizmos.DrawLine(m_spine01Real.position, m_hipsReal.position);
				Gizmos.DrawLine(m_hipsReal.position, m_thingsRReal.position);
				Gizmos.DrawLine(m_hipsReal.position, m_thingsLReal.position);
				Gizmos.DrawLine(m_hipsReal.position, m_vagEntradaReal.position);
				Gizmos.DrawLine(m_hipsReal.position, m_anoEntradaReal.position);
			}
		}
	}
}
