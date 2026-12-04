using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts.Constraints;

namespace Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Implementation.Constraints
{
	public class FixTransformMainUserForSkeleton : FixTransformBaseUserForSkeleton<FixTransformMainUserForSkeleton, ISystemaMainFixTransformUser, SystemaMainFixTransform>, ISystemaMainFixTransformUser, IUserDeSystema<SystemaMainFixTransform>, IUserDeSystema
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
