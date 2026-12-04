using System;

namespace Assets
{
	public interface IPoolableItem
	{
		Guid poolOwner { get; }

		void SetOwner(ref Guid id);

		bool Compare(ref Guid id);
	}
}
