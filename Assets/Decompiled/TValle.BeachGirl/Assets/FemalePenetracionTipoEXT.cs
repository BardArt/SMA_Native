using System;

namespace Assets
{
	public static class FemalePenetracionTipoEXT
	{
		public static ParteDelCuerpoHumano ParseAParteDelCuerpoHumano(this FemalePenetracionTipo tipo)
		{
			return tipo switch
			{
				FemalePenetracionTipo.anus => ParteDelCuerpoHumano.ano, 
				FemalePenetracionTipo.vag => ParteDelCuerpoHumano.vag, 
				FemalePenetracionTipo.facial => ParteDelCuerpoHumano.bocaInterno, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static FemalePenetracionTipo ParseAPenetracionTipo(this ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.ano => FemalePenetracionTipo.anus, 
				ParteDelCuerpoHumano.vag => FemalePenetracionTipo.vag, 
				ParteDelCuerpoHumano.bocaInterno => FemalePenetracionTipo.facial, 
				_ => throw new ArgumentOutOfRangeException(parte.ToString()), 
			};
		}
	}
}
