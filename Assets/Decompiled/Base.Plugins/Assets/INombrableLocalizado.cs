namespace Assets
{
	public interface INombrableLocalizado : INombrable, INombrableLocalizadoSimple
	{
		bool esPlural { get; }

		bool esFemenino { get; }
	}
}
