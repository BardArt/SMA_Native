using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Bones
{
	public class PoseTarget : CustomMonobehaviour, IPoseTarget
	{
		[SerializeField]
		private Transform m_root;

		[SerializeField]
		private Transform m_hips;

		[SerializeField]
		private Transform m_ToeL;

		[SerializeField]
		private Transform m_ToeR;

		private Dictionary<string, Transform> m_bones = new Dictionary<string, Transform>();

		private static List<Transform> children = new List<Transform>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_root == null)
			{
				throw new ArgumentNullException("m_root", "m_root null reference.");
			}
			if (m_hips == null)
			{
				throw new ArgumentNullException("m_hips", "m_hips null reference.");
			}
			if (m_ToeR == null)
			{
				throw new ArgumentNullException("m_ToeR", "m_ToeR null reference.");
			}
			if (m_ToeL == null)
			{
				throw new ArgumentNullException("m_ToeL", "m_ToeL null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			try
			{
				m_root.GetComponentsInChildren(children);
				m_bones.Clear();
				for (int i = 0; i < children.Count; i++)
				{
					Transform transform = children[i];
					if (!(transform == m_root))
					{
						try
						{
							m_bones.Add(transform.name, transform);
						}
						catch (ArgumentException ex)
						{
							Debug.LogError("bone con nombre repetido: " + transform.name);
							throw ex;
						}
						catch (Exception ex2)
						{
							throw ex2;
						}
					}
				}
			}
			finally
			{
				children.Clear();
			}
		}

		public void LoadPose(Vector3 rootPosition, Quaternion rootRotation, Vector3 hipsLocalPosition, float feetLocalOffset, IReadOnlyDictionary<string, Quaternion> bonesRotations)
		{
			m_root.SetPositionAndRotation(rootPosition, rootRotation);
			m_hips.localPosition = hipsLocalPosition;
			foreach (KeyValuePair<string, Quaternion> bonesRotation in bonesRotations)
			{
				m_bones[bonesRotation.Key].localRotation = bonesRotation.Value;
			}
			Vector3 vector = m_root.InverseTransformPoint(m_ToeL.position);
			Vector3 vector2 = m_root.InverseTransformPoint(m_ToeR.position);
			float z = vector.z;
			float z2 = vector2.z;
			float num = (z + z2) / 2f;
			float z3 = feetLocalOffset - num;
			m_hips.localPosition += new Vector3(0f, 0f, z3);
		}
	}
}
