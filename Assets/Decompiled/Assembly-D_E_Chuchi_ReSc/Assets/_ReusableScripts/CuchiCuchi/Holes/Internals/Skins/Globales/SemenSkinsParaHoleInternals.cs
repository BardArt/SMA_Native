using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Skins.Globales
{
	public class SemenSkinsParaHoleInternals : Singleton<SemenSkinsParaHoleInternals>
	{
		[Serializable]
		public class HoleSemenSkins
		{
			[SerializeField]
			private SkinnedMeshRenderer[] m_prefabs;

			public IReadOnlyList<SkinnedMeshRenderer> prefabs => m_prefabs;

			public bool isValid => m_prefabs.Length != 0;
		}

		[SerializeField]
		private HoleSemenSkins m_vag = new HoleSemenSkins();

		[SerializeField]
		private HoleSemenSkins m_anus = new HoleSemenSkins();

		public HoleSemenSkins vag => m_vag;

		public HoleSemenSkins anus => m_anus;

		protected override void DoAwake()
		{
			base.DoAwake();
			if (!m_vag.isValid)
			{
				throw new InvalidOperationException();
			}
			if (!m_anus.isValid)
			{
				throw new InvalidOperationException();
			}
		}

		public SkinnedMeshRenderer GetPrefabForAnus(int index)
		{
			return m_anus.prefabs[index.GetWrappedIndex(m_anus.prefabs.Count)];
		}

		public SkinnedMeshRenderer GetPrefabForVag(int index)
		{
			return m_vag.prefabs[index.GetWrappedIndex(m_vag.prefabs.Count)];
		}
	}
}
