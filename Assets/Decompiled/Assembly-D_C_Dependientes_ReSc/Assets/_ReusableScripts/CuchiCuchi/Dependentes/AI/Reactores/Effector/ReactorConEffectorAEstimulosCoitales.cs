using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.Effector
{
	public sealed class ReactorConEffectorAEstimulosCoitales : ReactorConEffector<ICalculoDeEstimuloCoitalHole>
	{
		public float prioridadParaControlladorMod = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastSeveridad;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastOffsetMod;

		private ConsentCorrupted m_ConsentForzado;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloCoitalHole calculo)
		{
			if (calculo.estimulo.normalDefinida && !m_IFemaleCharacterIdleable.enAutoInteraccionCoital && PuedeReaccinarPorOxigeno(TipoDeOxigeno.cansamiento))
			{
				return PuedeReaccionPorManipulacion();
			}
			return false;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			EffectorsController effectorsController = dependencias.effectorsController;
			ParteDelCuerpoHumano parteDelCuerpoHumano = ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			EffectorsController.Tipo a;
			EffectorsController.Tipo? b;
			switch (parteDelCuerpoHumano)
			{
			case ParteDelCuerpoHumano.bocaInterno:
				a = EffectorsController.Tipo.leftShoulder;
				b = EffectorsController.Tipo.rightShoulder;
				break;
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
				a = EffectorsController.Tipo.leftThigh;
				b = EffectorsController.Tipo.rightThigh;
				break;
			default:
				if (debugLogEffector)
				{
					MonoBehaviour.print("- reactor de estimulos coitales no puede reaccionar a parte principal " + parteDelCuerpoHumano.ToString() + ". n oes una parte 'penetrable'.");
				}
				return false;
			}
			if (ReactorConEffector<ICalculoDeEstimuloCoitalHole>.TiposEstanAtados(ref a, ref b, dependencias.interactionEffectorController, out var aCambiado, out var bCambiado, debugLogEffector))
			{
				return false;
			}
			if (ReactorConEffector<ICalculoDeEstimuloCoitalHole>.TiposEstanEnCoolDown(ref a, ref b, coolDownPorTipo, debugLogEffector))
			{
				return false;
			}
			int prioridad = ReactorSegundario.PrioridadParcer(calculo, prioridadParaControlladorMod);
			if (!ReactorConEffector<ICalculoDeEstimuloCoitalHole>.ControlladorEstaLibre(ref a, ref b, prioridad, dependencias.effectorsController, inclusive: false, debugLogEffector))
			{
				return false;
			}
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
			m_lastSeveridad = estado.severidadConPost;
			m_lastOffsetMod = estado.offsetMod;
			float num = ObtenerDistanciaDeEffector(m_lastSeveridad, m_lastOffsetMod);
			num *= modDeDistancia;
			num *= ObtenerModDistanciaSegunEstimulante(calculo);
			num *= dependencias.character.escala;
			num *= ObtenerDistanciaModPorOxigeno(TipoDeOxigeno.cansamiento);
			if (aCambiado || (b.HasValue && bCambiado))
			{
				num *= 0.75f;
			}
			num *= ModDeDistanciaPorInteracionEjecutandose();
			Vector3 normalized = ObtenerNormalDelEstimulo(calculo.estimulo, a, b, corregirUpPlane: true, corregirRightPlane: false, 1f, 1f).normalized;
			normalized = TorcerNormalAleatoriamente(normalized);
			if (effectorConfig.invertirNormales)
			{
				normalized *= -1f;
			}
			AnimationCurve curve = Singleton<CollecionDeCurvasParaEmocionesReacciones>.instance.ObtenerCurva(calculo.emocion.reaccion);
			float num2 = ObtenerTiempoDeEffector(m_lastSeveridad, m_lastOffsetMod);
			num2 *= modDeDuracion;
			num2 *= ObtenerDuracionModPorOxigeno(TipoDeOxigeno.cansamiento);
			num *= 1.1f;
			num2 *= 0.9f;
			num *= ModDeDistanciaPorResponsividad();
			num2 *= ModDeDuracionPorResponsividad();
			num *= ModDeDistanciaPorResponsividadCoital(calculo);
			num2 *= ModDeDuracionPorResponsividadCoital(calculo);
			num *= ((parteDelCuerpoHumano == ParteDelCuerpoHumano.ano) ? 1.05f : 1f);
			num2 *= ((parteDelCuerpoHumano == ParteDelCuerpoHumano.ano) ? 1.15f : 1f);
			if (calculo.emocion.reaccion == ReaccionHumana.rabia && m_ConsentForzado.EsCorrupted(calculo))
			{
				num *= 0.05f;
			}
			if (debugDraw)
			{
				dependencias.effectorsController.ObtenerBoneDeTipo(a);
				if (b.HasValue)
				{
					dependencias.effectorsController.ObtenerBoneDeTipo(b.Value);
				}
			}
			bool num3 = effectorsController.TryMove(a, normalized.normalized * num, num2, prioridad, curve, b);
			if (num3)
			{
				coolDownPorTipo.Apply(a);
				if (b.HasValue)
				{
					coolDownPorTipo.Apply(b.Value);
				}
			}
			return num3;
		}

		private Vector3 TorcerNormalAleatoriamente(Vector3 normal)
		{
			Vector3 normalized = UnityEngine.Random.insideUnitSphere.normalized;
			if (Vector3.Dot(normal, normalized) < 0f)
			{
				normalized *= -1f;
			}
			return (normal * 4f + normalized).normalized;
		}

		private float ModDeDistanciaPorResponsividadCoital(ICalculoDeEstimuloCoitalHole calculo)
		{
			TraitHumano trait = GetTrait(ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false));
			HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(trait);
			return traitScore switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 1.05f, 
				HumanTraitScore.muyAlto => 1.1f, 
				HumanTraitScore.bajo => 0.8f, 
				HumanTraitScore.muyBajo => 0.6f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		private float ModDeDuracionPorResponsividadCoital(ICalculoDeEstimuloCoitalHole calculo)
		{
			TraitHumano trait = GetTrait(ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false));
			HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(trait);
			return traitScore switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 1.05f, 
				HumanTraitScore.muyAlto => 1.1f, 
				HumanTraitScore.bajo => 0.95f, 
				HumanTraitScore.muyBajo => 0.9f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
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
