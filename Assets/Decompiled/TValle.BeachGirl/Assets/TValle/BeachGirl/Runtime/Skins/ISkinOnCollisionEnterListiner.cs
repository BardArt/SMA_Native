using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;

namespace Assets.TValle.BeachGirl.Runtime.Skins
{
	public interface ISkinOnCollisionEnterListiner
	{
		void OnEnter(ColisionBasicaV2 collision, Skin sender);
	}
}
