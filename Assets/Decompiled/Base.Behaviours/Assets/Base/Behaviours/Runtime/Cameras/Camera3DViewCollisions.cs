using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Cameras
{
	[DefaultExecutionOrder(100)]
	[RequireComponent(typeof(Camera))]
	public sealed class Camera3DViewCollisions : MonoBehaviour
	{
		[SerializeField]
		private LayerMask m_LayerMask;

		[SerializeField]
		private List<int> m_ExtraGameObjectsLayers = new List<int>();

		private Camera m_Camera;

		private SphereCollider m_camCollider;

		private static Collider[] m_OverlapResult = new Collider[100];

		[SerializeField]
		private Vector3 m_lastOffset;

		private void Awake()
		{
			m_Camera = GetComponent<Camera>();
			Rigidbody componentInChildren = m_Camera.GetComponentInChildren<Rigidbody>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("rigidbody", "rigidbody null reference.");
			}
			m_camCollider = componentInChildren.GetComponentInChildren<SphereCollider>();
			if (m_camCollider == null)
			{
				throw new ArgumentNullException("m_camCollider", "m_camCollider null reference.");
			}
			AddExtraLayers(m_camCollider.gameObject.layer);
		}

		public void AddExtraLayers(int GameObjectLayer)
		{
			if (!m_ExtraGameObjectsLayers.Contains(GameObjectLayer))
			{
				m_ExtraGameObjectsLayers.Add(GameObjectLayer);
			}
			m_LayerMask = ExtendedMonoBehaviour.GetLayerMaskFromLayer(m_ExtraGameObjectsLayers);
		}

		private void LateUpdate()
		{
			Transform transform = m_camCollider.transform;
			Vector3 position = transform.TransformPoint(m_camCollider.center);
			float radius = transform.lossyScale.Escala() * m_camCollider.radius;
			Vector3 position2 = transform.position;
			Quaternion rotation = transform.rotation;
			int num = 0;
			do
			{
				int num2 = 0;
				try
				{
					num2 = Physics.OverlapSphereNonAlloc(position, radius, m_OverlapResult, m_LayerMask, QueryTriggerInteraction.Ignore);
					if (num2 <= 0)
					{
						break;
					}
					Vector3 zero = Vector3.zero;
					float num3 = 0f;
					for (int i = 0; i < num2; i++)
					{
						Collider collider = m_OverlapResult[i];
						Transform transform2 = collider.transform;
						if (Physics.ComputePenetration(m_camCollider, position2, rotation, collider, transform2.position, transform2.rotation, out var direction, out var distance))
						{
							zero += direction.normalized;
							num3 = distance;
						}
					}
					position2 += zero.normalized * num3;
					continue;
				}
				finally
				{
					Array.Clear(m_OverlapResult, 0, num2);
					num++;
				}
			}
			while (num < 4);
			Vector3 vector = position2 - transform.position;
			base.transform.position = base.transform.position + vector;
		}
	}
}
