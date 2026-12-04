using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Emociones
{
	public class ReactorCambioDeConsentPorSessionesEnd : ReactorACalculoDeEstimulo<ICalculoDeInteracionEstimulanteConEstado>
	{
		[SerializeField]
		private float m_disminucionPorRageMod = 1f;

		[SerializeField]
		private float m_aumentoPorPlacerMod = 1f;

		private ConsentNecesario m_ConsentNecesario;

		private ConsentToHero m_ConsentToHero;

		private Personalidad m_Personalidad;

		private ConsentPorInteraciones m_ConsentPorInteraciones;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ConsentToHero = this.GetComponentEnRoot<ConsentToHero>();
			if (m_ConsentToHero == null)
			{
				throw new ArgumentNullException("m_ConsentToHero", "m_ConsentToHero null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_ConsentPorInteraciones = this.GetComponentEnRoot<ConsentPorInteraciones>();
			if (m_ConsentPorInteraciones == null)
			{
				throw new ArgumentNullException("m_ConsentPorInteraciones", "m_ConsentPorInteraciones null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.sesionTermina)
			{
				return false;
			}
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			ReaccionHumana reaccion = calculo.emocion.reaccion;
			if (reaccion != ReaccionHumana.rabia && reaccion != ReaccionHumana.placer)
			{
				return false;
			}
			switch (calculo.estimuloBasico.tipoDeEstimulo)
			{
			default:
				return false;
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
			{
				if (calculo.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.visual && calculo.emocion.reaccion == ReaccionHumana.rabia)
				{
					return false;
				}
				if (!(calculo is ICalculoDeInteracionEstimulanteDeParteEstimulante calculo2))
				{
					return false;
				}
				m_ConsentNecesario.EsConsentidoMaximoConJerarquia(calculo2, out var offsetMod);
				if (offsetMod < 0.75f)
				{
					return false;
				}
				return true;
			}
			}
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			if (m_ConsentPorInteraciones.alMaximo || m_ConsentToHero.valueAtMax)
			{
				return false;
			}
			MapaDePersonalidad personalidad = m_Personalidad.currentPersonalidad.personalidad;
			if (personalidad == null)
			{
				return false;
			}
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
			if (estado.postModificador <= 0f)
			{
				return false;
			}
			float num = calculo.emocion.reaccion switch
			{
				ReaccionHumana.rabia => 0f - m_disminucionPorRageMod, 
				ReaccionHumana.placer => m_aumentoPorPlacerMod, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			float num2;
			switch (calculo.estimuloBasico.tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
				num2 = personalidad.consentPorSessiones.tactilMod;
				break;
			case TipoDeEstimulo.visual:
				num2 = personalidad.consentPorSessiones.visualMod;
				break;
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
				num2 = personalidad.consentPorSessiones.coitalMod;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			float valor = estado.estimulacionGeneradaTotal * estado.postModificador * num * num2;
			m_ConsentPorInteraciones.Cambiar(valor, calculo as ICalculoDeEstimuloCompleto);
			return true;
		}
	}
}
