using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.Holes
{
	public sealed class ControlladorDeAperturaYProfundidadVirtualDeVag : ControlladorDeAperturaYProfundidadVirtualDeHole
	{
		private VagHole m_vag;

		protected override BoneStretchedChain hole => m_vag;

		protected override void StartUnityEvent()
		{
			m_vag = this.GetComponentEnRoot<VagHole>();
			base.StartUnityEvent();
		}
	}
}
