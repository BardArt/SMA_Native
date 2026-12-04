using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class CondicionesDeEvolturaCondicional
	{
		public const float puntajeMinimo = 0f;

		[Space]
		public ParesDeReaccion reaccion = new ParesDeReaccion();

		[Space]
		public TipoDeCalculoYTipoDeCalculador tipoDeCalculo = new TipoDeCalculoYTipoDeCalculador();

		[Space]
		public ParesTipoDeEstimulo tipoDeEstimulo = new ParesTipoDeEstimulo();

		[Space]
		public ParesDireccionDeEstimulo direccionDeEstimulo = new ParesDireccionDeEstimulo();

		[Space]
		public ParesPartesEstimulantes estimulante = new ParesPartesEstimulantes();

		[Space]
		public ParesPartesHumanas estimulada = new ParesPartesHumanas();

		public float Puntaje(ICalculoDeEstimulo calculo)
		{
			if (calculo == null)
			{
				return 0f;
			}
			float num = PuntajeDeReaccion(calculo, reaccion);
			if (num <= 0f)
			{
				return 0f;
			}
			ICalculoDeInteracionEstimulante calculo2 = calculo as ICalculoDeInteracionEstimulante;
			float num2 = PuntajeDeTipoEstimulo(calculo2, tipoDeEstimulo);
			if (num2 <= 0f)
			{
				return 0f;
			}
			float num3 = PuntajeDeDireccionEstimulo(calculo2, direccionDeEstimulo);
			if (num3 <= 0f)
			{
				return 0f;
			}
			float num4 = PuntajeDeEstimulante(calculo as ICalculoDeEstimuloDeParteEstimulante, estimulante);
			if (num4 <= 0f)
			{
				return 0f;
			}
			float num5 = PuntajeDeEstimulada(calculo2, estimulada);
			if (num5 <= 0f)
			{
				return 0f;
			}
			float num6 = PuntajeDeTipoDeCalculo(calculo, tipoDeCalculo);
			if (num6 <= 0f)
			{
				return 0f;
			}
			return Mathf.Pow(num * num2 * num3 * num4 * num5 * num6, 1f / 6f);
		}

		private static float PuntajeDeReaccion(ICalculoDeEstimulo calculo, ParesDeReaccion pares)
		{
			if (calculo == null)
			{
				return DevolverMinimoDe(pares);
			}
			Emocion emocion = calculo.emocion;
			if (emocion == null)
			{
				return DevolverMinimoDe(pares);
			}
			ParDeReaccion par;
			bool flag = pares.ContieneFlag(emocion.reaccion, out par);
			if (pares.invertirFlags)
			{
				if (flag)
				{
					return DevolverMinimoDe(pares);
				}
				return Mathf.Clamp(pares.cualquieraConfig.puntajeParaCualquiera, 0f, 100f) / 100f * pares.modDePuntaje;
			}
			if (!flag)
			{
				return DevolverMinimoDe(pares);
			}
			return Mathf.Clamp(par.puntaje, 0f, 100f) / 100f * pares.modDePuntaje;
		}

		private static float PuntajeDeTipoEstimulo(ICalculoDeInteracionEstimulante calculo, ParesTipoDeEstimulo pares)
		{
			if (calculo == null)
			{
				return DevolverMinimoDe(pares);
			}
			InteracionEstimulanteBasica estimuloBasico = calculo.estimuloBasico;
			if (estimuloBasico == null)
			{
				return DevolverMinimoDe(pares);
			}
			ParDeTipoDeEstimulo par;
			bool flag = pares.ContieneFlag(estimuloBasico.tipoDeEstimulo, out par);
			if (pares.invertirFlags)
			{
				if (flag)
				{
					return DevolverMinimoDe(pares);
				}
				return Mathf.Clamp(pares.cualquieraConfig.puntajeParaCualquiera, 0f, 100f) / 100f * pares.modDePuntaje;
			}
			if (!flag)
			{
				return DevolverMinimoDe(pares);
			}
			return Mathf.Clamp(par.puntaje, 0f, 100f) / 100f * pares.modDePuntaje;
		}

		private static float PuntajeDeDireccionEstimulo(ICalculoDeInteracionEstimulante calculo, ParesDireccionDeEstimulo pares)
		{
			if (calculo == null)
			{
				return DevolverMinimoDe(pares);
			}
			InteracionEstimulanteBasica estimuloBasico = calculo.estimuloBasico;
			if (estimuloBasico == null)
			{
				return DevolverMinimoDe(pares);
			}
			ParDeDirrecionDeEstimulo par;
			bool flag = pares.ContieneFlag(estimuloBasico.tipo, out par);
			if (pares.invertirFlags)
			{
				if (flag)
				{
					return DevolverMinimoDe(pares);
				}
				return Mathf.Clamp(pares.cualquieraConfig.puntajeParaCualquiera, 0f, 100f) / 100f * pares.modDePuntaje;
			}
			if (!flag)
			{
				return DevolverMinimoDe(pares);
			}
			return Mathf.Clamp(par.puntaje, 0f, 100f) / 100f * pares.modDePuntaje;
		}

		private static float PuntajeDeEstimulante(ICalculoDeEstimuloDeParteEstimulante calculo, ParesPartesEstimulantes pares)
		{
			if (calculo == null)
			{
				return DevolverMinimoDe(pares);
			}
			ParteQuePuedeEstimular estimulanteParte = calculo.estimulanteParte;
			if (estimulanteParte == ParteQuePuedeEstimular.None)
			{
				return DevolverMinimoDe(pares);
			}
			ParDePartesEstimulantes par;
			bool flag = pares.ContieneFlag(estimulanteParte, out par);
			if (pares.invertirFlags)
			{
				if (flag)
				{
					return DevolverMinimoDe(pares);
				}
				return Mathf.Clamp(pares.cualquieraConfig.puntajeParaCualquiera, 0f, 100f) / 100f * pares.modDePuntaje;
			}
			if (!flag)
			{
				return DevolverMinimoDe(pares);
			}
			return Mathf.Clamp(par.puntaje, 0f, 100f) / 100f * pares.modDePuntaje;
		}

		private static float PuntajeDeEstimulada(ICalculoDeInteracionEstimulante calculo, ParesPartesHumanas pares)
		{
			if (calculo == null)
			{
				return DevolverMinimoDe(pares);
			}
			InteracionEstimulanteBasica estimuloBasico = calculo.estimuloBasico;
			if (estimuloBasico == null)
			{
				return DevolverMinimoDe(pares);
			}
			for (int i = 0; i < estimuloBasico.partesDelCuerpoHumanoEstimuladas.Count; i++)
			{
				ParDePartesHumanas par;
				bool flag = pares.ContieneFlag(estimuloBasico.partesDelCuerpoHumanoEstimuladas[i], out par);
				if (pares.invertirFlags)
				{
					if (flag)
					{
						return DevolverMinimoDe(pares);
					}
					return Mathf.Clamp(pares.cualquieraConfig.puntajeParaCualquiera, 0f, 100f) / 100f * pares.modDePuntaje;
				}
				if (flag)
				{
					return Mathf.Clamp(par.puntaje, 0f, 100f) / 100f * pares.modDePuntaje;
				}
			}
			return DevolverMinimoDe(pares);
		}

		private static float PuntajeDeTipoDeCalculo(ICalculoDeEstimulo calculo, TipoDeCalculoYTipoDeCalculador par)
		{
			if (calculo == null)
			{
				return 0f;
			}
			int tipo = (int)calculo.tipo;
			if (!FlagsExt.HasFlag(enumValue: (int)((calculo.producidoPor != null) ? calculo.producidoPor.tipo : TipoDeCalculadorDeEstimulo.None), flags: (int)par.calculador))
			{
				return 0f;
			}
			if (!((int)par.calculo).HasFlag(tipo))
			{
				return 0f;
			}
			float num = 1f;
			num = calculo.tipo switch
			{
				TipoDeCalculoDeEstimulo.None => num * 0.1f, 
				TipoDeCalculoDeEstimulo.frame => num * 0.5f, 
				TipoDeCalculoDeEstimulo.sesionComienza => num * 0.95f, 
				TipoDeCalculoDeEstimulo.sesionEnCurso => num * 0.75f, 
				TipoDeCalculoDeEstimulo.sesionTermina => num * 1f, 
				_ => throw new ArgumentOutOfRangeException(calculo.tipo.ToString()), 
			};
			if (calculo.producidoPor != null)
			{
				num = calculo.producidoPor.tipo switch
				{
					TipoDeCalculadorDeEstimulo.None => num * 0.1f, 
					TipoDeCalculadorDeEstimulo.frame => num * 0.6f, 
					TipoDeCalculadorDeEstimulo.sesionEspecifica => num * 0.9f, 
					TipoDeCalculadorDeEstimulo.sesionEspecificaDe => num * 1f, 
					TipoDeCalculadorDeEstimulo.sesionGeneral => num * 0.7f, 
					TipoDeCalculadorDeEstimulo.sesionGeneralDe => num * 0.8f, 
					TipoDeCalculadorDeEstimulo.sesionGeneralDeTipoDeCualquierEmocion => num * 0.65f, 
					_ => throw new ArgumentOutOfRangeException(calculo.producidoPor.tipo.ToString()), 
				};
			}
			return num;
		}

		private static float DevolverMinimoDe<T_Par, T_Flag>(BaseParesInt<T_Par, T_Flag> pares) where T_Par : BaseParInt<T_Flag>
		{
			if (pares.cualquieraConfig.cualquieraFlag)
			{
				return Mathf.Clamp(pares.cualquieraConfig.puntajeParaCualquiera, 0f, 100f) / 100f * pares.modDePuntaje;
			}
			return 0f;
		}
	}
}
