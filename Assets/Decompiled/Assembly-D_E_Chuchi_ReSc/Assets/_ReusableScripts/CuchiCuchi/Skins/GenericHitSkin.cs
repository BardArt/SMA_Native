using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class GenericHitSkin : HitSkin
	{
		public BodyPartEnum bodyPartEnum;

		private List<Collider> m_colliders = new List<Collider>();

		private HashSet<Collider> m_collidersSet = new HashSet<Collider>();

		protected override bool? isKinematic => null;

		public override BodyPartEnum? requiereBodyPartEnumCalculo => bodyPartEnum;

		public override Side side => Side.none;

		public override List<Collider> skinColliders => m_colliders;

		public override HashSet<Collider> skinCollidersSet => m_collidersSet;

		public override bool PointIsInside(Vector3 worldPoint)
		{
			return false;
		}

		protected override bool CalcularPartesImpactadas(RaycastHit hit, IList<BodyPartEnum> result)
		{
			result.Add(requiereBodyPartEnumCalculo.Value);
			return true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			rigid.GetComponentsInChildren(m_colliders);
			m_collidersSet = new HashSet<Collider>(m_colliders);
		}
	}
}
