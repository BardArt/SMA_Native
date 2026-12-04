using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;

namespace Assets.TValle.BeachGirl.Runtime.Skins
{
	public interface ISkinOnCollisionStayListiner
	{
		void OnStay(ColisionBasicaV2 collision, Skin sender);
	}
}
