using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public class ShapeKey : IShapeKey
	{
		private string m_nombre;

		private bool m_overrideMinMax;

		private float m_minOver;

		private float m_maxOver;

		private Dictionary<SkinnedMeshRenderer, int> m_indexEnRenderer = new Dictionary<SkinnedMeshRenderer, int>();

		public string nombre => m_nombre;

		public bool polar => false;

		public ShapeKey(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new InvalidOperationException();
			}
			m_nombre = name;
		}

		public ShapeKey(string name, float min, float max)
			: this(name)
		{
			m_overrideMinMax = true;
			m_minOver = min;
			m_maxOver = max;
		}

		public float GetValor(SkinnedMeshRenderer renderer)
		{
			if (!TryGetValor(renderer, out var valor))
			{
				throw new InvalidOperationException("Shape key Error");
			}
			return valor;
		}

		public void SetValor(SkinnedMeshRenderer renderer, float valor)
		{
			if (!TrySetValor(renderer, valor))
			{
				throw new InvalidOperationException("Shape key Error");
			}
		}

		public bool TryGetValor(SkinnedMeshRenderer renderer, out float valor)
		{
			valor = 0f;
			if (renderer == null)
			{
				return false;
			}
			int index = GetIndex(renderer);
			if (index < 0)
			{
				return false;
			}
			valor = renderer.GetBlendShapeWeight(index);
			return true;
		}

		public bool TrySetValor(SkinnedMeshRenderer renderer, float valor)
		{
			if (renderer == null)
			{
				return false;
			}
			int index = GetIndex(renderer);
			if (index < 0)
			{
				return false;
			}
			if (m_overrideMinMax)
			{
				valor = Mathf.Clamp(valor, m_minOver, m_maxOver);
			}
			renderer.SetBlendShapeWeight(index, valor);
			return true;
		}

		private int GetIndex(SkinnedMeshRenderer renderer)
		{
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer", "renderer null reference.");
			}
			if (!m_indexEnRenderer.TryGetValue(renderer, out var value))
			{
				value = renderer.sharedMesh.GetBlendShapeIndex(nombre);
				if (value < 0)
				{
					return -1;
				}
				m_indexEnRenderer.Add(renderer, value);
			}
			return value;
		}
	}
}
