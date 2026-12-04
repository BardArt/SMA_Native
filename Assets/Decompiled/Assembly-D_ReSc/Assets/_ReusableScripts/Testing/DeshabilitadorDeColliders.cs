using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class DeshabilitadorDeColliders : MonoBehaviour
	{
		public bool habilitados = true;

		private List<Collider> m_colliders = new List<Collider>();

		private void OnValidate()
		{
			if (Application.isPlaying)
			{
				OnUpdate();
			}
		}

		private void OnUpdate()
		{
			GetComponentsInChildren(m_colliders);
			m_colliders.ForEach(delegate(Collider c)
			{
				c.enabled = habilitados;
			});
			m_colliders.Clear();
		}

		private void Start()
		{
			OnUpdate();
		}
	}
}
