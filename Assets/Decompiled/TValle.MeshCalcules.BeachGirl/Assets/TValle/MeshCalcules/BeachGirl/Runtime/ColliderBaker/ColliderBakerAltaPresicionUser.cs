using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemaMeshColliderBake.Abstract;
using Assets.SystemaMeshColliderBake.Implementation;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker
{
	public class ColliderBakerAltaPresicionUser : GenericColliderBakerUser<SystemaMeshColliderBakerAltaPresicion, ColliderBakerAltaPresicionUser, IMeshColliderBakerAltaPresicionUser>, IMeshColliderBakerAltaPresicionUser, IMeshColliderBakerUser<SystemaMeshColliderBakerAltaPresicion>, IUserDeSystema<SystemaMeshColliderBakerAltaPresicion>, IUserDeSystema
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
