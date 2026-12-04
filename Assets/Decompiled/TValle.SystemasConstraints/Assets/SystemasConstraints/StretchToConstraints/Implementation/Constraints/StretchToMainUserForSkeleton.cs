using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts.Constraints;

namespace Assets.SystemasConstraints.StretchToConstraints.Implementation.Constraints
{
	public class StretchToMainUserForSkeleton : StretchToBaseUserForSkeleton<StretchToMainUserForSkeleton, ISystemaMainStretchToUser, SystemaMainStretchTo>, ISystemaMainStretchToUser, IUserDeSystema<SystemaMainStretchTo>, IUserDeSystema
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
