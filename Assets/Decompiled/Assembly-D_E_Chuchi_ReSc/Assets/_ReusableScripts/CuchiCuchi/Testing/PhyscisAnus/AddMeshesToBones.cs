using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Testing.PhyscisAnus
{
	[ExecuteInEditMode]
	public class AddMeshesToBones : MonoBehaviour
	{
		public Transform root;

		public bool m_AddDrawers;

		public bool m_RemoveDrawers;

		private void Update()
		{
			if (!Application.isPlaying)
			{
				if (m_AddDrawers)
				{
					m_AddDrawers = false;
					AddDrawers(ignoreSelf: true);
				}
				if (m_RemoveDrawers)
				{
					m_RemoveDrawers = false;
					RemoveDrawers();
				}
			}
		}

		public void RemoveDrawers()
		{
			if (!(root == null))
			{
				RemoveToChildren<MeshBone>(root);
			}
		}

		public void AddDrawers(bool ignoreSelf = false)
		{
			if (!(root == null))
			{
				AddToChildren<MeshBone>(root, ignoreSelf);
			}
		}

		private static void AddToChildren<T>(Transform trans, bool ignoreSelf = false) where T : Component
		{
			if (!ignoreSelf && (trans.name.Contains("DEF") || trans.name.Contains("Stretch")))
			{
				trans.GetComponentNotNull<T>();
			}
			foreach (Transform tran in trans)
			{
				AddToChildren<T>(tran);
			}
		}

		private static void RemoveToChildren<T>(Transform trans) where T : Component
		{
			T component = trans.GetComponent<T>();
			if (component != null)
			{
				Object.DestroyImmediate(component);
			}
			foreach (Transform tran in trans)
			{
				RemoveToChildren<T>(tran);
			}
		}
	}
}
