using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Testing.PhyscisAnus
{
	[ExecuteInEditMode]
	public class MeshBone : MonoBehaviour
	{
		private static GameObject m_prefab;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_trans;

		private static GameObject prefab
		{
			get
			{
				if (m_prefab != null)
				{
					return m_prefab;
				}
				m_prefab = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				m_prefab.name = "IGNORE_ME";
				m_prefab.SetActive(value: false);
				Collider component = m_prefab.GetComponent<Collider>();
				if (component != null)
				{
					Object.DestroyImmediate(component);
				}
				return m_prefab;
			}
		}

		private void Awake()
		{
			if (!Application.isPlaying && !(m_trans != null))
			{
				m_trans = Object.Instantiate(prefab).transform;
				m_trans.parent = base.transform;
				m_trans.localRotation = Quaternion.identity;
				m_trans.localPosition = Vector3.zero;
				m_trans.localScale = Vector3.one * 0.0004f;
				m_trans.gameObject.SetActive(value: true);
			}
		}

		private void OnDestroy()
		{
			if (!Application.isPlaying)
			{
				Object.DestroyImmediate(m_trans.gameObject);
			}
		}
	}
}
