using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Respiracion
{
	public class ReactorInhalarOnPlacerCoital : ReactorRespiracionBase<ICalculoDeEstimuloCoitalHole>
	{
		[Serializable]
		public class Config
		{
			public LerpMinToMaxItem severidadVsFreq = new LerpMinToMaxItem
			{
				valueToMin = 0f,
				valueToMax = 1f,
				min = 1f,
				max = 2f,
				outPower = 1f,
				inPower = 1f
			};

			public LerpMinToMaxItem severidadVsVel = new LerpMinToMaxItem
			{
				valueToMin = 0f,
				valueToMax = 1f,
				min = 1f,
				max = 20f,
				outPower = 1f,
				inPower = 1f
			};
		}

		public Config config = new Config();

		[SerializeField]
		private ModificadorDeFloat m_freqMod;

		[SerializeField]
		private ModificadorDeFloat m_VelMod;

		private UmbralBasico.Estado m_currentStado;

		public bool flagParaRespiracionRapida;

		public float flagParaInhalacionRapidaFreq = 1f;

		public float flagParaInhalacionRapidaVel = 1f;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.probabilidadPorSegundo = 33f;
			baseConfig.coolDownGeneral = 5f;
			baseConfig.prioridad = Prioridad.muyAlta;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_freqMod = m_RespiracionEngine.demandaDeOxigenoModificableNext.ObtenerModificadorNotNull(this);
			m_VelMod = m_RespiracionEngine.velocidadDeCambioDeFrecuenciaModificableNext.ObtenerModificadorNotNull(this);
			m_RespiracionEngine.updated += M_RespiracionEngine_updated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			flagParaRespiracionRapida = false;
			flagParaInhalacionRapidaFreq = 1f;
			flagParaInhalacionRapidaVel = 1f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_freqMod.TryRemoverDeOwner();
			m_VelMod.TryRemoverDeOwner();
			m_RespiracionEngine.updated -= M_RespiracionEngine_updated;
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloCoitalHole calculo)
		{
			if (!flagParaRespiracionRapida && calculo.emocion.reaccion == ReaccionHumana.placer)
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

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return Mathf.Lerp(1f, 0.2f, Severidad()) * ModDeCoolDownPorResponsividad(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor));
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return Mathf.Lerp(1f, 2f, Severidad()) * ModDeProbPorResponsividad(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor));
		}

		private float Severidad()
		{
			return m_currentStado.severidadConPost.OutPow(config.severidadVsFreq.inPower).InPow(config.severidadVsFreq.outPower);
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			float severidadConPost = m_currentStado.severidadConPost;
			float num = config.severidadVsFreq.Lerp(severidadConPost);
			if (flagParaRespiracionRapida && num <= flagParaInhalacionRapidaFreq)
			{
				return false;
			}
			float num2 = config.severidadVsVel.Lerp(severidadConPost);
			flagParaRespiracionRapida = true;
			flagParaInhalacionRapidaFreq = num;
			flagParaInhalacionRapidaVel = num2;
			return true;
		}

		private void M_RespiracionEngine_updated(float deltaTime, RespiracionEngine sender)
		{
			if (base.isActiveAndEnabled && flagParaRespiracionRapida && sender.estado == TipoDeRespiracion.inhalacion)
			{
				m_freqMod.valor.valor = flagParaInhalacionRapidaFreq;
				m_VelMod.valor.valor = flagParaInhalacionRapidaVel;
				flagParaInhalacionRapidaFreq = 1f;
				flagParaInhalacionRapidaVel = 1f;
				flagParaRespiracionRapida = false;
			}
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
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.ano:
				return TraitHumano.responcibidadNoNatural;
			case ParteDelCuerpoHumano.vag:
				return TraitHumano.responcibidadNatural;
			default:
				throw new InvalidOperationException();
			}
		}
	}
}
