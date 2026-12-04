using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts.Constraints;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Implementation.Constraints
{
	public class DualQuaternionMainUserForSkeleton : DualQuaternionBaseUserForSkeleton<DualQuaternionMainUserForSkeleton, ISystemaMainDualQuaternionUser, SystemaMainDualQuaternion>, ISystemaMainDualQuaternionUser, IUserDeSystema<SystemaMainDualQuaternion>, IUserDeSystema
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
