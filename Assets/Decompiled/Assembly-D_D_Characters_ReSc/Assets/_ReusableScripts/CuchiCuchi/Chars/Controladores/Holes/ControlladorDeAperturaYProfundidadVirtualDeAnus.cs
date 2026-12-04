using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.Holes
{
	public sealed class ControlladorDeAperturaYProfundidadVirtualDeAnus : ControlladorDeAperturaYProfundidadVirtualDeHole
	{
		private AnusHole m_anus;

		protected override BoneStretchedChain hole => m_anus;

		protected override void StartUnityEvent()
		{
			m_anus = this.GetComponentEnRoot<AnusHole>();
			base.StartUnityEvent();
		}
	}
}
