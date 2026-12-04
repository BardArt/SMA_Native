using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.SemiTrackConstraints.Abstracts.Constraints;

namespace Assets.SystemasConstraints.SemiTrackConstraints.Implementation.Constraints
{
	public class SemiTrackMainUserForSkeleton : SemiTrackBaseUserForSkeleton<SemiTrackMainUserForSkeleton, ISystemaMainSemiTrackUser, SystemaMainSemiTrack>, ISystemaMainSemiTrackUser, IUserDeSystema<SystemaMainSemiTrack>, IUserDeSystema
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
