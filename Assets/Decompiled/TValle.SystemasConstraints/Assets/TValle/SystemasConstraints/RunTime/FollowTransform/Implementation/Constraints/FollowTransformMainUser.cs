using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.FollowTransform.Abstracts.Constraints;

namespace Assets.TValle.SystemasConstraints.RunTime.FollowTransform.Implementation.Constraints
{
	public class FollowTransformMainUser : FollowTransformBaseUser<FollowTransformMainUser, ISystemaMainFollowTransformUser, SystemaMainFollowTransform>, ISystemaMainFollowTransformUser, IUserDeSystema<SystemaMainFollowTransform>, IUserDeSystema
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
