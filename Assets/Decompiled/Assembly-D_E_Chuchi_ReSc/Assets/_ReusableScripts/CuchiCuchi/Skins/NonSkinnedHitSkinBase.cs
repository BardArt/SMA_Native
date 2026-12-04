using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class NonSkinnedHitSkinBase : HitSkin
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

		public abstract BodyPartEnum parte { get; }

		public sealed override BodyPartEnum? requiereBodyPartEnumCalculo => parte;

		public override bool PointIsInside(Vector3 worldPoint)
		{
			return false;
		}

		protected override bool CalcularPartesImpactadas(RaycastHit hit, IList<BodyPartEnum> result)
		{
			result.Add(parte);
			return true;
		}
	}
}
