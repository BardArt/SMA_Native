using Assets._ReusableScripts.Estimulos;

namespace Assets._ReusableScripts.Sonidos
{
	public class SonidoProductor : ObjetoEstimulante
	{
		public TexturaDeObjetoSonoro textura;

		public FormaDeObjetoSonoro forma;

		public float volumenMod = 1f;

		public float pitchMod = 1f;
	}
}
