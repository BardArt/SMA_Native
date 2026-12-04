using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Colliders.Testing
{
	[RequireComponent(typeof(MeshCollider))]
	public class MeshColliderBakerNoSkined : MonoBehaviour
	{
		public Mesh mesh;

		private MeshCollider meshCollider;

		private Mesh meshCalc;

		private List<Vector3> vertices;

		private void Awake()
		{
			meshCollider = GetComponent<MeshCollider>();
			meshCalc = Object.Instantiate(mesh);
			meshCalc.name = mesh.name + "_calc";
			meshCalc.MarkDynamic();
			meshCollider.sharedMesh = meshCalc;
			vertices = new List<Vector3>(meshCalc.vertices);
			UpdateCollider();
		}

		private void LateUpdate()
		{
			UpdateCollider();
		}

		public void UpdateCollider()
		{
			if (!(mesh == null))
			{
				meshCalc.SetVertices(vertices);
				meshCalc.RecalculateNormals();
				meshCollider.enabled = false;
				meshCollider.enabled = true;
			}
		}
	}
}
