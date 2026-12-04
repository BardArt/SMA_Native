using System;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	[DisallowMultipleComponent]
	[SelectionBase]
	public class GizmoBoneV2 : CustomUpdatedMonobehaviourBase
	{
		private static Material m_Material;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_added;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isLeaf;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isFirstBone;

		[SerializeField]
		private float m_localDistanceLeaf;

		[SerializeField]
		private float m_angle;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_boneForward;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_rootBone;

		private const string meshSelectableName = "SelectableOnDrawGizmos";

		private static Material material
		{
			get
			{
				if (m_Material == null)
				{
					Shader shader = Shader.Find("Particles/Standard Unlit");
					if (shader == null)
					{
						throw new ArgumentNullException("shader", "shader null reference.");
					}
					m_Material = new Material(shader);
				}
				return m_Material;
			}
		}

		public bool added => m_added;

		public void Add(Transform rootBone, float angle, bool addToParent)
		{
		}

		public void SetAsLeaf(float distance, Vector3 boneForwad)
		{
			m_isLeaf = true;
			m_localDistanceLeaf = distance;
			m_boneForward = boneForwad;
		}

		public void Remove(bool removeToParent)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
