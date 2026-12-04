using System;

namespace Assets
{
	public static class TipoDeSemenEXT
	{
		public static bool PuedePenetrar(this TipoDeProp tipo)
		{
			switch (tipo)
			{
			case TipoDeProp.prop:
			case TipoDeProp.rectoscopio:
			case TipoDeProp.speculums:
			case TipoDeProp.bulbEnema:
			case TipoDeProp.termometro:
			case TipoDeProp.lubeTube:
			case TipoDeProp.dildo:
			case TipoDeProp.vaginoscopio:
			case TipoDeProp.fluoroscopio:
				return true;
			case TipoDeProp.camara:
			case TipoDeProp.phone:
			case TipoDeProp.jeringa:
			case TipoDeProp.fonendoscopio:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static PropQuePuedeEstimular GetEstimulanteProp(this TipoDeProp tipo)
		{
			return tipo switch
			{
				TipoDeProp.prop => PropQuePuedeEstimular.propSexToy, 
				TipoDeProp.camara => PropQuePuedeEstimular.camara, 
				TipoDeProp.phone => PropQuePuedeEstimular.phone, 
				TipoDeProp.rectoscopio => PropQuePuedeEstimular.rectoscopio, 
				TipoDeProp.speculums => PropQuePuedeEstimular.speculums, 
				TipoDeProp.bulbEnema => PropQuePuedeEstimular.bulbEnema, 
				TipoDeProp.termometro => PropQuePuedeEstimular.termometro, 
				TipoDeProp.jeringa => PropQuePuedeEstimular.jeringa, 
				TipoDeProp.fonendoscopio => PropQuePuedeEstimular.fonendoscopio, 
				TipoDeProp.lubeTube => PropQuePuedeEstimular.lubeTube, 
				TipoDeProp.dildo => PropQuePuedeEstimular.dildo, 
				TipoDeProp.vaginoscopio => PropQuePuedeEstimular.vaginoscopio, 
				TipoDeProp.fluoroscopio => PropQuePuedeEstimular.fluoroscopio, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static SemenParticulaQuePuedeEstimular GetEstimulanteSemenParticle(this TipoDeSemen tipo)
		{
			return tipo switch
			{
				TipoDeSemen.semen => SemenParticulaQuePuedeEstimular.semen, 
				TipoDeSemen.water => SemenParticulaQuePuedeEstimular.water, 
				TipoDeSemen.orine => SemenParticulaQuePuedeEstimular.orine, 
				TipoDeSemen.lubricante => SemenParticulaQuePuedeEstimular.lubricante, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static float CapacidadDeHoleModSegunTipoDeSemen(this TipoDeSemen tipo, ParteDelCuerpoHumano parte)
		{
			if (!parte.EsHole())
			{
				throw new InvalidOperationException();
			}
			return tipo.CapacidadDeHoleModSegunTipoDeSemen((ParteDelCuerpoHumanoHole)parte);
		}

		public static float CapacidadDeHoleModSegunTipoDeSemen(this TipoDeSemen tipo, ParteDelCuerpoHumanoHole hole)
		{
			return hole switch
			{
				ParteDelCuerpoHumanoHole.bocaInterno => 1f, 
				ParteDelCuerpoHumanoHole.vag => 1f, 
				ParteDelCuerpoHumanoHole.ano => tipo switch
				{
					TipoDeSemen.semen => 1f, 
					TipoDeSemen.water => 20f, 
					TipoDeSemen.orine => 20f, 
					TipoDeSemen.lubricante => 1f, 
					_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
				}, 
				_ => throw new ArgumentOutOfRangeException(hole.ToString()), 
			};
		}
	}
}
