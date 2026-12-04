using Assets.TValle.BeachGirl.Runtime;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	public interface IDecoDeCasilla
	{
		void Decodificar(ref Silaba owner, ref Casilla casilla, int casillaIndex, out TipoDeCasillaPronunciable tipo, out Phoneme phoneme);

		bool CasillaSegundariaEsMuda(ref Casilla segunda, ref Casilla primera);

		bool CasillaPrimariaEsMuda(ref Casilla casilla);
	}
}
