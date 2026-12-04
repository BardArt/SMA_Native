using System;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	[Serializable]
	public struct MultipleValorElemento<T1, T2> : IMultipleValorElemento<T1, T2>, IMultipleValorElemento<T1>
	{
		public T1 item1;

		public T2 item2;

		T1 IMultipleValorElemento<T1>.item1 => item1;

		T2 IMultipleValorElemento<T1, T2>.item2 => item2;

		public MultipleValorElemento(T1 Item1, T2 Item2)
		{
			item1 = Item1;
			item2 = Item2;
		}
	}
	[Serializable]
	public struct MultipleValorElemento<T1, T2, T3>
	{
		public T1 item1;

		public T2 item2;

		public T3 item3;

		public MultipleValorElemento(T1 Item1, T2 Item2, T3 Item3)
		{
			item1 = Item1;
			item2 = Item2;
			item3 = Item3;
		}
	}
	[Serializable]
	public struct MultipleValorElemento<T1, T2, T3, T4> : IMultipleValorElemento<T1, T2, T3, T4>, IMultipleValorElemento<T1, T2, T3>, IMultipleValorElemento<T1, T2>, IMultipleValorElemento<T1>
	{
		public T1 item1;

		public T2 item2;

		public T3 item3;

		public T4 item4;

		T1 IMultipleValorElemento<T1>.item1 => item1;

		T2 IMultipleValorElemento<T1, T2>.item2 => item2;

		T3 IMultipleValorElemento<T1, T2, T3>.item3 => item3;

		T4 IMultipleValorElemento<T1, T2, T3, T4>.item4 => item4;

		public MultipleValorElemento(T1 Item1, T2 Item2, T3 Item3, T4 Item4)
		{
			item1 = Item1;
			item2 = Item2;
			item3 = Item3;
			item4 = Item4;
		}
	}
	[Serializable]
	public struct MultipleValorElemento<T1, T2, T3, T4, T5> : IMultipleValorElemento<T1, T2, T3, T4, T5>, IMultipleValorElemento<T1, T2, T3, T4>, IMultipleValorElemento<T1, T2, T3>, IMultipleValorElemento<T1, T2>, IMultipleValorElemento<T1>
	{
		public T1 item1;

		public T2 item2;

		public T3 item3;

		public T4 item4;

		public T5 item5;

		T1 IMultipleValorElemento<T1>.item1 => item1;

		T2 IMultipleValorElemento<T1, T2>.item2 => item2;

		T3 IMultipleValorElemento<T1, T2, T3>.item3 => item3;

		T4 IMultipleValorElemento<T1, T2, T3, T4>.item4 => item4;

		T5 IMultipleValorElemento<T1, T2, T3, T4, T5>.item5 => item5;

		public MultipleValorElemento(T1 Item1, T2 Item2, T3 Item3, T4 Item4, T5 Item5)
		{
			item1 = Item1;
			item2 = Item2;
			item3 = Item3;
			item4 = Item4;
			item5 = Item5;
		}
	}
}
