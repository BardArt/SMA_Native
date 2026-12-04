namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public interface IMultipleValorElemento<T1>
	{
		T1 item1 { get; }
	}
	public interface IMultipleValorElemento<T1, T2> : IMultipleValorElemento<T1>
	{
		T2 item2 { get; }
	}
	public interface IMultipleValorElemento<T1, T2, T3> : IMultipleValorElemento<T1, T2>, IMultipleValorElemento<T1>
	{
		T3 item3 { get; }
	}
	public interface IMultipleValorElemento<T1, T2, T3, T4> : IMultipleValorElemento<T1, T2, T3>, IMultipleValorElemento<T1, T2>, IMultipleValorElemento<T1>
	{
		T4 item4 { get; }
	}
	public interface IMultipleValorElemento<T1, T2, T3, T4, T5> : IMultipleValorElemento<T1, T2, T3, T4>, IMultipleValorElemento<T1, T2, T3>, IMultipleValorElemento<T1, T2>, IMultipleValorElemento<T1>
	{
		T5 item5 { get; }
	}
}
