using System;

namespace Assets
{
	public interface IPhysicsIKJustUpdater
	{
		event Action<IPhysicsIKJustUpdater> physicsIKJustUpdating;

		event Action<IPhysicsIKJustUpdater> physicsIKJustUpdated;
	}
}
