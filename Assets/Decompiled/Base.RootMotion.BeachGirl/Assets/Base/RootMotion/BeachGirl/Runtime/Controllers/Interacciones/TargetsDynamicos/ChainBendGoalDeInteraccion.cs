using System;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.TargetsDynamicos
{
	public sealed class ChainBendGoalDeInteraccion : AplicableBehaviour
	{
		public InteractionTarget target0;

		public InteractionTarget target1;

		public InteractionTargetTValle target2;

		public InteractionTarget target3;

		[Tooltip("zero para target0, uno para target3")]
		public float relacionWeight = 0.75f;

		public bool doCalculeEvenPaused;

		private Vector3 m_defaultLocalPositionFromT0;

		private Quaternion m_defaultLocalRotationFromT0;

		private Vector3 m_defaultLocalPositionFromT3;

		private Quaternion m_defaultLocalRotationFromT3;

		private ICharacter m_current;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_bone0;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_bone3;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_paused;

		private Vector3 m_startPosT0;

		private Vector3 m_startPosT3;

		private Vector3 m_startPosT2FromT0;

		private Vector3 m_startPosT2FromT3;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdateAfterFinalIK;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (target0 == null)
			{
				throw new ArgumentNullException("target0", "target0 null reference.");
			}
			if (target2 == null)
			{
				throw new ArgumentNullException("target2", "target2 null reference.");
			}
			if (target3 == null)
			{
				throw new ArgumentNullException("target3", "target3 null reference.");
			}
			m_defaultLocalPositionFromT0 = target0.transform.InverseTransformPoint(target2.transform.position);
			m_defaultLocalRotationFromT0 = Quaternion.Inverse(target0.transform.rotation) * target2.transform.rotation;
			m_defaultLocalPositionFromT3 = target3.transform.InverseTransformPoint(target2.transform.position);
			m_defaultLocalRotationFromT3 = Quaternion.Inverse(target3.transform.rotation) * target2.transform.rotation;
		}

		public void OnComienza(ICharacter character)
		{
			m_current = character;
			m_bone0 = ObtenerBone(target0.effectorType);
			m_bone3 = ObtenerBone(target3.effectorType);
			m_startPosT0 = m_bone0.position;
			m_startPosT3 = m_bone3.position;
			m_startPosT2FromT0 = m_bone0.transform.TransformPoint(m_defaultLocalPositionFromT0);
			m_startPosT2FromT3 = m_bone3.transform.TransformPoint(m_defaultLocalPositionFromT3);
			base.enabled = true;
		}

		public override void OnUpdateEvent1()
		{
			if (m_current == null)
			{
				return;
			}
			if (!m_paused || doCalculeEvenPaused)
			{
				float a = MathfExtension.InverseLerp(m_startPosT0, target0.transform.position, m_bone0.position);
				float b = MathfExtension.InverseLerp(m_startPosT3, target3.transform.position, m_bone3.position);
				float t = Mathf.Lerp(a, b, relacionWeight);
				Vector3 b2 = target0.transform.TransformPoint(m_defaultLocalPositionFromT0);
				Vector3 b3 = target3.transform.TransformPoint(m_defaultLocalPositionFromT3);
				Vector3 a2 = Vector3.Lerp(m_startPosT2FromT0, b2, t);
				Vector3 b4 = Vector3.Lerp(m_startPosT2FromT3, b3, t);
				target2.transform.position = Vector3.Lerp(a2, b4, relacionWeight);
			}
			else
			{
				Vector3 vector = target3.transform.TransformPoint(m_defaultLocalPositionFromT3);
				Vector3 position = target2.transform.position;
				if (!ExtendedMonoBehaviour.AlmostEqual(vector, position))
				{
					target2.transform.position = Vector3.MoveTowards(position, vector, Time.deltaTime * 0.1f);
				}
			}
		}

		public void OnPaused()
		{
			m_paused = true;
		}

		public void OnResume()
		{
			m_paused = false;
		}

		public void OnTermina()
		{
			if (target2 != null && target0 != null)
			{
				target2?.transform?.SetPositionAndRotation(target0.transform.TransformPoint(m_defaultLocalPositionFromT0), target0.transform.rotation * m_defaultLocalRotationFromT0);
			}
			if (this != null)
			{
				base.enabled = false;
			}
			m_current = null;
			m_bone0 = null;
			m_bone3 = null;
			m_paused = false;
		}

		private Transform ObtenerBone(FullBodyBipedEffector effectorType)
		{
			HumanBodyBones humanBoneId = effectorType switch
			{
				FullBodyBipedEffector.Body => HumanBodyBones.Spine, 
				FullBodyBipedEffector.LeftShoulder => HumanBodyBones.LeftUpperArm, 
				FullBodyBipedEffector.RightShoulder => HumanBodyBones.RightUpperArm, 
				FullBodyBipedEffector.LeftThigh => HumanBodyBones.LeftUpperLeg, 
				FullBodyBipedEffector.RightThigh => HumanBodyBones.RightUpperLeg, 
				FullBodyBipedEffector.LeftHand => HumanBodyBones.LeftHand, 
				FullBodyBipedEffector.RightHand => HumanBodyBones.RightHand, 
				FullBodyBipedEffector.LeftFoot => HumanBodyBones.LeftFoot, 
				FullBodyBipedEffector.RightFoot => HumanBodyBones.RightFoot, 
				_ => throw new ArgumentOutOfRangeException(effectorType.ToString()), 
			};
			return m_current.bodyAnimator.GetBoneTransform(humanBoneId);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				playTimeVisible = false,
				text = "Calular Bend Goals"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
		}

		public void CalcularBendGoalsPosition()
		{
			Transform parent = target2.transform.parent;
			Vector3 vector = parent.position - target1.transform.position;
			Vector3 vector2 = parent.position - target3.transform.position;
			float num = vector.magnitude + vector2.magnitude;
			Quaternion quaternion = Quaternion.LookRotation((vector + vector2).normalized, parent.up);
			Vector3 worldPosition = parent.position + quaternion * Vector3.forward * (num * 0.25f);
			target2.SetGoals(worldPosition, quaternion);
		}
	}
}
