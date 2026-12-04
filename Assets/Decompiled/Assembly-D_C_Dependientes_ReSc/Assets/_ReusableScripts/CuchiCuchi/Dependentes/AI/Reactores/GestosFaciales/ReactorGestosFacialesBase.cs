using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.GestosFaciales
{
	public abstract class ReactorGestosFacialesBase<TCalculo> : ReactorACalculoDeEstimuloConParaReactor<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		[Serializable]
		public class Config
		{
			public float duration = 2f;

			public float durationRandom = 0.5f;
		}

		public Config config = new Config();

		public DependenciasGestosFaciales dependencias = new DependenciasGestosFaciales();

		public float weightPorMuecas
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.muecas);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.9f, 
					HumanTraitScore.alto => 0.95f, 
					HumanTraitScore.muyAlto => 1f, 
					HumanTraitScore.bajo => 0.85f, 
					HumanTraitScore.muyBajo => 0.8f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float duracionModPorExpresividad
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.expresividad);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.5f, 
					HumanTraitScore.muyAlto => 2f, 
					HumanTraitScore.bajo => 0.66666f, 
					HumanTraitScore.muyBajo => 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			dependencias.Init(this);
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.probabilidadPorSegundo = 100f;
		}

		protected void WeightPorPartes(ICalculoDeEstimulo calculo, ref float w)
		{
			float num = 1f;
			ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante = calculo as ICalculoDeInteracionEstimulante;
			ICalculoDeEstimuloDeParteEstimulante calculoDeEstimuloDeParteEstimulante = calculo as ICalculoDeEstimuloDeParteEstimulante;
			if (calculoDeInteracionEstimulante != null && calculoDeInteracionEstimulante.estimuloBasico != null)
			{
				switch (ReactorSegundario.PartePrincipalEstimulada(calculoDeInteracionEstimulante, usarInvertido: false))
				{
				case ParteDelCuerpoHumano.globosOculares:
				case ParteDelCuerpoHumano.labiosVaginales:
				case ParteDelCuerpoHumano.clitoris:
				case ParteDelCuerpoHumano.pene:
				case ParteDelCuerpoHumano.testiculos:
					num *= 1.25f;
					break;
				case ParteDelCuerpoHumano.pezones:
				case ParteDelCuerpoHumano.perineo:
				case ParteDelCuerpoHumano.ano:
					num *= 1.2f;
					break;
				case ParteDelCuerpoHumano.bocaInterno:
				case ParteDelCuerpoHumano.vag:
				case ParteDelCuerpoHumano.lengua:
					num *= 1.15f;
					break;
				case ParteDelCuerpoHumano.senos:
				case ParteDelCuerpoHumano.coxis:
				case ParteDelCuerpoHumano.nalgas:
				case ParteDelCuerpoHumano.vientreBajo:
					num *= 1.1f;
					break;
				case ParteDelCuerpoHumano.labios:
				case ParteDelCuerpoHumano.ojos:
				case ParteDelCuerpoHumano.axilas:
				case ParteDelCuerpoHumano.vientre:
				case ParteDelCuerpoHumano.hombligo:
				case ParteDelCuerpoHumano.piernas:
					num *= 1.05f;
					break;
				}
			}
			if (calculoDeEstimuloDeParteEstimulante != null)
			{
				switch (calculoDeEstimuloDeParteEstimulante.estimulanteParte)
				{
				case ParteQuePuedeEstimular.pene:
				case ParteQuePuedeEstimular.propSexToy:
					num *= 1.1f;
					break;
				case ParteQuePuedeEstimular.lengua:
				case ParteQuePuedeEstimular.boca:
					num *= 1.05f;
					break;
				}
			}
			w = w.OutPow(num);
		}

		protected float WeightPorEmocion(ICalculoDeEstimulo calculo)
		{
			float t = Mathf.Lerp(0.5f, 1f, calculo.emocion.value.mod);
			float b = weightPorMuecas;
			return Mathf.Lerp(0.5f, b, t);
		}

		protected void Parcer(ICalculoDeEstimulo calculo, ReaccionHumana reaccionEnum, List<ControlladorDeGestosFacialesEmocionales.TipoDeExpresion> tiposResult, List<float> modsResult)
		{
			switch (reaccionEnum)
			{
			case ReaccionHumana.desHielo:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo);
				modsResult.Add(0.3333f);
				break;
			case ReaccionHumana.miedo:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo);
				modsResult.Add(1f);
				break;
			case ReaccionHumana.decepcion:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor);
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia);
				modsResult.Add(0.1f);
				modsResult.Add(0.1f);
				break;
			case ReaccionHumana.concentToHero:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria);
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
				modsResult.Add(0.2f);
				modsResult.Add(0.1f);
				break;
			case ReaccionHumana.dolor:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor);
				modsResult.Add(1f);
				break;
			case ReaccionHumana.rabia:
				if (dependencias.consentForzado.EsCorrupted(calculo))
				{
					tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia);
					tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo);
					tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor);
					modsResult.Add(0.3333f);
					modsResult.Add(0.3333f);
					modsResult.Add(0.3333f);
				}
				else
				{
					tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia);
					modsResult.Add(1f);
				}
				break;
			case ReaccionHumana.placer:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
				modsResult.Add(1f);
				break;
			case ReaccionHumana.arousal:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria);
				modsResult.Add(0.35f);
				modsResult.Add(0.15f);
				break;
			case ReaccionHumana.alegria:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria);
				modsResult.Add(1f);
				break;
			case ReaccionHumana.felicidad:
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria);
				modsResult.Add(0.4f);
				tiposResult.Add(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
				modsResult.Add(0.1f);
				break;
			default:
				throw new ArgumentOutOfRangeException(reaccionEnum.ToString());
			case ReaccionHumana.asombro:
			case ReaccionHumana.asco:
			case ReaccionHumana.tristeza:
			case ReaccionHumana.alivio:
			case ReaccionHumana.aburrimiento:
				break;
			}
		}
	}
}
