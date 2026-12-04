using System;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class Ext_ReaccionHumana
	{
		public static DisplayableBuffCategory ParseToCategory(this ReaccionHumana emo)
		{
			return emo switch
			{
				ReaccionHumana.None => DisplayableBuffCategory.None, 
				ReaccionHumana.concentToHero => DisplayableBuffCategory.favorability, 
				ReaccionHumana.dolor => DisplayableBuffCategory.pain, 
				ReaccionHumana.rabia => DisplayableBuffCategory.rage, 
				ReaccionHumana.placer => DisplayableBuffCategory.pleasure, 
				ReaccionHumana.arousal => DisplayableBuffCategory.pleasure, 
				ReaccionHumana.miedo => DisplayableBuffCategory.fear, 
				ReaccionHumana.decepcion => DisplayableBuffCategory.decep, 
				ReaccionHumana.alivio => DisplayableBuffCategory.pain, 
				ReaccionHumana.desHielo => DisplayableBuffCategory.fear, 
				_ => DisplayableBuffCategory.other, 
			};
		}

		public static PrioridadDeParteDelCuerpoHumanoContexto Parce(this ReaccionHumana reacc)
		{
			switch (reacc)
			{
			case ReaccionHumana.None:
				return PrioridadDeParteDelCuerpoHumanoContexto.@fixed;
			case ReaccionHumana.dolor:
				return PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor;
			case ReaccionHumana.rabia:
			case ReaccionHumana.asco:
			case ReaccionHumana.miedo:
				return PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.placer:
			case ReaccionHumana.arousal:
			case ReaccionHumana.alegria:
			case ReaccionHumana.decepcion:
			case ReaccionHumana.desHielo:
				return PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor;
			case ReaccionHumana.asombro:
			case ReaccionHumana.tristeza:
			case ReaccionHumana.felicidad:
			case ReaccionHumana.alivio:
			case ReaccionHumana.aburrimiento:
				Debug.LogException(new NotImplementedException());
				return PrioridadDeParteDelCuerpoHumanoContexto.@fixed;
			default:
				throw new ArgumentOutOfRangeException(reacc.ToString());
			}
		}

		public static bool EsPositiva(this ReaccionHumana reacc)
		{
			switch (reacc)
			{
			case ReaccionHumana.None:
			case ReaccionHumana.dolor:
			case ReaccionHumana.rabia:
			case ReaccionHumana.asco:
			case ReaccionHumana.tristeza:
			case ReaccionHumana.miedo:
			case ReaccionHumana.decepcion:
			case ReaccionHumana.aburrimiento:
				return false;
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.asombro:
			case ReaccionHumana.placer:
			case ReaccionHumana.arousal:
			case ReaccionHumana.alegria:
			case ReaccionHumana.felicidad:
			case ReaccionHumana.alivio:
			case ReaccionHumana.desHielo:
				return true;
			default:
				throw new ArgumentOutOfRangeException(reacc.ToString());
			}
		}
	}
}
