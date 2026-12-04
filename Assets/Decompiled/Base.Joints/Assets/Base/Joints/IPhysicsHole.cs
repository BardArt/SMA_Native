using System.Collections.Generic;

namespace Assets.Base.Joints
{
	public interface IPhysicsHole
	{
		IReadOnlyList<IPhysicsHolePoint> points { get; }
	}
}
