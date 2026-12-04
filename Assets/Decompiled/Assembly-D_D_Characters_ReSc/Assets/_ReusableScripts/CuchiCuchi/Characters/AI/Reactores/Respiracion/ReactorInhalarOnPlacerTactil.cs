using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Respiracion
{
	public class ReactorInhalarOnPlacerTactil : ReactorRespiracionBase<ICalculoDeEstimuloTactil>
	{
		[Serializable]
		public class Config
		{
			public LerpMinToMaxItem severidadVsFreq = new LerpMinToMaxItem
			{
				valueToMin = 0.333f,
				valueToMax = 1f,
				min = 1f,
				max = 3f,
				outPower = 1f,
				inPower = 3f
			};

			public LerpMinToMaxItem severidadVsVel = new LerpMinToMaxItem
			{
				valueToMin = 0.333f,
				valueToMax = 1f,
				min = 1f,
				max = 30f,
				outPower = 1f,
				inPower = 3f
			};
		}

		public Config config = new Config();

		[SerializeField]
		private ModificadorDeFloat m_freqMod;

		[SerializeField]
		private ModificadorDeFloat m_VelMod;

		private UmbralBasico.Estado m_currentStado;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.probabilidadPorSegundo = 5f;
			baseConfig.coolDownGeneral = 10f;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_freqMod = m_RespiracionEngine.demandaDeOxigenoModificableNext.ObtenerModificadorNotNull(this);
			m_VelMod = m_RespiracionEngine.velocidadDeCambioDeFrecuenciaModificableNext.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_freqMod.TryRemoverDeOwner();
			m_VelMod.TryRemoverDeOwner();
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer && m_RespiracionEngine.capacidad < 0.2f)
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(calculo, out m_currentStado);
				if (m_currentStado.severidadConPost >= config.severidadVsFreq.valueToMin)
				{
					return true;
				}
				return false;
			}
			return false;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return Mathf.Lerp(1f, 0.2f, Severidad()) * ModDeCoolDownPorResponsividad(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor));
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return Mathf.Lerp(1f, 2f, Severidad()) * ModDeProbPorResponsividad(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor));
		}

		private float Severidad()
		{
			return m_currentStado.severidadConPost.OutPow(config.severidadVsFreq.inPower).InPow(config.severidadVsFreq.outPower);
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloTactil calculo)
		{
			float severidadConPost = m_currentStado.severidadConPost;
			float valor = config.severidadVsFreq.Lerp(severidadConPost);
			float valor2 = config.severidadVsVel.Lerp(severidadConPost);
			m_freqMod.valor.valor = valor;
			m_VelMod.valor.valor = valor2;
			m_RespiracionEngine.ForzarLlenado();
			return true;
		}

		private float ModDeCoolDownPorResponsividad(ParteDelCuerpoHumano estimulada)
		{
			float num = 1f;
			HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.responcibidad);
			switch (traitScore)
			{
			case HumanTraitScore.alto:
				num *= 0.83f;
				break;
			case HumanTraitScore.muyAlto:
				num *= 0.7f;
				break;
			case HumanTraitScore.bajo:
				num *= 1.2f;
				break;
			case HumanTraitScore.muyBajo:
				num *= 1.4f;
				break;
			default:
				throw new ArgumentOutOfRangeException(traitScore.ToString());
			case HumanTraitScore.normal:
				break;
			}
			HumanTraitScore traitScore2 = m_Personalidad.GetTraitScore(GetTrait(estimulada));
			switch (traitScore2)
			{
			case HumanTraitScore.alto:
				num *= 0.83f;
				break;
			case HumanTraitScore.muyAlto:
				num *= 0.7f;
				break;
			case HumanTraitScore.bajo:
				num *= 1.2f;
				break;
			case HumanTraitScore.muyBajo:
				num *= 1.4f;
				break;
			default:
				throw new ArgumentOutOfRangeException(traitScore2.ToString());
			case HumanTraitScore.normal:
				break;
			}
			return num;
		}

		private float ModDeProbPorResponsividad(ParteDelCuerpoHumano estimulada)
		{
			return 1f / ModDeCoolDownPorResponsividad(estimulada);
		}

		private TraitHumano GetTrait(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
				return TraitHumano.responcibidadPublica;
			default:
				return TraitHumano.responcibidadPrivada;
			}
		}
	}
}
