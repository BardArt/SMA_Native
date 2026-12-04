using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class NonSkinnedMaleHitSkin<Tcol> : NonSkinnedMaleHitSkinBase where Tcol : NonSkinnedMaleHitSkinBase.BaseColliders, new()
	{
		[ReadOnlyUI]
		[SerializeField]
		protected Tcol m_colliders = new Tcol();

		public Tcol colliders => m_colliders;

		public sealed override BaseColliders baseColliders => m_colliders;
	}
}
