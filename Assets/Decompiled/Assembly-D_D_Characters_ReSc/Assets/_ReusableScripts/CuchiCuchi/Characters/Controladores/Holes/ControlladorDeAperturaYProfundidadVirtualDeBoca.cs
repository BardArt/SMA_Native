using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes
{
	public sealed class ControlladorDeAperturaYProfundidadVirtualDeBoca : ControlladorDeAperturaYProfundidadVirtualDeHole
	{
		private BocaHole m_hole;

		protected override BoneStretchedChain hole => m_hole;

		protected override void StartUnityEvent()
		{
			m_hole = this.GetComponentEnRoot<BocaHole>();
			base.StartUnityEvent();
		}
	}
}
