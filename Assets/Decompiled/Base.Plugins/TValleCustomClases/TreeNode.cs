using System.Collections;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public abstract class TreeNode<T> : IEnumerable<TreeNode<T>>, IEnumerable
	{
		public abstract TreeNode<T> parent { get; }

		public abstract T value { get; }

		protected abstract List<TreeNode<T>> children { get; }

		public virtual int count => children.Count;

		public virtual TreeNode<T> this[int i] => children[i];

		public virtual bool isvalid()
		{
			if (value != null && children != null)
			{
				return !children.Contains(null);
			}
			return false;
		}

		public IEnumerator<TreeNode<T>> GetEnumerator()
		{
			return children.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return children.GetEnumerator();
		}
	}
}
