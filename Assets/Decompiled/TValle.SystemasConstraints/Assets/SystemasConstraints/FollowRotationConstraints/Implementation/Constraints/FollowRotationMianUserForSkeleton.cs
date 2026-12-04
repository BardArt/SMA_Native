using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.FollowRotationConstraints.Abstracts.Constraints;

namespace Assets.SystemasConstraints.FollowRotationConstraints.Implementation.Constraints
{
	public class FollowRotationMianUserForSkeleton : FollowRotationBaseUserForSkeleton<FollowRotationMianUserForSkeleton, ISystemaMainFollowRotationUser, SystemaMainFollowRotation>, ISystemaMainFollowRotationUser, IUserDeSystema<SystemaMainFollowRotation>, IUserDeSystema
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
