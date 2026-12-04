using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public class ColliderBakerAfterPhysicsLowPriorityUser : GenericColliderBakerUser<SystemaMeshColliderBakerAfterLowPriorityPhysics, ColliderBakerAfterPhysicsLowPriorityUser, IMeshColliderBakerAfterPhysicsLowPriorityUser>, IMeshColliderBakerAfterPhysicsLowPriorityUser, IMeshColliderBakerUser<SystemaMeshColliderBakerAfterLowPriorityPhysics>, IUserDeSystema<SystemaMeshColliderBakerAfterLowPriorityPhysics>, IUserDeSystema, IMeshColliderBaker
	{
		bool IUserDeSystema.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}
