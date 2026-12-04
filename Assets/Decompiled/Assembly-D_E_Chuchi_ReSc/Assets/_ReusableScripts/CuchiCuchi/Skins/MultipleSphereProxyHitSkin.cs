using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class MultipleSphereProxyHitSkin : MultipleProxyHitSkin<SphereCollider>
	{
		protected override bool DetectedColliderIsValid(Collider other)
		{
			return true;
		}

		protected override ColliderCheckerBase ObtenerCheckDeCollider(SphereCollider col)
		{
			return new SingleSphereProxyHitSkin.SphereCheck(col, 0.003f);
		}
	}
}
