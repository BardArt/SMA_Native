using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public class ShapeKeyPolarizada : IShapeKey
	{
		private string m_positiveNombre;

		private string m_negativeNombre;

		private string m_nombre;

		private Dictionary<SkinnedMeshRenderer, int> m_positiveIndexEnRenderer = new Dictionary<SkinnedMeshRenderer, int>();

		private Dictionary<SkinnedMeshRenderer, int> m_negativeIndexEnRenderer = new Dictionary<SkinnedMeshRenderer, int>();

		public bool polar => true;

		public string positiveNombre => m_positiveNombre;

		public string negativeNombre => m_negativeNombre;

		public string nombre => m_nombre;

		public ShapeKeyPolarizada(string positiveName, string negativeName)
		{
			if (string.IsNullOrEmpty(positiveName))
			{
				throw new InvalidOperationException();
			}
			m_positiveNombre = positiveName;
			if (string.IsNullOrEmpty(negativeName))
			{
				throw new InvalidOperationException();
			}
			m_negativeNombre = negativeName;
			m_nombre = negativeName + "/" + positiveName;
		}

		private void GetIndex(SkinnedMeshRenderer renderer, out int positiveIndex, out int negativeIndex)
		{
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer", "renderer null reference.");
			}
			positiveIndex = GetIndex(renderer, m_positiveNombre, m_positiveIndexEnRenderer);
			negativeIndex = GetIndex(renderer, m_negativeNombre, m_negativeIndexEnRenderer);
		}

		private static int GetIndex(SkinnedMeshRenderer renderer, string name, Dictionary<SkinnedMeshRenderer, int> indexEnRenderer)
		{
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer", "renderer null reference.");
			}
			if (!indexEnRenderer.TryGetValue(renderer, out var value))
			{
				value = renderer.sharedMesh.GetBlendShapeIndex(name);
				if (value < 0)
				{
					return -1;
				}
				indexEnRenderer.Add(renderer, value);
			}
			return value;
		}

		public float GetValor(SkinnedMeshRenderer renderer)
		{
			if (!TryGetValor(renderer, out var polarPercentage))
			{
				throw new InvalidOperationException("Shape key Error");
			}
			return polarPercentage;
		}

		public void SetValor(SkinnedMeshRenderer renderer, float valor)
		{
			if (!TrySetValor(renderer, valor))
			{
				throw new InvalidOperationException("Shape key Error");
			}
		}

		public bool TryGetValor(SkinnedMeshRenderer renderer, out float polarPercentage)
		{
			polarPercentage = 0f;
			if (!TryGetValor(renderer, out var positiveValor, out var negativeValor))
			{
				return false;
			}
			polarPercentage = positiveValor - negativeValor;
			return true;
		}

		public bool TrySetValor(SkinnedMeshRenderer renderer, float polarPercentage)
		{
			if (renderer == null)
			{
				return false;
			}
			GetIndex(renderer, out var positiveIndex, out var negativeIndex);
			if (positiveIndex < 0 || negativeIndex < 0)
			{
				return false;
			}
			float value = Mathf.Clamp(polarPercentage, 0f, 100f);
			float value2 = Mathf.Clamp(polarPercentage, -100f, 0f) * -1f;
			renderer.SetBlendShapeWeight(positiveIndex, value);
			renderer.SetBlendShapeWeight(negativeIndex, value2);
			return true;
		}

		public bool TryGetValor(SkinnedMeshRenderer renderer, out float positiveValor, out float negativeValor)
		{
			positiveValor = 0f;
			negativeValor = 0f;
			if (renderer == null)
			{
				return false;
			}
			GetIndex(renderer, out var positiveIndex, out var negativeIndex);
			if (positiveIndex < 0 || negativeIndex < 0)
			{
				return false;
			}
			positiveValor = renderer.GetBlendShapeWeight(positiveIndex);
			negativeValor = renderer.GetBlendShapeWeight(negativeIndex);
			return true;
		}

		public bool TrySetValor(SkinnedMeshRenderer renderer, float positiveValor, float negativeValor)
		{
			if (renderer == null)
			{
				return false;
			}
			GetIndex(renderer, out var positiveIndex, out var negativeIndex);
			if (positiveIndex < 0 || negativeIndex < 0)
			{
				return false;
			}
			renderer.SetBlendShapeWeight(positiveIndex, positiveValor);
			renderer.SetBlendShapeWeight(negativeIndex, negativeValor);
			return true;
		}
	}
}
