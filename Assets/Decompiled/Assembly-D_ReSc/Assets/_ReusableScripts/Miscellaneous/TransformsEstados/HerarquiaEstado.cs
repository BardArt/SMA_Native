using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.TransformsEstados
{
	[Serializable]
	public class HerarquiaEstado
	{
		[SerializeField]
		[ReadOnlyUI]
		private List<Transform> m_transforms = new List<Transform>();

		[SerializeField]
		[ReadOnlyUI]
		private List<TransformEstado> m_estados = new List<TransformEstado>();

		private Dictionary<Transform, TransformEstado> m_estadoDeTransform;

		private Dictionary<string, Transform> m_transformDeNombre;

		public bool guardado => m_transforms.Count > 0;

		public void Load()
		{
			if (m_estadoDeTransform == null)
			{
				Deserialize();
			}
			foreach (KeyValuePair<Transform, TransformEstado> item in m_estadoDeTransform)
			{
				item.Value.Load(item.Key);
			}
		}

		public void CrearDe(Transform rootSurce, Transform rootTarget)
		{
			CrearDe(rootTarget);
			Transform[] componentsInChildren = rootSurce.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (m_transformDeNombre.TryGetValue(transform.name, out var value) && m_estadoDeTransform.TryGetValue(value, out var value2))
				{
					value2.Save(transform);
					m_estadoDeTransform[value] = value2;
				}
			}
			Serialize();
		}

		public void CrearDe(Transform root)
		{
			m_transforms.Clear();
			root.GetComponentsInChildren(includeInactive: true, m_transforms);
			m_estados.Clear();
			m_transforms.Remove(root);
			TransformEstado item = default(TransformEstado);
			item.Save(root);
			m_transforms.Insert(0, root);
			m_estados.Add(item);
			for (int i = 1; i < m_transforms.Count; i++)
			{
				TransformEstado item2 = default(TransformEstado);
				item2.Save(m_transforms[i]);
				m_estados.Add(item2);
			}
			Deserialize();
		}

		private void Serialize()
		{
			m_transforms.Clear();
			m_estados.Clear();
			if (m_estadoDeTransform == null)
			{
				return;
			}
			foreach (KeyValuePair<Transform, TransformEstado> item in m_estadoDeTransform)
			{
				m_transforms.Add(item.Key);
				m_estados.Add(item.Value);
			}
		}

		private void Deserialize()
		{
			m_estadoDeTransform = new Dictionary<Transform, TransformEstado>();
			m_transformDeNombre = new Dictionary<string, Transform>();
			for (int i = 0; i < m_transforms.Count; i++)
			{
				m_estadoDeTransform.Add(m_transforms[i], m_estados[i]);
				m_transformDeNombre.Add(m_transforms[i].name, m_transforms[i]);
			}
		}
	}
}
