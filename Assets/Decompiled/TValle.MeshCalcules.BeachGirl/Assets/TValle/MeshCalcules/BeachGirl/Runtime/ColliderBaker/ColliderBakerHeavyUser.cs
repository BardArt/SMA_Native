using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;
using Assets.SystemaMeshColliderBake.Implementation;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public class ColliderBakerHeavyUser : GenericColliderBakerUser<SystemaMeshColliderBakerHeavy, ColliderBakerHeavyUser, IMeshColliderBakerHeavyUser>, IMeshColliderBakerHeavyUser, IMeshColliderBakerUser<SystemaMeshColliderBakerHeavy>, IUserDeSystema<SystemaMeshColliderBakerHeavy>, IUserDeSystema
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
