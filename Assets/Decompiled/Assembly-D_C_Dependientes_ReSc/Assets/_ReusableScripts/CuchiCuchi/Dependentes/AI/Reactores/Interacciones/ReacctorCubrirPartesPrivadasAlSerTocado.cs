using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public sealed class ReacctorCubrirPartesPrivadasAlSerTocado : ReacctorDeInteraccionesPartesPrivadasConRopa<ICalculoDeEstimuloTactil>
	{
		[ReadOnlyUI]
		[SerializeField]
		private float m_currentPersonalidadWeight;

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

		protected override float ModDeRequerimientoPorVestidura(int cantidadDePiezasCubriendo)
		{
			return 1f + 0.05f * (float)cantidadDePiezasCubriendo;
		}

		protected override float ModDePudorPorVestidura(int cantidadDePiezasCubriendo)
		{
			float num = 1f;
			num += 0.05f * (float)cantidadDePiezasCubriendo;
			return 1f / num;
		}

		protected override void OnCalculoEnEnPartePrivada(ICalculoDeEstimuloTactil calculo)
		{
			base.OnCalculoEnEnPartePrivada(calculo);
			m_currentPersonalidadWeight = base.personalidadWeight;
		}

		protected override bool IncluirNalgas(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.estimulanteParte == ParteQuePuedeEstimular.propSexToy)
			{
				TipoDeProp? tipoDeProp = calculo.estimulo.GetRealEstimulante?.GetComponentInParent<IPertenecibleDeCharacter>()?.inmediateOwner?.GetComponent<IDefinedProp>()?.tipo;
				if (tipoDeProp.HasValue && tipoDeProp.Value == TipoDeProp.jeringa)
				{
					return false;
				}
			}
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.9f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.3f;
		}

		protected override bool IncluirTetas(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.9f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.3f;
		}

		protected override bool IncluirVientre(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.95f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.35f;
		}

		protected override bool IncluirPezones(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.8f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.2f;
		}

		protected override bool IncluirAno(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.75f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.15f;
		}

		protected override bool IncluirVagina(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.8f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.2f;
		}

		protected override bool EstimuloEnPartesPrivadasEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.dolor:
			case ReaccionHumana.rabia:
			case ReaccionHumana.placer:
			case ReaccionHumana.miedo:
			case ReaccionHumana.decepcion:
				return true;
			default:
				return false;
			}
		}

		protected override float ObtenerModificadorDeCoolDown(Tipo tipo, ICalculoDeEstimuloTactil calculo)
		{
			float num;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.miedo:
				num = 0.5f;
				break;
			case ReaccionHumana.dolor:
				num = 3f;
				break;
			case ReaccionHumana.rabia:
				num = 1f;
				if (m_ConsentForzado.EsCorrupted(calculo))
				{
					num = 10f;
				}
				break;
			case ReaccionHumana.placer:
				num = 20f;
				break;
			case ReaccionHumana.decepcion:
				num = 5f;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			num *= base.pudorInvertMod * m_currentModDePudorPorVestiduraInvertido;
			return tipo switch
			{
				Tipo.nalgas => 2f * num, 
				Tipo.ano => 1f * num, 
				Tipo.vientre => 2f * num, 
				Tipo.vagina => 1f * num, 
				Tipo.tetas => 2f * num, 
				Tipo.pezones => 1f * num, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		protected override float ObtenerModificadorDeProbabilidad(Tipo tipo, ICalculoDeEstimuloTactil calculo)
		{
			float num;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.miedo:
				num = 2f;
				break;
			case ReaccionHumana.dolor:
				num = 1f / 6f;
				break;
			case ReaccionHumana.rabia:
				num = 1f;
				if (m_ConsentForzado.EsCorrupted(calculo))
				{
					num = 0.05f;
				}
				break;
			case ReaccionHumana.placer:
				num = 0.025f;
				break;
			case ReaccionHumana.decepcion:
				num = 0.1f;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			num *= base.pudorMod * m_currentModDePudorPorVestidura;
			return tipo switch
			{
				Tipo.nalgas => 0.5f * num, 
				Tipo.ano => 1f * num, 
				Tipo.vientre => 0.5f * num, 
				Tipo.vagina => 1f * num, 
				Tipo.tetas => 0.5f * num, 
				Tipo.pezones => 1f * num, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		protected override bool ReaccionarAEstimuloEnPartesPrivadas(ICalculoDeEstimuloTactil calculo)
		{
			float duracion = (baseConfig.coolDownGeneral * 3f * base.pudorMod).Random(0.5f);
			int prioridad = ReactorSegundario.PrioridadParcer(calculo);
			if (YaSeEstaTapando(m_Tipo, out var ejecutandose))
			{
				if (ejecutandose.Ejecutar(prioridad, duracion, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
				{
					return true;
				}
				return false;
			}
			if (!m_InteractionEffectorController.TryGetFreeNotLockedHand(out var handSide, out var _))
			{
				return false;
			}
			if (TryObtenerParaUsar(m_Tipo, handSide, out var interaccion) && interaccion != null && interaccion.Ejecutar(prioridad, duracion, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				return true;
			}
			return false;
		}
	}
}
