using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;

namespace Assets.SystemaMeshColliderBake.Implementation
{
	public interface IMeshColliderBakerHeavyUser : IMeshColliderBakerUser<SystemaMeshColliderBakerHeavy>, IUserDeSystema<SystemaMeshColliderBakerHeavy>, IUserDeSystema
	{
	}
}
