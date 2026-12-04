namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IZonaErogenaUbicacionData<T> : IDataSet<T>
	{
		T cabeza { get; }

		T pecho { get; }

		T cintura { get; }

		T cadera { get; }

		T entrepierna { get; }

		T brazos { get; }

		T piernas { get; }
	}
}
