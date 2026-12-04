using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public interface IMeshColliderBakerAfterPhysicsLowPriorityUser : IMeshColliderBakerUser<SystemaMeshColliderBakerAfterLowPriorityPhysics>, IUserDeSystema<SystemaMeshColliderBakerAfterLowPriorityPhysics>, IUserDeSystema, IMeshColliderBaker
	{
	}
}
