using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TValleCustomClases
{
	public abstract class BehaviourTreeNode : MonoBehaviour, IEnumerable<BehaviourTreeNode>, IEnumerable
	{
		public abstract BehaviourTreeNode parent { get; }

		protected abstract List<BehaviourTreeNode> children { get; }

		public virtual int count => children.Count;

		public virtual BehaviourTreeNode this[int i] => children[i];

		public virtual bool isvalid()
		{
			if (this != null && children != null)
			{
				return !children.Contains(null);
			}
			return false;
		}

		public IEnumerator<BehaviourTreeNode> GetEnumerator()
		{
			return children.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return children.GetEnumerator();
		}
	}
}
