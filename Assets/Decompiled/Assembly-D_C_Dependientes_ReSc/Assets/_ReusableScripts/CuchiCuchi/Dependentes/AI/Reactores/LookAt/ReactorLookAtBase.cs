using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.LookAt
{
	public abstract class ReactorLookAtBase<TCalculo> : ReactorACalculoDeEstimulo<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		private bool m_lastIsMirarPosicion;

		private LookAtControllerV2.LookAtType m_lastEvadeType;

		private LookAtControllerV2.LookAtType m_lastEvadeTypeOjos;

		public DependenciasReactorLookAtBase dependencias = new DependenciasReactorLookAtBase();

		public ConfigReactorLookAtBase config = new ConfigReactorLookAtBase();

		private CoolDown m_CambiarDeMirarPosicionAProductorCoolDown;

		private CoolDown m_evadeCoolDown;

		private CoolDown m_evadeCoolDownOjos;

		public float verPosicionWeightOjos
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.fijacion);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.98f, 
					HumanTraitScore.alto => 0.99f, 
					HumanTraitScore.muyAlto => 1f, 
					HumanTraitScore.bajo => 0.95f, 
					HumanTraitScore.muyBajo => 0.9f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float verPosicionWeight
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.fijacion);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.8f, 
					HumanTraitScore.alto => 0.9f, 
					HumanTraitScore.muyAlto => 1f, 
					HumanTraitScore.bajo => 0.75f, 
					HumanTraitScore.muyBajo => 0.7f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float chanceDeVerPosicionDelEstimulo
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.curiosidad);
				return traitScore switch
				{
					HumanTraitScore.normal => 35f * config.chancesMods.lookAtEstimulePosition, 
					HumanTraitScore.alto => 65f * config.chancesMods.lookAtEstimulePosition, 
					HumanTraitScore.muyAlto => 85f * config.chancesMods.lookAtEstimulePosition, 
					HumanTraitScore.bajo => 25f * config.chancesMods.lookAtEstimulePosition, 
					HumanTraitScore.muyBajo => 15f * config.chancesMods.lookAtEstimulePosition, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float verProductornWeightOjos
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.fijacion);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.98f, 
					HumanTraitScore.alto => 0.99f, 
					HumanTraitScore.muyAlto => 1f, 
					HumanTraitScore.bajo => 0.97f, 
					HumanTraitScore.muyBajo => 0.96f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float verProductornWeight
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.fijacion);
				return traitScore switch
				{
					HumanTraitScore.normal => 0.95f, 
					HumanTraitScore.alto => 0.975f, 
					HumanTraitScore.muyAlto => 1f, 
					HumanTraitScore.bajo => 0.9f, 
					HumanTraitScore.muyBajo => 0.8f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float chanceDeEvadirMirada => MathfExtension.LerpConMedio(2f * config.chancesMods.chanceToEvade, 10f * config.chancesMods.chanceToEvade, 30f * config.chancesMods.chanceToEvade, dependencias.personalidad.timidez);

		public float duracionSegunTrait
		{
			get
			{
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.abstraccion);
				return traitScore switch
				{
					HumanTraitScore.normal => 3f * baseConfig.coolDownGeneral, 
					HumanTraitScore.alto => 2f * baseConfig.coolDownGeneral, 
					HumanTraitScore.muyAlto => 1f * baseConfig.coolDownGeneral, 
					HumanTraitScore.bajo => 4f * baseConfig.coolDownGeneral, 
					HumanTraitScore.muyBajo => 5f * baseConfig.coolDownGeneral, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float coolDownModDadaOjos
		{
			get
			{
				float num = 1f;
				HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.abstraccion);
				num = traitScore switch
				{
					HumanTraitScore.normal => num * 1f, 
					HumanTraitScore.alto => num * 1.5f, 
					HumanTraitScore.muyAlto => num * 2f, 
					HumanTraitScore.bajo => num * (2f / 3f), 
					HumanTraitScore.muyBajo => num * 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
				HumanTraitScore traitScore2 = dependencias.personalidad.GetTraitScore(TraitHumano.curiosidad);
				return traitScore2 switch
				{
					HumanTraitScore.normal => num * 1f, 
					HumanTraitScore.alto => num * (2f / 3f), 
					HumanTraitScore.muyAlto => num * 0.5f, 
					HumanTraitScore.bajo => num * 1.5f, 
					HumanTraitScore.muyBajo => num * 2f, 
					_ => throw new ArgumentOutOfRangeException(traitScore2.ToString()), 
				};
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_evadeCoolDown = new CoolDown(config.coolDownTimes.evade);
			m_evadeCoolDownOjos = new CoolDown(config.coolDownTimes.evade * 0.333f);
			m_CambiarDeMirarPosicionAProductorCoolDown = new CoolDown(baseConfig.coolDownGeneral * 2f);
			dependencias.Init(this);
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.unIntentoDeReaccionPorFrame = true;
			baseConfig.coolDownGeneral = 2f;
			baseConfig.probabilidadPorSegundo = 100f;
			config.coolDownTimes.evade = baseConfig.coolDownGeneral * 4f;
		}

		protected float ObtenerLookAtMod(ICalculoDeEstimulo calculo)
		{
			float num = 1f;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.dolor:
				num *= 0.666f;
				break;
			case ReaccionHumana.rabia:
			case ReaccionHumana.miedo:
				num *= 1f;
				break;
			case ReaccionHumana.placer:
				num *= 0.333f;
				break;
			}
			HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.responcibidad);
			return traitScore switch
			{
				HumanTraitScore.normal => num, 
				HumanTraitScore.alto => num * 1.05f, 
				HumanTraitScore.muyAlto => num * 1.1f, 
				HumanTraitScore.bajo => num * 0.95f, 
				HumanTraitScore.muyBajo => num * 0.9f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		protected bool PuedeMirarPosicionSegunCharacter(ICalculoDeEstimulo calculo, LookAtControllerV2 controller, Transform TransformParaObservarCharacter, Vector3 posicionDelEstimulo)
		{
			if (TransformParaObservarCharacter == null)
			{
				return true;
			}
			Vector3 postUpdateCenterPosition = controller.lookAtOjos.postUpdateCenterPosition;
			Vector3 vector = posicionDelEstimulo - postUpdateCenterPosition;
			Vector3 vector2 = TransformParaObservarCharacter.position - postUpdateCenterPosition;
			bool flag = vector.magnitude < vector2.magnitude * 2f;
			if (flag && Vector3.Distance(postUpdateCenterPosition, posicionDelEstimulo) < dependencias.character.escala * 0.2f)
			{
				flag = false;
			}
			return flag;
		}

		protected bool PuedeMirarPosicion(ICalculoDeEstimulo calculo)
		{
			if (calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante && calculoDeInteracionEstimulante.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.visual && calculoDeInteracionEstimulante.estimuloBasico.tipo == DireccionDeEstimulo.recibida)
			{
				return false;
			}
			return true;
		}

		protected bool PuedeMirarPosicionSegunVelocidad(ICalculoDeEstimulo calculo, float maxVel = 1.2f)
		{
			if (!(calculo is ICalculoDeEstimuloTactil calculoDeEstimuloTactil))
			{
				return true;
			}
			float velocidadRelativaEmuladaMaxima = calculoDeEstimuloTactil.estimulo.velocidadRelativaEmuladaMaxima;
			bool result = !(Mathf.InverseLerp(maxVel * 0.666f, maxVel, velocidadRelativaEmuladaMaxima).InPow(5f) * 100f).ProcPorcentaje();
			if (debugLog)
			{
				MonoBehaviour.print("-vel : " + velocidadRelativaEmuladaMaxima + " r: " + result);
			}
			return result;
		}

		protected bool ExisteCambioDeTipoDeMirar(bool esMirarPosicion)
		{
			return esMirarPosicion != m_lastIsMirarPosicion;
		}

		protected void ResetCambioDeTipoDeMirarEnCoolDown()
		{
			m_CambiarDeMirarPosicionAProductorCoolDown.Reset();
		}

		protected bool CambioDeTipoDeMirarEnCoolDown(bool esMirarPosicion, bool puedeCambiar, ICalculoDeEstimulo calculo, float severidadMod)
		{
			if (!puedeCambiar)
			{
				return false;
			}
			if (esMirarPosicion == m_lastIsMirarPosicion)
			{
				return false;
			}
			if (m_CambiarDeMirarPosicionAProductorCoolDown.IsOn(config.coolDownTimes.cambioDeMiradaMod * severidadMod))
			{
				return true;
			}
			m_CambiarDeMirarPosicionAProductorCoolDown.ApplyRandomMod(0.75f);
			m_lastIsMirarPosicion = esMirarPosicion;
			return false;
		}

		protected void ObtenerTipoDeLookAt(ICalculoDeEstimulo calculo, out LookAtControllerV2.LookAtType head, out LookAtControllerV2.LookAtType ojos, float severidadMod)
		{
			float num = 1f;
			float num2 = 1f;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.concentToHero:
				num *= 1.2f;
				num2 *= 1.44f;
				break;
			case ReaccionHumana.dolor:
				num *= 0.85f;
				num2 *= 0.7225f;
				break;
			case ReaccionHumana.miedo:
				num *= 0.25f;
				num2 *= 1.5f;
				break;
			case ReaccionHumana.rabia:
				num *= 0.33f;
				num2 = ((!dependencias.consentForzado.EsCorrupted(calculo)) ? (num2 * 0.10890001f) : (num2 * 3f));
				break;
			case ReaccionHumana.placer:
				num *= 1.25f;
				num2 *= 1.5625f;
				break;
			case ReaccionHumana.arousal:
				num *= 1.31f;
				num2 *= 1.7160999f;
				break;
			}
			float num3 = Mathf.Lerp(0.25f, 1.5f, Mathf.InverseLerp(2f, 0f, Mathf.Min(num2, num)));
			num3 *= Mathf.Max(0.001f, severidadMod.OutPow(2f));
			num *= Mathf.Lerp(1f, 3f, severidadMod);
			num2 *= Mathf.Lerp(1f, 3f, severidadMod);
			if (calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante)
			{
				if (calculoDeInteracionEstimulante.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.visual)
				{
					if (!calculo.emocion.reaccion.EsPositiva())
					{
						if (calculoDeInteracionEstimulante.estimuloBasico.tipo == DireccionDeEstimulo.dada)
						{
							num *= Mathf.Lerp(40f, 10f, severidadMod);
							num2 *= Mathf.Lerp(40f, 10f, severidadMod);
							if (m_lastEvadeType == LookAtControllerV2.LookAtType.fijamente)
							{
								num3 *= Mathf.Lerp(0f, 0.25f, severidadMod);
							}
						}
						else if (calculoDeInteracionEstimulante.estimuloBasico.tipo == DireccionDeEstimulo.recibida)
						{
							num *= Mathf.Lerp(0.2f, 0.1f, severidadMod);
							num2 *= Mathf.Lerp(0.2f, 0.1f, severidadMod);
						}
					}
					else if (calculoDeInteracionEstimulante.estimuloBasico.tipo == DireccionDeEstimulo.dada)
					{
						num *= Mathf.Lerp(0.55f, 0.1f, severidadMod);
						num2 *= Mathf.Lerp(0.55f, 0.1f, severidadMod);
					}
					else if (calculoDeInteracionEstimulante.estimuloBasico.tipo == DireccionDeEstimulo.recibida)
					{
						num *= Mathf.Lerp(5f, 1.1f, severidadMod);
						num2 *= Mathf.Lerp(5f, 1.1f, severidadMod);
					}
				}
				if (calculoDeInteracionEstimulante.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.tactil && calculoDeInteracionEstimulante.estimuloBasico.ContineParte(ParteDelCuerpoHumano.globosOculares))
				{
					num3 = 0f;
					num = 100f;
				}
			}
			if (m_evadeCoolDown.IsOn(num3))
			{
				head = m_lastEvadeType;
			}
			else
			{
				m_evadeCoolDown.Apply();
				if (chanceDeEvadirMirada.ProcPorcentaje(num))
				{
					head = (m_lastEvadeType = ObtenerEvadeType(dependencias.controller));
				}
				else
				{
					head = (m_lastEvadeType = LookAtControllerV2.LookAtType.fijamente);
				}
			}
			num3 *= 0.666f;
			if (m_evadeCoolDownOjos.IsOn(num3))
			{
				ojos = m_lastEvadeTypeOjos;
				return;
			}
			m_evadeCoolDownOjos.Apply();
			if (chanceDeEvadirMirada.ProcPorcentaje(num2))
			{
				ojos = (m_lastEvadeTypeOjos = ObtenerTipoDeLookAtOjos(head));
			}
			else
			{
				ojos = (m_lastEvadeTypeOjos = LookAtControllerV2.LookAtType.fijamente);
			}
		}

		protected LookAtControllerV2.LookAtType ObtenerTipoDeLookAtOjos(LookAtControllerV2.LookAtType headlookType)
		{
			switch (headlookType)
			{
			case LookAtControllerV2.LookAtType.fijamente:
			case LookAtControllerV2.LookAtType.evadirUp:
				return ObtenerEvadeType(dependencias.controller, soloCerca: true);
			case LookAtControllerV2.LookAtType.evadirCercaL:
			case LookAtControllerV2.LookAtType.evadirL:
				return LookAtControllerV2.LookAtType.evadirCercaL;
			case LookAtControllerV2.LookAtType.evadirCercaR:
			case LookAtControllerV2.LookAtType.evadirR:
				return LookAtControllerV2.LookAtType.evadirCercaR;
			default:
				throw new ArgumentOutOfRangeException(headlookType.ToString());
			}
		}

		private static LookAtControllerV2.LookAtType ObtenerEvadeType(LookAtControllerV2 controller, bool soloCerca = false)
		{
			float anguloHorizontal = controller.lookAt.estadisticasHaciaTarget.anguloHorizontal;
			bool flag = anguloHorizontal >= 0f;
			float num = Mathf.Abs(anguloHorizontal);
			if (num > 60f)
			{
				flag = !flag;
				soloCerca = true;
			}
			bool flag2 = num > 20f;
			if (flag)
			{
				if (flag2 && !soloCerca)
				{
					return LookAtControllerV2.LookAtType.evadirR;
				}
				return LookAtControllerV2.LookAtType.evadirCercaR;
			}
			if (flag2 && !soloCerca)
			{
				return LookAtControllerV2.LookAtType.evadirL;
			}
			return LookAtControllerV2.LookAtType.evadirCercaL;
		}
	}
}
