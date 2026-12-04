using System;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.V2
{
	public class GenericMeshGetter : MonoBehaviour, IMeshGetter, IMeshComponentInitializable
	{
		private bool m_isInitiated;

		private Mesh m_originalMesh;

		public Mesh originalMesh => m_originalMesh;

		public Transform meshTransform => base.transform;

		public bool isInitiated => m_isInitiated;

		private void Awake()
		{
			Initiate();
		}

		public void Initiate()
		{
			if (m_isInitiated)
			{
				return;
			}
			if (TryGetComponent<MeshFilter>(out var component))
			{
				m_originalMesh = component.sharedMesh;
			}
			else
			{
				if (!TryGetComponent<SkinnedMeshRenderer>(out var component2))
				{
					throw new ArgumentOutOfRangeException();
				}
				m_originalMesh = component2.sharedMesh;
			}
			m_isInitiated = true;
		}
	}
}
