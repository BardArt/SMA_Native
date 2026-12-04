using Assets;

public interface ICharacterRespirador
{
	bool currentCanBreath { get; }

	float currentBreathFreq { get; }

	CanzancioEstado cansancioEstado { get; }

	bool canzado { get; }

	bool ahogado { get; }

	bool descanzado { get; }

	float saturacionDeOxigeno { get; }

	float cansamientoWeight { get; }

	float ahogadoWeight { get; }

	float saturacionDeOxigenoWeigth { get; }

	ModificableDeFloat demandaDeOxigenoModificable { get; }

	ModificableDeFloat demandaDeOxigenoAntesDeCansanrseModificable { get; }

	void ChangeSaturacionNext(float chageValue);
}
