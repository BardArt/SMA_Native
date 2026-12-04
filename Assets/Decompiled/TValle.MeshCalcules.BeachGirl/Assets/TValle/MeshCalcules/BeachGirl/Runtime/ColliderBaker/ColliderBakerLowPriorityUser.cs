using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public class ColliderBakerLowPriorityUser : GenericColliderBakerUser<SystemaMeshColliderBakerLowPriority, ColliderBakerLowPriorityUser, IMeshColliderBakerLowPriorityUser>, IMeshColliderBakerLowPriorityUser, IMeshColliderBakerUser<SystemaMeshColliderBakerLowPriority>, IUserDeSystema<SystemaMeshColliderBakerLowPriority>, IUserDeSystema, IMeshColliderBaker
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
