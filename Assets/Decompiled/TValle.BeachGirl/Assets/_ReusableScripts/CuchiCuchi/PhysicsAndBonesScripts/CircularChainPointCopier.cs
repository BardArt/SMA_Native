using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class CircularChainPointCopier : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			public bool limitarZ = true;

			public float zMaxDistance = 0.0185f;

			public bool noPermitirJustoDetras;

			public float porDetrasSensivilidad = 0.999f;

			public Vector3 correcionDeJustoDetrasPreferida = -Vector3.up;
		}

		private Matrix4x4 m_matrix;

		private Matrix4x4 m_invertedMatrix;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 targetDefPosition;

		private Vector3 targetDefPositionNormalized;

		[ReadOnlyUI]
		[SerializeField]
		private CircularChainPointStretcherJoint m_joint;

		public Configuracion configuracion = new Configuracion();

		public override int updateEvent1Index => 8;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(CircularChainPointStretcherJoint joint)
		{
			if (joint == null)
			{
				throw new ArgumentNullException("joint", "joint null reference.");
			}
			m_joint = joint;
			Initialize();
		}

		public void Init(CircularChainPointStretcherJoint joint, Configuracion configuracion)
		{
			if (configuracion == null)
			{
				throw new ArgumentNullException("configuracion", "configuracion null reference.");
			}
			this.configuracion = configuracion;
			Init(joint);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Quaternion localRotation = Quaternion.LookRotation(m_joint.jointAxisAdmin.jointForward, m_joint.jointAxisAdmin.jointUp);
			Quaternion localRotation2 = m_joint.transform.localRotation;
			m_joint.transform.localRotation = localRotation;
			m_matrix = m_joint.transform.worldToLocalMatrix * m_joint.transform.parent.localToWorldMatrix;
			targetDefPosition = m_matrix.MultiplyPoint3x4(m_joint.otherBody.transform.localPosition);
			targetDefPositionNormalized = targetDefPosition.normalized;
			m_joint.transform.localRotation = localRotation2;
			m_invertedMatrix = m_matrix.inverse;
		}

		public override void OnUpdateEvent1()
		{
			Vector3 localFromMatrix = m_matrix.MultiplyPoint3x4(m_joint.otherBody.transform.localPosition);
			ApplyZLimit(ref localFromMatrix);
			if (configuracion.noPermitirJustoDetras)
			{
				Vector3 vector = targetDefPositionNormalized;
				Vector3 vector2 = localFromMatrix - targetDefPosition;
				Vector3 normalized = vector2.normalized;
				if (Vector3.Dot(normalized, vector) < 0f - configuracion.porDetrasSensivilidad && vector2.sqrMagnitude > 1E-06f)
				{
					Vector3 normalized2 = configuracion.correcionDeJustoDetrasPreferida.normalized;
					Vector3 vector3 = normalized2 - vector * Vector3.Dot(normalized2, vector);
					if (vector3.sqrMagnitude < 1E-06f)
					{
						vector3 = Vector3.Cross(vector, Vector3.up);
						if (vector3.sqrMagnitude < 1E-06f)
						{
							vector3 = Vector3.Cross(vector, Vector3.right);
						}
					}
					vector3.Normalize();
					normalized = (-vector + vector3 * 0.001f).normalized;
					localFromMatrix = targetDefPosition + normalized * vector2.magnitude;
				}
			}
			Vector3 localPosition = m_invertedMatrix.MultiplyPoint3x4(localFromMatrix);
			base.transform.localPosition = localPosition;
		}

		private void ApplyZLimit(ref Vector3 localFromMatrix)
		{
			if (configuracion.limitarZ && Mathf.Abs(localFromMatrix.z - targetDefPosition.z) > configuracion.zMaxDistance)
			{
				int num = ((localFromMatrix.z >= targetDefPosition.z) ? 1 : (-1));
				localFromMatrix.z = targetDefPosition.z + configuracion.zMaxDistance * (float)num;
			}
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
