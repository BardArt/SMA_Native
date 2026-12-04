using System.Collections.Generic;

namespace Assets
{
	public class SimplePoolDeCollection<T_Collection, T> : SimplePool<T_Collection> where T_Collection : class, ICollection<T>, new()
	{
		public override T_Collection GetItem()
		{
			T_Collection item = base.GetItem();
			item.Clear();
			return item;
		}

		protected override void ReturningItem(T_Collection item)
		{
			base.ReturningItem(item);
			item.Clear();
		}
	}
}
