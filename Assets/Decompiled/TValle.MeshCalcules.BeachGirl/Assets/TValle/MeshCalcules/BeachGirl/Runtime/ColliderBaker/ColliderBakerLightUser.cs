using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;
using Assets.SystemaMeshColliderBake.Implementation;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public class ColliderBakerLightUser : GenericColliderBakerUser<SystemaMeshColliderBakerLight, ColliderBakerLightUser, IMeshColliderBakerLightUser>, IMeshColliderBakerLightUser, IMeshColliderBakerUser<SystemaMeshColliderBakerLight>, IUserDeSystema<SystemaMeshColliderBakerLight>, IUserDeSystema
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
