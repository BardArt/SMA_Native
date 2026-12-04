using System;

namespace RootMotion.Dynamics.TavoRootMotion
{
	public interface IPuppetUpdater
	{
		event Action beforeFixedUpdate;

		event Action afterFixedUpdate;

		event Action beforeUpdate;

		event Action afterUpdate;

		event Action beforeLateUpdate;

		event Action afterLateUpdate;

		void Update();

		void FixedUpdate();

		void LateUpdate();
	}
}
