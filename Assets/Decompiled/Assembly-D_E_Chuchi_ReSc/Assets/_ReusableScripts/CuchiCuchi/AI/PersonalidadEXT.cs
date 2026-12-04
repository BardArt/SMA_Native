using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class PersonalidadEXT
	{
		public static Personalidad.TipoDeRespuestaDeDialogoDeHeroina Parse(this Personalidad.Tipo tipo)
		{
			switch (tipo)
			{
			case Personalidad.Tipo.None:
				return Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None;
			case Personalidad.Tipo.timido:
				return Personalidad.TipoDeRespuestaDeDialogoDeHeroina.timida;
			case Personalidad.Tipo.pervertido:
				return Personalidad.TipoDeRespuestaDeDialogoDeHeroina.pervertida;
			case Personalidad.Tipo.extrovertido:
			case Personalidad.Tipo.respetuoso:
				return Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
			case Personalidad.Tipo.grosero:
				return Personalidad.TipoDeRespuestaDeDialogoDeHeroina.grosera;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}
	}
}
