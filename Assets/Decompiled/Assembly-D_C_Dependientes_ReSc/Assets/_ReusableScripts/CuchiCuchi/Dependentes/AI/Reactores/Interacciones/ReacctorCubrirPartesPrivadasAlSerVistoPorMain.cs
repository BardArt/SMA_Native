using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public sealed class ReacctorCubrirPartesPrivadasAlSerVistoPorMain : ReacctorDeInteraccionesPartesPrivadasConRopa<ICalculoDeEstimuloVisual>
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
			return 1f + 0.5f * (float)cantidadDePiezasCubriendo;
		}

		protected override float ModDePudorPorVestidura(int cantidadDePiezasCubriendo)
		{
			float num = 1f;
			num += 0.5f * (float)cantidadDePiezasCubriendo;
			return 1f / num;
		}

		protected override void OnCalculoEnEnPartePrivada(ICalculoDeEstimuloVisual calculo)
		{
			base.OnCalculoEnEnPartePrivada(calculo);
			m_currentPersonalidadWeight = base.personalidadWeight;
		}

		protected override bool IncluirNalgas(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.95f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.5f;
		}

		protected override bool IncluirTetas(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.95f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.5f;
		}

		protected override bool IncluirVientre(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.99f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.55f;
		}

		protected override bool IncluirPezones(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.95f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.35f;
		}

		protected override bool IncluirAno(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.9f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.3f;
		}

		protected override bool IncluirVagina(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.95f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.35f;
		}

		protected override bool EstimuloEnPartesPrivadasEsValido(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.sesionEnCurso)
			{
				return false;
			}
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			ReaccionHumana reaccion = calculo.emocion.reaccion;
			if (reaccion == ReaccionHumana.rabia || reaccion == ReaccionHumana.placer || reaccion == ReaccionHumana.miedo)
			{
				return true;
			}
			return false;
		}

		protected override float ObtenerModificadorDeCoolDown(Tipo tipo, ICalculoDeEstimuloVisual calculo)
		{
			float num;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.miedo:
				num = 0.5f;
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

		protected override float ObtenerModificadorDeProbabilidad(Tipo tipo, ICalculoDeEstimuloVisual calculo)
		{
			float num;
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.miedo:
				num = 2f;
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

		protected override bool ReaccionarAEstimuloEnPartesPrivadas(ICalculoDeEstimuloVisual calculo)
		{
			float duracion = (baseConfig.coolDownGeneral * 3f * base.pudorMod).Random(0.5f);
			int prioridad = ReactorSegundario.PrioridadParcer(calculo) / 2;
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
