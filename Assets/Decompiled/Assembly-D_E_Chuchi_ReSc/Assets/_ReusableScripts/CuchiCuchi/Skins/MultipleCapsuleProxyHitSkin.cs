using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class MultipleCapsuleProxyHitSkin : MultipleProxyHitSkin<CapsuleCollider>
	{
		protected sealed override ColliderCheckerBase ObtenerCheckDeCollider(CapsuleCollider col)
		{
			return new SingleCapsuleProxyHitSkin.CapsuleCheck(col, 0.003f);
		}

		protected sealed override bool DetectedColliderIsValid(Collider other)
		{
			return true;
		}
	}
}
