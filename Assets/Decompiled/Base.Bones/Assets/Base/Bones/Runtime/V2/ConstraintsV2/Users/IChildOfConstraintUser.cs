using UnityEngine;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public interface IChildOfConstraintUser
	{
		void SetReferences(Transform constrained, Transform target);
	}
}
