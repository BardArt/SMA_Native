using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Holes.Testing
{
	public class HoleFondoHitSkinInitiater : CustomMonobehaviour
	{
		public BoneStretchedChain hole;

		public FemalePenetracionTipo tipo;

		public HoleFondoHitSkin target;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			hole.stared += Hole_stared;
		}

		private void Hole_stared(object sender)
		{
			target.Init(hole, null, tipo);
		}
	}
}
