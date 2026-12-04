using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Constraints;

namespace Assets.SystemasConstraints.DampedTrackConstraints.Implementation.Constraints
{
	public class DampedTrackMainUserForSkeleton : DampedTrackBaseUserForSkeleton<DampedTrackMainUserForSkeleton, ISystemaMainDampedTrackUser, SystemaMainDampedTrack>, ISystemaMainDampedTrackUser, IUserDeSystema<SystemaMainDampedTrack>, IUserDeSystema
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
