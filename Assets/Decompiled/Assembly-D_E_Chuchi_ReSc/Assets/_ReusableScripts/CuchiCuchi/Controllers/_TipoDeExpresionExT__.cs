using System;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public static class _TipoDeExpresionExT__
	{
		public static bool TryParceAExpresion(this ReaccionHumana reaccion, out ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipoDeExpresion)
		{
			switch (reaccion)
			{
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.alegria:
			case ReaccionHumana.felicidad:
			case ReaccionHumana.desHielo:
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria;
				return true;
			case ReaccionHumana.dolor:
			case ReaccionHumana.decepcion:
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
				return true;
			case ReaccionHumana.rabia:
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
				return true;
			case ReaccionHumana.placer:
			case ReaccionHumana.arousal:
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
				return true;
			case ReaccionHumana.miedo:
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
				return true;
			default:
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria;
				return false;
			}
		}

		public static ControlladorDeGestosFacialesEmocionales.TipoDeExpresion ParceAExpresion(this ReaccionHumana reaccion)
		{
			switch (reaccion)
			{
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.alegria:
			case ReaccionHumana.felicidad:
			case ReaccionHumana.desHielo:
				return ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria;
			case ReaccionHumana.dolor:
			case ReaccionHumana.decepcion:
				return ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
			case ReaccionHumana.rabia:
				return ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
			case ReaccionHumana.placer:
			case ReaccionHumana.arousal:
				return ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
			case ReaccionHumana.miedo:
				return ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
			default:
				throw new ArgumentOutOfRangeException(reaccion.ToString());
			}
		}
	}
}
