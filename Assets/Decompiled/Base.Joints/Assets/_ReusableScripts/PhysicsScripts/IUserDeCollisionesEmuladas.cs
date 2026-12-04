namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IUserDeCollisionesEmuladas<TCollision> : IBasicUser<TCollision, IColisionEmuladaData> where TCollision : ColisionEmuladaV2
	{
	}
}
