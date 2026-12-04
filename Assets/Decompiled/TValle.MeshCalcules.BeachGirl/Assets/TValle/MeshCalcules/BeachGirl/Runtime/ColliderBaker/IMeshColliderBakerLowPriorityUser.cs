using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public interface IMeshColliderBakerLowPriorityUser : IMeshColliderBakerUser<SystemaMeshColliderBakerLowPriority>, IUserDeSystema<SystemaMeshColliderBakerLowPriority>, IUserDeSystema, IMeshColliderBaker
	{
	}
}
