using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.Effector
{
	public sealed class ReactorConEffectorAEstimulosTactiles : ReactorConEffector<ICalculoDeEstimuloTactil>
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

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.estimulo.normalDefinida && calculo.estimulo.normalGlobalDelEstimulo.sqrMagnitude > 0f && PuedeReaccinarPorOxigeno(TipoDeOxigeno.cansamiento))
			{
				return PuedeReaccionPorManipulacion();
			}
			return false;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloTactil calculo)
		{
			EffectorsControllerTipo tipo = ConvertirParteEnumEnEffectorType(ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false));
			ConvertirParteEnumEnEffectorTypeSide(out var a, out var b, tipo, calculo.estimulo.side);
			if (ReactorConEffector<ICalculoDeEstimuloTactil>.TiposEstanAtados(ref a, ref b, dependencias.interactionEffectorController, out var aCambiado, out var bCambiado, debugLogEffector))
			{
				return false;
			}
			if (ReactorConEffector<ICalculoDeEstimuloTactil>.TiposEstanEnCoolDown(ref a, ref b, coolDownPorTipo, debugLogEffector))
			{
				return false;
			}
			int prioridad = ReactorSegundario.PrioridadParcer(calculo, prioridadParaControlladorMod);
			if (!ReactorConEffector<ICalculoDeEstimuloTactil>.ControlladorEstaLibre(ref a, ref b, prioridad, dependencias.effectorsController, inclusive: false, debugLogEffector))
			{
				return false;
			}
			calculo.GetSingleEstado(out var estado);
			m_lastSeveridad = estado.severidadConPost;
			m_lastOffsetMod = estado.offsetMod;
			float num = ObtenerDistanciaDeEffector(m_lastSeveridad, m_lastOffsetMod);
			if (m_IFemaleCharacterIdleable.enAutoInteraccionCoital)
			{
				if (m_IFemaleCharacterIdleable.enAutoInteraccionCoitalHead && (a == EffectorsController.Tipo.leftShoulder || b == EffectorsController.Tipo.rightShoulder))
				{
					return false;
				}
				if (m_IFemaleCharacterIdleable.enAutoInteraccionCoitalHips && (a == EffectorsController.Tipo.leftThigh || b == EffectorsController.Tipo.rightThigh))
				{
					return false;
				}
				num *= 0.333f;
			}
			num *= modDeDistancia;
			num *= ObtenerModDistanciaSegunEstimulante(calculo);
			num *= ObtenerModDistanciaSegunEstimulo(calculo);
			num *= dependencias.character.escala;
			num *= ObtenerDistanciaModPorOxigeno(TipoDeOxigeno.cansamiento);
			if (aCambiado || (b.HasValue && bCambiado))
			{
				num *= 0.75f;
			}
			num *= ModDeDistanciaPorInteracionEjecutandose();
			Vector3 normalized = ObtenerNormalDelEstimulo(calculo.estimulo, a, b, corregirUpPlane: true, corregirRightPlane: false, 1f, 1f).normalized;
			if (effectorConfig.invertirNormales)
			{
				normalized *= -1f;
			}
			AnimationCurve curve = Singleton<CollecionDeCurvasParaEmocionesReacciones>.instance.ObtenerCurva(calculo.emocion.reaccion);
			float num2 = ObtenerTiempoDeEffector(m_lastSeveridad, m_lastOffsetMod);
			num2 *= modDeDuracion;
			num2 *= ObtenerDuracionModPorOxigeno(TipoDeOxigeno.cansamiento);
			num2 *= ObtenerModDuracionSegunEstimulo(calculo);
			num *= ModDeDistanciaPorResponsividad();
			num2 *= ModDeDuracionPorResponsividad();
			num *= ModDeDistanciaPorResponsividadTactil(calculo);
			num2 *= ModDeDuracionPorResponsividadTactil(calculo);
			if (calculo.emocion.reaccion == ReaccionHumana.rabia && m_ConsentForzado.EsCorrupted(calculo))
			{
				num *= 0.1f;
			}
			if (debugDraw)
			{
				dependencias.effectorsController.ObtenerBoneDeTipo(a);
				if (b.HasValue)
				{
					dependencias.effectorsController.ObtenerBoneDeTipo(b.Value);
				}
			}
			bool num3 = dependencias.effectorsController.TryMove(a, normalized.normalized * num, num2, prioridad, curve, b);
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

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		private float ModDeDistanciaPorResponsividadTactil(ICalculoDeEstimuloTactil calculo)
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

		private float ModDeDuracionPorResponsividadTactil(ICalculoDeEstimuloTactil calculo)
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

		private void ConvertirParteEnumEnEffectorTypeSide(out EffectorsController.Tipo a, out EffectorsController.Tipo? b, EffectorsControllerTipo tipo, Side side)
		{
			switch (tipo)
			{
			case EffectorsControllerTipo.shoulder:
				switch (side)
				{
				case Side.none:
				case Side.F:
				case Side.B:
					a = EffectorsController.Tipo.leftShoulder;
					b = EffectorsController.Tipo.rightShoulder;
					break;
				case Side.L:
					a = EffectorsController.Tipo.leftShoulder;
					b = null;
					break;
				case Side.R:
					a = EffectorsController.Tipo.rightShoulder;
					b = null;
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				break;
			case EffectorsControllerTipo.thigh:
				switch (side)
				{
				case Side.none:
				case Side.F:
				case Side.B:
					a = EffectorsController.Tipo.leftThigh;
					b = EffectorsController.Tipo.rightThigh;
					break;
				case Side.L:
					a = EffectorsController.Tipo.leftThigh;
					b = null;
					break;
				case Side.R:
					a = EffectorsController.Tipo.rightThigh;
					b = null;
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				break;
			case EffectorsControllerTipo.hand:
				switch (side)
				{
				case Side.none:
				case Side.F:
				case Side.B:
					a = EffectorsController.Tipo.leftHand;
					b = EffectorsController.Tipo.rightHand;
					break;
				case Side.L:
					a = EffectorsController.Tipo.leftHand;
					b = null;
					break;
				case Side.R:
					a = EffectorsController.Tipo.rightHand;
					b = null;
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				break;
			case EffectorsControllerTipo.foot:
				switch (side)
				{
				case Side.none:
				case Side.F:
				case Side.B:
					a = EffectorsController.Tipo.leftFoot;
					b = EffectorsController.Tipo.rightFoot;
					break;
				case Side.L:
					a = EffectorsController.Tipo.leftFoot;
					b = null;
					break;
				case Side.R:
					a = EffectorsController.Tipo.rightFoot;
					b = null;
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		private EffectorsControllerTipo ConvertirParteEnumEnEffectorType(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
				return EffectorsControllerTipo.shoulder;
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
				return EffectorsControllerTipo.shoulder;
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
				return EffectorsControllerTipo.hand;
			case ParteDelCuerpoHumano.nalgas:
				return EffectorsControllerTipo.thigh;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return EffectorsControllerTipo.thigh;
			case ParteDelCuerpoHumano.piernas:
				return EffectorsControllerTipo.thigh;
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
				return EffectorsControllerTipo.foot;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			bool num = calculo.estimuloBasico.ContineParte(ParteDelCuerpoHumano.globosOculares);
			float num2 = 1f;
			if (num)
			{
				num2 *= 0.001f;
			}
			return num2;
		}
	}
}
