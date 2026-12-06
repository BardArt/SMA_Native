using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[RequireComponent(typeof(ConfigurableJoint))]
	public class JointForceMotionsConstraints : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			public ConfigurableJointMotion xMotion;

			public ConfigurableJointMotion yMotion;

			public ConfigurableJointMotion zMotion;
		}

		private ConfigurableJoint m_joint;

		private Rigidbody m_Rigidbody;

		public Configuracion configuracion = new Configuracion();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_joint = GetComponent<ConfigurableJoint>();
			m_Rigidbody = GetComponent<Rigidbody>();
		}

		public static void Fix(ConfigurableJoint m_joint, Rigidbody m_Rigidbody, ConfigurableJointMotion xMotion, ConfigurableJointMotion yMotion, ConfigurableJointMotion zMotion)
		{
			if (m_joint.transform != m_Rigidbody.transform)
			{
				throw new InvalidOperationException();
			}
			Rigidbody connectedBody = m_joint.connectedBody;
			if (!(connectedBody == null))
			{
				Transform transform = connectedBody.transform;
				Matrix4x4 matrix4x = default(Matrix4x4);
				matrix4x.SetTRS(m_joint.transform.position, transform.rotation, transform.lossyScale);
				Vector3 position = matrix4x.MultiplyPoint3x4(m_joint.connectedAnchor);
				Vector3 vector = m_joint.transform.InverseTransformPoint(position);
				Vector3 position2 = m_joint.anchor - vector;
				Vector3 vector2 = m_joint.transform.InverseTransformPoint(transform.position);
				Correct(xMotion, vector2.x, ref position2.x);
				Correct(yMotion, vector2.y, ref position2.y);
				Correct(zMotion, vector2.z, ref position2.z);
				connectedBody.transform.position = m_joint.transform.TransformPoint(position2);
				Vector3 direction = ((!m_Rigidbody.isKinematic) ? (connectedBody.linearVelocity - m_Rigidbody.linearVelocity) : connectedBody.linearVelocity);
				Vector3 direction2 = m_joint.transform.InverseTransformDirection(direction);
				CorrectVel(xMotion, ref direction2.x);
				CorrectVel(yMotion, ref direction2.y);
				CorrectVel(zMotion, ref direction2.z);
				Vector3 velocity = m_joint.transform.TransformDirection(direction2);
				connectedBody.linearVelocity = velocity;
			}
		}

		public void Fix()
		{
			Fix(m_joint, m_Rigidbody, configuracion.xMotion, configuracion.yMotion, configuracion.zMotion);
		}

		private static void CorrectVel(ConfigurableJointMotion motion, ref float corrected)
		{
			if (motion == ConfigurableJointMotion.Locked)
			{
				corrected = 0f;
			}
		}

		private static void Correct(ConfigurableJointMotion motion, float current, ref float corrected)
		{
			if (motion != ConfigurableJointMotion.Locked)
			{
				corrected = current;
			}
		}
	}
}
