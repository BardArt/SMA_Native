using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeShapeKey : AlteradorPorcentajeSingle
	{
		private class Info
		{
			public SkinnedMeshRenderer skin;

			public int indexNegative;

			public int indexPositive;

			public static Info TryInit(SkinnedMeshRenderer skin, string shapeKeyName)
			{
				if (skin == null)
				{
					throw new ArgumentNullException("skin", "skin null reference.");
				}
				int blendShapeIndex = skin.sharedMesh.GetBlendShapeIndex(shapeKeyName);
				if (blendShapeIndex < 0)
				{
					return null;
				}
				return new Info
				{
					skin = skin,
					indexNegative = blendShapeIndex,
					indexPositive = blendShapeIndex
				};
			}

			public static Info TryInit(SkinnedMeshRenderer skin, string shapeKeyNameNegative, string shapeKeyNamePositive)
			{
				if (skin == null)
				{
					throw new ArgumentNullException("skin", "skin null reference.");
				}
				Mesh sharedMesh = skin.sharedMesh;
				int blendShapeIndex = sharedMesh.GetBlendShapeIndex(shapeKeyNameNegative);
				int blendShapeIndex2 = sharedMesh.GetBlendShapeIndex(shapeKeyNamePositive);
				if (blendShapeIndex < 0)
				{
					return null;
				}
				if (blendShapeIndex2 < 0)
				{
					return null;
				}
				return new Info
				{
					skin = skin,
					indexNegative = blendShapeIndex,
					indexPositive = blendShapeIndex2
				};
			}

			public bool IsValid()
			{
				if (skin != null && indexNegative >= 0)
				{
					return indexPositive >= 0;
				}
				return false;
			}

			public void ApplyDefault()
			{
				skin.SetBlendShapeWeight(indexPositive, 0f);
				if (indexPositive != indexNegative)
				{
					skin.SetBlendShapeWeight(indexNegative, 0f);
				}
			}

			public void ApplyHaciaAbajo(float mod, float maxValue = 100f)
			{
				skin.SetBlendShapeWeight(indexNegative, mod * maxValue);
				if (indexPositive != indexNegative)
				{
					skin.SetBlendShapeWeight(indexPositive, 0f);
				}
			}

			public void ApplyHaciaArriba(float mod, float maxValue = 100f)
			{
				skin.SetBlendShapeWeight(indexPositive, mod * maxValue);
				if (indexPositive != indexNegative)
				{
					skin.SetBlendShapeWeight(indexNegative, 0f);
				}
			}
		}

		public float maxPositiveValue = 100f;

		public float maxNegativeValue = 100f;

		private List<Info> m_targets;

		private SkinnedMeshRenderer[] m_skins;

		private string m_shapeKeyNameNegative;

		private string m_shapeKeyNamePositive;

		public AlteradorDeShapeKey(string name, HolderDeAlteradores holder, string shapeKeyNameNegative, string shapeKeyNamePositive, float MaxPositiveValue, float MaxNegativeValue, params SkinnedMeshRenderer[] skins)
			: base(name, holder)
		{
			if (string.IsNullOrEmpty(shapeKeyNameNegative))
			{
				throw new ArgumentNullException("shapeKeyNameNegative", "shapeKeyNameNegative null reference.");
			}
			if (string.IsNullOrEmpty(shapeKeyNamePositive))
			{
				throw new ArgumentNullException("shapeKeyNamePositive", "shapeKeyNamePositive null reference.");
			}
			maxPositiveValue = MaxPositiveValue;
			maxNegativeValue = MaxNegativeValue;
			m_skins = skins;
			m_shapeKeyNameNegative = shapeKeyNameNegative;
			m_shapeKeyNamePositive = shapeKeyNamePositive;
		}

		public AlteradorDeShapeKey(string name, HolderDeAlteradores holder, string shapeKeyName, float MaxPositiveValue, params SkinnedMeshRenderer[] skins)
			: base(name, holder)
		{
			if (string.IsNullOrEmpty(shapeKeyName))
			{
				throw new ArgumentNullException("shapeKeyName", "shapeKeyName null reference.");
			}
			maxPositiveValue = MaxPositiveValue;
			maxNegativeValue = MaxPositiveValue;
			m_skins = skins;
			m_shapeKeyNamePositive = shapeKeyName;
		}

		protected sealed override void ResetToStart()
		{
			ResetValores();
		}

		protected sealed override void OnStart()
		{
			SkinnedMeshRenderer[] obj = m_skins ?? throw new ArgumentNullException("skin", "skin null reference.");
			if (obj.Length == 0)
			{
				throw new InvalidOperationException("skins.Count = 0");
			}
			m_targets = new List<Info>();
			SkinnedMeshRenderer[] array = obj;
			foreach (SkinnedMeshRenderer skin in array)
			{
				Info info = ((m_shapeKeyNameNegative == null) ? Info.TryInit(skin, m_shapeKeyNamePositive) : Info.TryInit(skin, m_shapeKeyNameNegative, m_shapeKeyNamePositive));
				if (info != null)
				{
					m_targets.Add(info);
				}
			}
			if (m_targets.Count == 0)
			{
				throw new InvalidOperationException();
			}
		}

		protected sealed override bool Updating()
		{
			for (int i = 0; i < m_targets.Count; i++)
			{
				if (m_targets[i].IsValid())
				{
					return true;
				}
			}
			return false;
		}

		protected sealed override void ApplyDefault()
		{
			for (int i = 0; i < m_targets.Count; i++)
			{
				m_targets[i].ApplyDefault();
			}
		}

		protected sealed override void ApplyHaciaAbajo(float mod)
		{
			if (m_shapeKeyNameNegative == null)
			{
				mod *= -1f;
			}
			for (int i = 0; i < m_targets.Count; i++)
			{
				m_targets[i].ApplyHaciaAbajo(mod, maxNegativeValue);
			}
		}

		protected sealed override void ApplyHaciaArriba(float mod)
		{
			for (int i = 0; i < m_targets.Count; i++)
			{
				m_targets[i].ApplyHaciaArriba(mod, maxPositiveValue);
			}
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}

		protected sealed override void Apply(float modPolarizado)
		{
		}
	}
}
