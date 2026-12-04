namespace Assets
{
	public interface IConvinableInterval : IEsConvinable
	{
		void ConvinarInterval(object other, float coolDown);
	}
	public interface IConvinableInterval<T> : IEsConvinable<T> where T : class
	{
		void ConvinarInterval(T other, float coolDown);
	}
}
