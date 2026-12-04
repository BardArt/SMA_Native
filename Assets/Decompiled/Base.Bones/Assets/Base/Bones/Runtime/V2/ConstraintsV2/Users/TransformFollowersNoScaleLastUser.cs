using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas.Users;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.FollowTransform.Abstracts.Constraints;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public sealed class TransformFollowersNoScaleLastUser : FollowTransformNoScaleBaseUser<TransformFollowersNoScaleLastUser, ISystemaTransformFollowersNoScaleLastUser, SystemaTransformNoScaleFollowersLast>, ISystemaTransformFollowersNoScaleLastUser, IUserDeSystema<SystemaTransformNoScaleFollowersLast>, IUserDeSystema
	{
	}
}
