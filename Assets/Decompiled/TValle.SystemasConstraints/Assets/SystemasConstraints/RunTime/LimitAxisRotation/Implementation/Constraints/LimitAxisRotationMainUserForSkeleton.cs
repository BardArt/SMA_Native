using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts.Constraints;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Implementation.Constraints
{
	public class LimitAxisRotationMainUserForSkeleton : LimitAxisRotationBaseUserForSkeleton<LimitAxisRotationMainUserForSkeleton, ISystemaMainLimitAxisRotationUser, SystemaMainLimitAxisRotation>, ISystemaMainLimitAxisRotationUser, IUserDeSystema<SystemaMainLimitAxisRotation>, IUserDeSystema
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
