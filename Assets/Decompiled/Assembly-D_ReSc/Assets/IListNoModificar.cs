using System.Collections;
using System.Collections.Generic;

namespace Assets
{
	public interface IListNoModificar<T> : IEnumerable, IEnumerable<T>
	{
		T this[int index] { get; }

		int Count { get; }

		int IndexOf(T item);

		bool Contains(T item);

		void CopyTo(T[] array, int arrayIndex);
	}
}
