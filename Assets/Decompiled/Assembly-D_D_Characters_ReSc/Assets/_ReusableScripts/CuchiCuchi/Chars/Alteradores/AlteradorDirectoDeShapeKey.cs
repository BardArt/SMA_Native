using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDirectoDeShapeKey : AlteradorPorcentajeDirectoSingle
	{
		private class Info
		{
			public SkinnedMeshRenderer skin;

			public int index;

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
					index = blendShapeIndex
				};
			}

			public bool IsValid()
			{
				if (skin != null)
				{
					return index >= 0;
				}
				return false;
			}

			public void ApplyDefault()
			{
				skin.SetBlendShapeWeight(index, 0f);
			}

			public void Apply(float mod, float maxValue = 100f)
			{
				skin.SetBlendShapeWeight(index, mod * maxValue);
			}
		}

		public float maxValue = 100f;

		private List<Info> m_targets;

		private SkinnedMeshRenderer[] m_skins;

		private string m_shapeKeyName;

		public AlteradorDirectoDeShapeKey(string name, HolderDeAlteradores holder, string shapeKeyName, float MaxValue, params SkinnedMeshRenderer[] skins)
			: base(name, holder)
		{
			if (string.IsNullOrEmpty(shapeKeyName))
			{
				throw new ArgumentNullException("shapeKeyName", "shapeKeyName null reference.");
			}
			maxValue = MaxValue;
			m_shapeKeyName = shapeKeyName;
			m_skins = skins;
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
			for (int i = 0; i < array.Length; i++)
			{
				Info info = Info.TryInit(array[i], m_shapeKeyName);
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

		protected sealed override void Apply(float mod)
		{
			for (int i = 0; i < m_targets.Count; i++)
			{
				m_targets[i].Apply(mod, maxValue);
			}
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
