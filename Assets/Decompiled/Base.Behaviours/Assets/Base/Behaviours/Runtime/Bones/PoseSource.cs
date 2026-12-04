using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Bones
{
	public class PoseSource : CustomMonobehaviour, IPoseSource
	{
		[SerializeField]
		private Transform m_root;

		[SerializeField]
		private Transform m_hips;

		[SerializeField]
		[Range(0f, 0.03f)]
		private float m_feetOffset;

		private Dictionary<string, Quaternion> m_bonesRotations = new Dictionary<string, Quaternion>();

		private static List<Transform> children = new List<Transform>();

		public Vector3 rootPosition => m_root.position;

		public Quaternion rootRotation => m_root.rotation;

		public Vector3 hipsLocalPosition => m_hips.localPosition;

		public float feetLocalOffset => m_feetOffset;

		public IReadOnlyDictionary<string, Quaternion> bonesRotations => m_bonesRotations;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_root == null)
			{
				throw new ArgumentNullException("m_root", "m_root null reference.");
			}
			if (m_hips == null)
			{
				throw new ArgumentNullException("m_hips", "m_hips null reference.");
			}
		}

		public void GenerateBlending()
		{
			try
			{
				m_root.GetComponentsInChildren(children);
				m_bonesRotations.Clear();
				for (int i = 0; i < children.Count; i++)
				{
					Transform transform = children[i];
					if (!(transform == m_root))
					{
						m_bonesRotations.Add(transform.name, transform.localRotation);
					}
				}
			}
			finally
			{
				children.Clear();
			}
		}

		private void OnDrawGizmosSelected()
		{
			DebugExtension.DrawCircle(m_root.position, Vector3.up, Color.white, 0.3f);
			DebugExtension.DrawCircle(m_root.TransformPoint(new Vector3(0f, 0f, m_feetOffset)), Vector3.up, Color.cyan, 0.3f);
		}
	}
}
