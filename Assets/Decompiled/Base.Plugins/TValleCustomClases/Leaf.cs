using System.Collections;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public abstract class Leaf<T> : TreeNode<T>, IEnumerable<TreeNode<T>>, IEnumerable
	{
		protected override List<TreeNode<T>> children => new List<TreeNode<T>>();

		public override int count => 0;

		public override TreeNode<T> this[int i] => null;

		public override bool isvalid()
		{
			return value != null;
		}
	}
}
