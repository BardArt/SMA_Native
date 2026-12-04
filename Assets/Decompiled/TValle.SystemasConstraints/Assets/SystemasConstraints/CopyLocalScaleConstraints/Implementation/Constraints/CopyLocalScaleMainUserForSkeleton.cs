using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts.Constraints;

namespace Assets.SystemasConstraints.CopyLocalScaleConstraints.Implementation.Constraints
{
	public class CopyLocalScaleMainUserForSkeleton : CopyLocalScaleBaseUserForSkeleton<CopyLocalScaleMainUserForSkeleton, ISystemaMainCopyLocalScaleUser, SystemaMainCopyLocalScale>, ISystemaMainCopyLocalScaleUser, IUserDeSystema<SystemaMainCopyLocalScale>, IUserDeSystema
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
