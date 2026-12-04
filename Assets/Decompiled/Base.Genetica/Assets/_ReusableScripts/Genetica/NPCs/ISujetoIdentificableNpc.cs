using Assets._ReusableScripts.NPCs;

namespace Assets._ReusableScripts.Genetica.NPCs
{
	public interface ISujetoIdentificableNpc : ISujetoNpc, INpc, INpcIdentificable
	{
		ISujetoIdentificable aparienciaFisica { get; }

		ISujetoIdentificable personalidad { get; }
	}
}
