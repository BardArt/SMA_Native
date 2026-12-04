namespace Assets
{
	public interface IConvinable : IEsConvinable
	{
		void Convinar(object other);
	}
	public interface IConvinable<T> : IEsConvinable<T> where T : class
	{
		void Convinar(T other);
	}
}
