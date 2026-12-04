using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public sealed class ReacctorCubrirPartesPrivadasAlSerDesvestido : ReacctorDeInteraccionesPartesPrivadasConRopa<ICalculoDeEstimuloPorDesvestir>
	{
		[Header("Al Ser Desvestido Config")]
		[SerializeField]
		private bool m_desvestiduraParcialEsValida = true;

		[SerializeField]
		private bool m_desvestiduraCompletaEsValida = true;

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

		protected override void OnCalculoEnEnPartePrivada(ICalculoDeEstimuloPorDesvestir calculo)
		{
			base.OnCalculoEnEnPartePrivada(calculo);
			m_currentPersonalidadWeight = base.personalidadWeight;
		}

		protected override bool IncluirNalgas(ICalculoDeEstimuloPorDesvestir calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.6f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.2f;
		}

		protected override bool IncluirTetas(ICalculoDeEstimuloPorDesvestir calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.6f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.2f;
		}

		protected override bool IncluirVientre(ICalculoDeEstimuloPorDesvestir calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.75f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.25f;
		}

		protected override bool IncluirPezones(ICalculoDeEstimuloPorDesvestir calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.45f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.15f;
		}

		protected override bool IncluirAno(ICalculoDeEstimuloPorDesvestir calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.3f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.1f;
		}

		protected override bool IncluirVagina(ICalculoDeEstimuloPorDesvestir calculo)
		{
			if (calculo.emocion.reaccion == ReaccionHumana.placer)
			{
				return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.45f;
			}
			return m_currentPersonalidadWeight / m_currentModDeRequerimientoPorVestidura >= 0.15f;
		}

		protected override bool EstimuloEnPartesPrivadasEsValido(ICalculoDeEstimuloPorDesvestir calculo)
		{
			bool parcial = calculo.estimulo.parcial;
			if (parcial && !m_desvestiduraParcialEsValida)
			{
				return false;
			}
			if (!parcial && !m_desvestiduraCompletaEsValida)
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

		protected override float ObtenerModificadorDeCoolDown(Tipo tipo, ICalculoDeEstimuloPorDesvestir calculo)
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
					num = 3f;
				}
				break;
			case ReaccionHumana.placer:
				num = 20f;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			num *= base.pudorInvertMod * m_currentModDePudorPorVestiduraInvertido / 8f;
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

		protected override float ObtenerModificadorDeProbabilidad(Tipo tipo, ICalculoDeEstimuloPorDesvestir calculo)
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
					num = 1f / 3f;
				}
				break;
			case ReaccionHumana.placer:
				num = 0.025f;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			num *= base.pudorMod * m_currentModDePudorPorVestidura * 8f;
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

		protected override bool ReaccionarAEstimuloEnPartesPrivadas(ICalculoDeEstimuloPorDesvestir calculo)
		{
			float num = (baseConfig.coolDownGeneral * 10f * base.pudorMod).Random(0.5f);
			if (!calculo.estimulo.parcial)
			{
				num *= 5f;
			}
			int prioridad = ReactorSegundario.PrioridadParcer(calculo) / 2;
			if (YaSeEstaTapando(m_Tipo, out var ejecutandose))
			{
				if (ejecutandose.Ejecutar(prioridad, num, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
				{
					return true;
				}
				return false;
			}
			if (!m_InteractionEffectorController.TryGetFreeNotLockedHand(out var handSide, out var _))
			{
				return false;
			}
			if (TryObtenerParaUsar(m_Tipo, handSide, out var interaccion) && interaccion != null && interaccion.Ejecutar(prioridad, num, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				return true;
			}
			return false;
		}
	}
}
