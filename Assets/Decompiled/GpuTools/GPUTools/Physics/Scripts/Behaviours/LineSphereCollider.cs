using System;
using UnityEngine;

namespace GPUTools.Physics.Scripts.Behaviours
{
	public class LineSphereCollider : MonoBehaviour
	{
		[SerializeField]
		public Vector3 A = Vector3.zero;

		[SerializeField]
		public Vector3 B = new Vector3(0f, -0.2f, 0f);

		[SerializeField]
		public float RadiusA = 0.1f;

		[SerializeField]
		public float RadiusB = 0.1f;

		public Vector3 WorldA
		{
			get
			{
				return base.transform.TransformPoint(A);
			}
			set
			{
				A = base.transform.InverseTransformPoint(value);
			}
		}

		public Vector3 WorldB
		{
			get
			{
				return base.transform.TransformPoint(B);
			}
			set
			{
				B = base.transform.InverseTransformPoint(value);
			}
		}

		public float WorldRadiusA
		{
			get
			{
				return RadiusA * Scale;
			}
			set
			{
				RadiusA = value / Scale;
			}
		}

		public float WorldRadiusB
		{
			get
			{
				return RadiusB * Scale;
			}
			set
			{
				RadiusB = value / Scale;
			}
		}

		private float Scale
		{
			get
			{
				Vector3 lossyScale = base.transform.lossyScale;
				return Mathf.Max(Mathf.Max(lossyScale.x, lossyScale.y), lossyScale.z);
			}
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(WorldA, WorldRadiusA);
			Gizmos.DrawSphere(WorldB, WorldRadiusB);
			Vector3 lhs = Vector3.Normalize(WorldA - WorldB);
			Vector3 normalized = Vector3.Cross(lhs, new Vector3(lhs.z, lhs.y, 0f - lhs.x)).normalized;
			float num = Mathf.Cos(MathF.PI / 10f);
			float w = Mathf.Sin(MathF.PI / 10f);
			Quaternion quaternion = new Quaternion(num * lhs.x, num * lhs.y, num * lhs.z, w);
			if (!(quaternion == Quaternion.identity))
			{
				Quaternion identity = Quaternion.identity;
				for (int i = 0; i < 5; i++)
				{
					identity *= quaternion;
					Matrix4x4 matrix4x = Matrix4x4.TRS(WorldA, identity, Vector3.one * WorldRadiusA);
					Matrix4x4 matrix4x2 = Matrix4x4.TRS(WorldB, identity, Vector3.one * WorldRadiusB);
					Vector3 vector = matrix4x.MultiplyPoint3x4(normalized);
					Vector3 to = matrix4x2.MultiplyPoint3x4(normalized);
					Gizmos.DrawLine(vector, to);
				}
			}
		}
	}
}
