using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Constraints;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas.Users;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public class DampedTrackPhysicsUserForSkeleton : DampedTrackBaseUserForSkeleton<DampedTrackPhysicsUserForSkeleton, ISystemaPhysicsDamperTrackUser, SystemaPhysicsDamperTrack>, ISystemaPhysicsDamperTrackUser, IUserDeSystema<SystemaPhysicsDamperTrack>, IUserDeSystema
	{
	}
}
