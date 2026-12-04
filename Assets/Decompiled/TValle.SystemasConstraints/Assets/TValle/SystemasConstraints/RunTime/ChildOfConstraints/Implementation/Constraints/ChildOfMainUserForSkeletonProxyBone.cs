using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts.Constraints;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Implementation.Constraints
{
	public class ChildOfMainUserForSkeletonProxyBone : ChildOfBaseUserForSkeletonProxyBone<ChildOfMainUserForSkeletonProxyBone, ISystemaMainChildOfUser, SystemaMainChildOf>, ISystemaMainChildOfUser, IUserDeSystema<SystemaMainChildOf>, IUserDeSystema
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
