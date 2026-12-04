namespace Assets
{
	public interface IEsConvinable
	{
		bool Convinable(object other);
	}
	public interface IEsConvinable<T> where T : class
	{
		bool Convinable(T other);
	}
}
