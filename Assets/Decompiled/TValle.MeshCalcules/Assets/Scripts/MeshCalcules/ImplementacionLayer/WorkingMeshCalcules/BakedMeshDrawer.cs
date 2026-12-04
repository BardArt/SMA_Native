using System;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules
{
	[RequireComponent(typeof(IWorkingMeshMesh))]
	public class BakedMeshDrawer : MonoBehaviour
	{
		[Header("Opcional")]
		public Renderer materialsFrom;

		private MeshFilter m_filter;

		private MeshRenderer m_renderer;

		private IWorkingMeshMesh m_workingMesh;

		private void Start()
		{
			m_workingMesh = GetComponent<IWorkingMeshMesh>();
			if (!m_workingMesh.isInitiated)
			{
				m_workingMesh.Initiate();
			}
			if (!m_workingMesh.isInitiated)
			{
				throw new InvalidOperationException();
			}
			CreateMeshRenderer();
		}

		private void Update()
		{
			if (m_renderer == null)
			{
				CreateMeshRenderer();
			}
		}

		private void CreateMeshRenderer()
		{
			m_filter = GetComponent<MeshFilter>();
			m_renderer = GetComponent<MeshRenderer>();
			if (m_filter == null)
			{
				m_filter = base.gameObject.AddComponent<MeshFilter>();
			}
			if (m_renderer == null)
			{
				m_renderer = base.gameObject.AddComponent<MeshRenderer>();
			}
			m_filter.sharedMesh = m_workingMesh.workingMesh;
			Material[] array = new Material[m_workingMesh.workingMesh.subMeshCount];
			if (materialsFrom == null)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
				gameObject.SetActive(value: false);
				Material sharedMaterial = gameObject.GetComponent<MeshRenderer>().sharedMaterial;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = sharedMaterial;
				}
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
			else
			{
				Material[] sharedMaterials = materialsFrom.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					array[j] = sharedMaterials[j];
				}
			}
			m_renderer.sharedMaterials = array;
		}
	}
}
