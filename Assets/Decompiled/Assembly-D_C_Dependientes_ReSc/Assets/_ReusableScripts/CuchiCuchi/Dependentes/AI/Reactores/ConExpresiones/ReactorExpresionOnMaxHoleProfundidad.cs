using System;
using Assets.Base.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ConExpresiones
{
	public sealed class ReactorExpresionOnMaxHoleProfundidad : ReactorExpresionBase<ICalculoDeEstimuloCoitalHole>
	{
		private IBocaHole m_IBocaHole;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloCoitalHole calculo)
		{
			ReaccionHumana reaccion = calculo.emocion.reaccion;
			if (reaccion != ReaccionHumana.placer && reaccion != ReaccionHumana.dolor)
			{
				return false;
			}
			if (!calculo.estimulo.holePenetrado.CercaDeHardPoints())
			{
				return false;
			}
			if (calculo.emocion.value.total >= 100f && reaccion == ReaccionHumana.placer)
			{
				return false;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloCoitalHole calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimuloCoitalHole calculo, out float blokearTiempo)
		{
			TiposDeGestosDeBoca? tiposDeGestosDeBoca = null;
			TipoDeGestoDeCabeza? tipoDeGestoDeCabeza = null;
			TipoDeGestoDeHombro? tipoDeGestoDeHombro = null;
			ControlladorDeGestosFacialesEmocionales.TipoDeExpresion? tipoDeExpresion = null;
			float num = 1f;
			float num2 = 1f;
			float num3 = 1f;
			float num4 = 1f;
			float num5 = 1f;
			float num6 = 1f;
			float num7 = GetPropUsoBocaPorMuecas(1f).OutPow(3f);
			ReaccionHumana reaccion = calculo.emocion.reaccion;
			OjosExpresionController.Tipo tipoId;
			int prioridad;
			switch (reaccion)
			{
			case ReaccionHumana.dolor:
				tiposDeGestosDeBoca = TiposDeGestosDeBoca.aplanarApretando;
				tipoId = OjosExpresionController.Tipo.cerrar;
				num = 1f;
				tipoDeGestoDeHombro = TipoDeGestoDeHombro.achiquitar;
				num5 = 0.2f;
				num6 = 1.25f;
				tipoDeGestoDeCabeza = TipoDeGestoDeCabeza.no;
				num3 = 0.5f;
				num4 = 1.333f;
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
				prioridad = prioridadParaController;
				break;
			case ReaccionHumana.placer:
			{
				Personalidad.Tipo tipo = m_Personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
				if (tipo == Personalidad.Tipo.pervertido || tipo == Personalidad.Tipo.exhibicionista)
				{
					tipoId = OjosExpresionController.Tipo.achiquitar;
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorprender;
					num2 = 0.333f;
					tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					num7 *= 0.9f;
				}
				else
				{
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.morderLabio;
					tipoId = OjosExpresionController.Tipo.agrandar;
					num = 0.6f;
					tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
				}
				tipoDeGestoDeHombro = TipoDeGestoDeHombro.Nose;
				num5 = 0.333f;
				num6 = 2f;
				tipoDeGestoDeCabeza = TipoDeGestoDeCabeza.sisi;
				num3 = 0.66f;
				num4 = 2.5f;
				prioridad = prioridadParaController * 2;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(reaccion.ToString());
			}
			tiposDeGestosDeBoca = ((!m_IBocaHole.isPenetrated && GetPropUsoBocaPorMuecas(1.25f) > UnityEngine.Random.value) ? tiposDeGestosDeBoca : ((TiposDeGestosDeBoca?)null));
			int num8 = ((GetPropUsoBodyPorMimicas(1f) > UnityEngine.Random.value) ? 1 : 0);
			float time = (blokearTiempo = duracion.Random(0.2f));
			float modPorExpresividad = GetModPorExpresividad();
			bool flag = m_OjosExpresionController.Cambiar(tipoId, prioridad, time, ControllerPrioridadConfig.prioridad, num * 100f * modPorExpresividad, ojosInTiempoMod, ojosOutTiempoMod);
			if (tiposDeGestosDeBoca.HasValue)
			{
				flag = m_ControladorDeGestosDeBoca.Gestuar(tiposDeGestosDeBoca.Value, num2 * modPorExpresividad, prioridad, ControllerPrioridadConfig.prioridad, time, puedePonerEnCola: false, NoEstaHalando, bocaInVelocityMod, bocaOutVelocityMod) || flag;
			}
			if (num8 != 0)
			{
				if (tipoDeGestoDeHombro.HasValue)
				{
					flag = m_ControladorDeGestosConHombros.Gestuar(tipoDeGestoDeHombro.Value, num5 * modPorExpresividad, num6, ControllerPrioridadConfig.prioridad, puedePonerEnCola: true) || flag;
				}
				if (tipoDeGestoDeCabeza.HasValue)
				{
					flag = m_ControladorDeGestosConCabeza.Gestuar(tipoDeGestoDeCabeza.Value, num3 * modPorExpresividad, num4, ControllerPrioridadConfig.prioridad, puedePonerEnCola: true) || flag;
				}
			}
			if (tipoDeExpresion.HasValue)
			{
				float weight = num7 * 0.9f;
				if (tipoDeExpresion.Value == ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer)
				{
					m_ControlladorDeGestosFaciales.DejarDeSuprimirTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
					m_ControlladorDeGestosFaciales.DejarDeExagerarTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor);
					m_ControlladorDeGestosFaciales.ExagerarTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, time, 1f, num7 * modPorExpresividad);
					m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, time, weight);
				}
				else
				{
					if (tipoDeExpresion.Value != ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor)
					{
						throw new ArgumentOutOfRangeException();
					}
					m_ControlladorDeGestosFaciales.DejarDeSuprimirTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor);
					m_ControlladorDeGestosFaciales.DejarDeExagerarTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
					m_ControlladorDeGestosFaciales.ExagerarTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, time, 1f, num7 * modPorExpresividad);
					m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, time, weight);
				}
				m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, time, weight);
				m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, time, weight);
			}
			return flag;
		}
	}
}
