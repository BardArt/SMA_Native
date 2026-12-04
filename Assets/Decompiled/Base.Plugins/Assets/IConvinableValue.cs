namespace Assets
{
	public interface IConvinableValue<T> : IEsConvinableValue<T> where T : struct
	{
		void Convinar(ref T other);
	}
}
