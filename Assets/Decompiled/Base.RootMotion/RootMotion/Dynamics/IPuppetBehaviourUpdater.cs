using System;

namespace RootMotion.Dynamics
{
	public interface IPuppetBehaviourUpdater
	{
		event Action<IPuppetBehaviourUpdater, BehaviourBase> fixedUpdating;

		event Action<IPuppetBehaviourUpdater, BehaviourBase> updating;

		event Action<IPuppetBehaviourUpdater, BehaviourBase> lateUpdating;
	}
}
