using Assets.TValle.BeachGirl.Runtime.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public class RedirectorDeSkinOnCollisionStayListiner : CustomMonobehaviour, ISkinOnCollisionStayListiner
	{
		private ISkinOnCollisionStayListiner m_padre;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_padre = base.transform.parent.GetComponentInParent<ISkinOnCollisionStayListiner>();
		}

		public void OnStay(ColisionBasicaV2 collision, Skin sender)
		{
			m_padre?.OnStay(collision, sender);
		}
	}
}
