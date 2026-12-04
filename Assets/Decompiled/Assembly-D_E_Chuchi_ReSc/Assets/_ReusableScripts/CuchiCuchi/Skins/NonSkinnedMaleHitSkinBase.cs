using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class NonSkinnedMaleHitSkinBase : MaleHitSkin
	{
		[Serializable]
		public abstract class BaseColliders
		{
		}

		private List<Collider> m_collidersDeVirtalSkin;

		private HashSet<Collider> m_collidersDeVirtalSkinSet;

		public sealed override List<Collider> skinColliders
		{
			get
			{
				if (m_collidersDeVirtalSkin == null)
				{
					m_collidersDeVirtalSkin = new List<Collider>();
				}
				if (m_collidersDeVirtalSkin.Count == 0)
				{
					GetComponentsInChildren(includeInactive: true, m_collidersDeVirtalSkin);
				}
				return m_collidersDeVirtalSkin;
			}
		}

		public sealed override HashSet<Collider> skinCollidersSet
		{
			get
			{
				if (m_collidersDeVirtalSkinSet == null || m_collidersDeVirtalSkinSet.Count == 0)
				{
					m_collidersDeVirtalSkinSet = new HashSet<Collider>(skinColliders);
				}
				return m_collidersDeVirtalSkinSet;
			}
		}

		public abstract BaseColliders baseColliders { get; }

		public override bool PointIsInside(Vector3 worldPoint)
		{
			return false;
		}
	}
}
