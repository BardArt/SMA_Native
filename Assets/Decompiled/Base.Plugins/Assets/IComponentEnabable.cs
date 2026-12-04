using System;

namespace Assets
{
	public interface IComponentEnabable
	{
		bool isActiveAndEnabled { get; }

		event Action<object> onEnabled;

		event Action<object> onDisabled;
	}
}
