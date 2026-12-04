using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[Serializable]
	public abstract class GrupoDeBonesBase
	{
		private Dictionary<int, BoneNameIndexPar> m_pool = new Dictionary<int, BoneNameIndexPar>();

		protected abstract string Name { get; }

		public BoneNameIndexPar this[int index]
		{
			get
			{
				BoneNameIndexPar boneNameIndexPar = null;
				if (!m_pool.ContainsKey(index))
				{
					m_pool.Add(index, boneNameIndexPar = new BoneNameIndexPar(index, Name));
				}
				else
				{
					boneNameIndexPar = m_pool[index];
				}
				return boneNameIndexPar;
			}
		}
	}
}
