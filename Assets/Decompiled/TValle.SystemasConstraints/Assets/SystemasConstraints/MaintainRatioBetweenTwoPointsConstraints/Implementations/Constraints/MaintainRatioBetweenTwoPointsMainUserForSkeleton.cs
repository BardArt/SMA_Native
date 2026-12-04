using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts.Constraints;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Implementations.Constraints
{
	public class MaintainRatioBetweenTwoPointsMainUserForSkeleton : MaintainRatioBetweenTwoPointsBaseUserForSkeleton<MaintainRatioBetweenTwoPointsMainUserForSkeleton, ISystemaMainMaintainRatioBetweenTwoPointsUser, SystemaMainMaintainRatioBetweenTwoPoints>, ISystemaMainMaintainRatioBetweenTwoPointsUser, IUserDeSystema<SystemaMainMaintainRatioBetweenTwoPoints>, IUserDeSystema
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
