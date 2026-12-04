namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IZonaErogenaData<T> : IDataSet<T>
	{
		T normalSensibilidad { get; }

		T altaSensibilidad { get; }

		T muyAltaSensibilidad { get; }

		T bajaSensibilidad { get; }

		T muyBajaSensibilidad { get; }
	}
}
