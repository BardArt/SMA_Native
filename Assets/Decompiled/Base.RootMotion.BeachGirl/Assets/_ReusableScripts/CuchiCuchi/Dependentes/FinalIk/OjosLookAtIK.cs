using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class OjosLookAtIK : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class OjoConfig
		{
			[Range(0f, 180f)]
			public float maxAngle = 45f;

			[Range(0f, 180f)]
			public float maxHorizontalAngle = 26f;

			[Range(0f, 180f)]
			public float maxVerticalAngle = 18f;
		}

		[Range(0f, 1f)]
		public float IKPositionWeight;

		public Vector3 IKPosition;

		[Range(0f, 1f)]
		public float ojoLWeight = 0.8f;

		[Range(0f, 1f)]
		public float ojoRWeight = 0.8f;

		public OjoConfig OjoLConfig = new OjoConfig();

		public OjoConfig OjoRConfig = new OjoConfig();

		public float verticalAngleR;

		public float horizontalAngleR;

		public float verticalAngleL;

		public float horizontalAngleL;

		private Animator m_Animator;

		private Transform head;

		private Transform m_ojol;

		private Transform m_ojor;

		private Vector3 m_initialAnimatorOjoLForward;

		private Vector3 m_initialAnimatorOjoRForward;

		private Vector3 m_initialLocalOjoLForward;

		private Vector3 m_initialLocalOjoRForward;

		private Vector3 m_initialLocalOjoLUp;

		private Vector3 m_initialLocalOjoRUp;

		private Vector3 m_initialLocalOjoLRight;

		private Vector3 m_initialLocalOjoRRight;

		public Transform ojoL => m_ojol;

		public Transform ojoR => m_ojor;

		public float verticalModR => Mathf.InverseLerp(0f, Mathf.Min(OjoRConfig.maxVerticalAngle, OjoRConfig.maxAngle), Mathf.Abs(verticalAngleR)) * (float)((!(verticalAngleR < 0f)) ? 1 : (-1));

		public float verticalModL => Mathf.InverseLerp(0f, Mathf.Min(OjoLConfig.maxVerticalAngle, OjoLConfig.maxAngle), Mathf.Abs(verticalAngleL)) * (float)((!(verticalAngleL < 0f)) ? 1 : (-1));

		public Vector3 ojoLCurrentForward => m_ojol.TransformDirection(m_initialAnimatorOjoLForward);

		public Vector3 ojoRCurrentForward => m_ojor.TransformDirection(m_initialAnimatorOjoRForward);

		public Matrix4x4 ojoLToHead => Math3dTvalle.WorldIsTransform(m_ojol, head);

		public Matrix4x4 ojoRToHead => Math3dTvalle.WorldIsTransform(m_ojor, head);

		public event Action<OjosLookAtIK> solved;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(Animator anim)
		{
			if (anim == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			m_Animator = anim;
			head = m_Animator.GetBoneTransform(HumanBodyBones.Head);
			m_ojol = m_Animator.GetBoneTransform(HumanBodyBones.LeftEye);
			m_ojor = m_Animator.GetBoneTransform(HumanBodyBones.RightEye);
			Matrix4x4 matrix4x = ojoLToHead;
			Matrix4x4 matrix4x2 = ojoRToHead;
			m_initialLocalOjoLForward = matrix4x.MultiplyVector(Vector3.forward);
			m_initialLocalOjoRForward = matrix4x2.MultiplyVector(Vector3.forward);
			m_initialLocalOjoLUp = matrix4x.MultiplyVector(Vector3.up);
			m_initialLocalOjoRUp = matrix4x2.MultiplyVector(Vector3.up);
			m_initialLocalOjoLRight = matrix4x.MultiplyVector(Vector3.right);
			m_initialLocalOjoRRight = matrix4x2.MultiplyVector(Vector3.right);
			m_initialAnimatorOjoLForward = m_ojol.InverseTransformDirection(anim.transform.forward);
			m_initialAnimatorOjoRForward = m_ojor.InverseTransformDirection(anim.transform.forward);
			Initialize();
			ManualStart();
		}

		public void Solve()
		{
			if (!(IKPositionWeight <= 0f) && m_Animator.isActiveAndEnabled)
			{
				if (ojoLWeight > 0f)
				{
					solve(m_ojol, head, m_initialLocalOjoLForward, m_initialLocalOjoLUp, m_initialLocalOjoLRight, IKPosition, IKPositionWeight * ojoLWeight, OjoLConfig.maxAngle, OjoLConfig.maxHorizontalAngle, OjoLConfig.maxVerticalAngle);
				}
				if (ojoRWeight > 0f)
				{
					solve(m_ojor, head, m_initialLocalOjoRForward, m_initialLocalOjoRUp, m_initialLocalOjoRRight, IKPosition, IKPositionWeight * ojoRWeight, OjoRConfig.maxAngle, OjoRConfig.maxHorizontalAngle, OjoRConfig.maxVerticalAngle);
				}
				Math3dTvalle.GetDirectionAngle(out verticalAngleL, out horizontalAngleL, Quaternion.LookRotation(head.TransformDirection(m_initialLocalOjoLForward), head.TransformDirection(m_initialLocalOjoLUp)), m_ojol.forward, polarity: true);
				Math3dTvalle.GetDirectionAngle(out verticalAngleR, out horizontalAngleR, Quaternion.LookRotation(head.TransformDirection(m_initialLocalOjoRForward), head.TransformDirection(m_initialLocalOjoRUp)), m_ojor.forward, polarity: true);
				if (this.solved != null)
				{
					this.solved(this);
				}
			}
		}

		private static void solve(Transform eye, Transform head, Vector3 initialLocalOjoForward, Vector3 initialLocalOjoUp, Vector3 initialLocalOjoRight, Vector3 IKPosition, float w, float maxAngle, float maxAngleH, float maxAngleV)
		{
			Vector3 vector = head.TransformDirection(initialLocalOjoForward);
			Vector3 normalized = (IKPosition - eye.transform.position).normalized;
			Vector3 targetForward = Vector3.Lerp(vector, normalized, w).normalized;
			GetClamp(ref targetForward, eye, head, initialLocalOjoForward, initialLocalOjoUp, initialLocalOjoRight, maxAngle, maxAngleH, maxAngleV);
			LookAt(eye, vector, targetForward, w);
		}

		private static void GetClamp(ref Vector3 targetForward, Transform eye, Transform head, Vector3 initialLocalOjoForward, Vector3 initialLocalOjoUp, Vector3 initialLocalOjoRight, float maxAngle, float maxAngleH, float maxAngleV)
		{
			Vector3 vector = head.TransformDirection(initialLocalOjoUp);
			Vector3 forward = head.TransformDirection(initialLocalOjoForward);
			Vector3 planeNormal = head.TransformDirection(initialLocalOjoRight);
			targetForward = Math3dTvalle.LimitDirectionAngleV2(forward, targetForward, maxAngle);
			Vector3 vector2 = Math3dTvalle.LimitDirectionAngleOnPlaneV2(forward, targetForward, planeNormal, maxAngleV);
			Vector3 vector3 = Math3dTvalle.LimitDirectionAngleOnPlaneV2(forward, targetForward, vector, maxAngleH);
			Matrix4x4 identity = Matrix4x4.identity;
			identity.SetTRS(eye.position, Quaternion.LookRotation(forward, vector), Vector3.one);
			Matrix4x4 inverse = identity.inverse;
			Vector3 vector4 = inverse.MultiplyVector(vector2);
			Vector3 vector5 = inverse.MultiplyVector(vector3);
			Vector3 vector6 = new Vector3(vector5.x, vector4.y, Mathf.Max(vector5.z, vector4.z));
			targetForward = identity.MultiplyVector(vector6);
		}

		private static void solve(Transform eye, Vector3 initialLocalOjoForward, Vector3 initialLocalOjoUp, Vector3 initialLocalOjoRight, Vector3 IKPosition, float w, float maxAngle, float maxAngleH, float maxAngleV)
		{
			Vector3 vector = eye.TransformDirection(initialLocalOjoForward);
			Vector3 normalized = (IKPosition - eye.transform.position).normalized;
			Vector3 targetForward = Vector3.Lerp(vector, normalized, w).normalized;
			GetClamp(ref targetForward, eye, initialLocalOjoForward, initialLocalOjoUp, initialLocalOjoRight, maxAngle, maxAngleH, maxAngleV);
			LookAt(eye, vector, targetForward, w);
		}

		private static void GetClamp(ref Vector3 targetForward, Transform eye, Vector3 initialLocalOjoForward, Vector3 initialLocalOjoUp, Vector3 initialLocalOjoRight, float maxAngle, float maxAngleH, float maxAngleV)
		{
			Vector3 planeNormal = eye.TransformDirection(initialLocalOjoUp);
			Vector3 forward = eye.TransformDirection(initialLocalOjoForward);
			Vector3 planeNormal2 = eye.TransformDirection(initialLocalOjoRight);
			targetForward = Math3dTvalle.LimitDirectionAngleV2(forward, targetForward, maxAngle);
			Vector3 vector = Math3dTvalle.LimitDirectionAngleOnPlaneV2(forward, targetForward, planeNormal2, maxAngleV);
			Vector3 vector2 = Math3dTvalle.LimitDirectionAngleOnPlaneV2(forward, targetForward, planeNormal, maxAngleH);
			targetForward = (vector + vector2).normalized;
		}

		private static void LookAt(Transform t, Vector3 forward, Vector3 direction, float weight)
		{
			Quaternion quaternion = Quaternion.FromToRotation(forward, direction);
			Quaternion rotation = t.rotation;
			t.rotation = Quaternion.Lerp(rotation, quaternion * rotation, weight);
		}

		private void OnDrawGizmosSelected()
		{
			Color yellow = Color.yellow;
			yellow.a = IKPositionWeight;
			if ((bool)m_ojol)
			{
				DebugExtension.DrawArrow(m_ojol.position, IKPosition - m_ojol.position, yellow);
			}
			if ((bool)m_ojor)
			{
				DebugExtension.DrawArrow(m_ojor.position, IKPosition - m_ojor.position, yellow);
			}
		}
	}
}
