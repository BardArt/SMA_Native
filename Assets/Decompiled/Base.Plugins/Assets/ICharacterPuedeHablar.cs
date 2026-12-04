namespace Assets
{
	public interface ICharacterPuedeHablar
	{
		bool PuedeIntentarHablar(out bool duracionEsIndefinida);

		bool PuedeHablarConClaridad(out bool duracionEsIndefinida);
	}
}
