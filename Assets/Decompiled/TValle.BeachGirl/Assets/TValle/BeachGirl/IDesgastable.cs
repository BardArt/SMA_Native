namespace Assets.TValle.BeachGirl
{
	public interface IDesgastable
	{
		float current { get; }

		float currentAI { get; }

		ModificableDeFloat minimo { get; }

		ModificableDeFloat sumable { get; }

		ModificableDeFloat modificable { get; }

		void CalcularDesgastes(out float desgasteMinimo, out float desgasteActual, out float desgasteLimpio);
	}
}
