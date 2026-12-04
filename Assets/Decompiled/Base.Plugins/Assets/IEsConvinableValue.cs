namespace Assets
{
	public interface IEsConvinableValue<T> where T : struct
	{
		bool Convinable(ref T other);
	}
}
