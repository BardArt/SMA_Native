namespace Assets
{
	public class SimplePoolDeClearables<T> : SimplePool<T> where T : class, IClearable, new()
	{
		public override T GetItem()
		{
			T item;
			for (item = base.GetItem(); item == null; item = base.GetItem())
			{
			}
			item.Clear();
			return item;
		}

		protected override void ReturningItem(T item)
		{
			base.ReturningItem(item);
			item.Clear();
		}
	}
}
