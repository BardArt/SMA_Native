using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas.Users;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.FollowTransform.Abstracts.Constraints;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public sealed class TransformFollowersAfterLastUser : FollowTransformBaseUser<TransformFollowersAfterLastUser, ISystemaTransformFollowersAfterLastUser, SystemaTransformFollowersAfterLast>, ISystemaTransformFollowersAfterLastUser, IUserDeSystema<SystemaTransformFollowersAfterLast>, IUserDeSystema
	{
	}
}
