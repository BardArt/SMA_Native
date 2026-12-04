namespace Assets.TValle.BeachGirl.Runtime.Skins.PhysicsScripts
{
	public interface IHitSkinCollisionListener
	{
		void OnEnter(HitSkinColision collision);

		void OnStay(HitSkinColision collision);

		void OnExit(HitSkinColision lastCollision);
	}
}
