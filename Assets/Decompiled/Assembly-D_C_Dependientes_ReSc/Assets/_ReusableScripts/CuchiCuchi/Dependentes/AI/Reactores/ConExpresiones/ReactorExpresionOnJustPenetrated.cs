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
	public sealed class ReactorExpresionOnJustPenetrated : ReactorExpresionBase<ICalculoDeEstimuloCoitalHole>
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
			if (!calculo.estimulo.justPenetrated)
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
			OjosExpresionController.Tipo? tipo = null;
			TiposDeGestosDeBoca? tiposDeGestosDeBoca = null;
			TipoDeGestoDeCabeza? tipoDeGestoDeCabeza = null;
			TipoDeGestoDeHombro? tipoDeGestoDeHombro = null;
			ControlladorDeGestosFacialesEmocionales.TipoDeExpresion? tipoDeExpresion = null;
			ControlladorDeGestosFacialesEmocionales.TipoDeExpresion? tipoDeExpresion2 = null;
			float num = 1f;
			float num2 = 1f;
			float num3 = 1f;
			float num4 = 1f;
			float num5 = 1f;
			float num6 = 1f;
			float num7 = 1f;
			float num8 = GetPropUsoBocaPorMuecas(1f).OutPow(3f);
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
				num6 = 0.2f;
				num7 = 1.25f;
				tipoDeGestoDeCabeza = TipoDeGestoDeCabeza.no;
				num4 = 0.5f;
				num5 = 1.333f;
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
				prioridad = prioridadParaController;
				break;
			case ReaccionHumana.placer:
			{
				Personalidad.Tipo tipo2 = m_Personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
				if (tipo2 == Personalidad.Tipo.pervertido || tipo2 == Personalidad.Tipo.exhibicionista)
				{
					if (UnityEngine.Random.value > 0.333f)
					{
						tiposDeGestosDeBoca = TiposDeGestosDeBoca.morderLabio;
						num3 = 0.666f;
					}
					else
					{
						tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorprender;
						num3 = 0.333f;
					}
					tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					num8 *= 1.5f;
				}
				else
				{
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorprender;
					num3 = 0.333f;
					tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
				}
				int num9 = UnityEngine.Random.Range(0, 4);
				switch (num9)
				{
				case 0:
					tipoId = OjosExpresionController.Tipo.guiñarL;
					tipo = OjosExpresionController.Tipo.guiñarR;
					num = (num * 0.75f).Random(0.5f);
					break;
				case 1:
					tipoId = OjosExpresionController.Tipo.guiñarR;
					tipo = OjosExpresionController.Tipo.guiñarL;
					num = (num * 0.75f).Random(0.5f);
					break;
				case 2:
					tipoId = OjosExpresionController.Tipo.achiquitar;
					break;
				case 3:
					tipoId = OjosExpresionController.Tipo.agrandar;
					num = 0.75f;
					break;
				default:
					throw new ArgumentOutOfRangeException(num9.ToString());
				}
				tipoDeGestoDeHombro = TipoDeGestoDeHombro.Nose;
				num6 = 0.333f;
				num7 = 2f;
				tipoDeGestoDeCabeza = TipoDeGestoDeCabeza.sisi;
				num4 = 0.66f;
				num5 = 2.5f;
				prioridad = prioridadParaController * 2;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(reaccion.ToString());
			}
			tiposDeGestosDeBoca = ((!m_IBocaHole.isPenetrated && GetPropUsoBocaPorMuecas(1.75f) > UnityEngine.Random.value) ? tiposDeGestosDeBoca : ((TiposDeGestosDeBoca?)null));
			int num10 = ((GetPropUsoBodyPorMimicas(1.75f) > UnityEngine.Random.value) ? 1 : 0);
			float num11 = (blokearTiempo = duracion.Random(0.2f));
			float modPorExpresividad = GetModPorExpresividad(0.9f);
			bool flag = m_OjosExpresionController.Cambiar(tipoId, prioridad, num11, ControllerPrioridadConfig.prioridad, num * 100f * modPorExpresividad, ojosInTiempoMod, ojosOutTiempoMod);
			if (tipo.HasValue)
			{
				flag = m_OjosExpresionController.Cambiar(tipo.Value, prioridad, num11, ControllerPrioridadConfig.prioridad, num2 * 100f * modPorExpresividad, ojosInTiempoMod, ojosOutTiempoMod) || flag;
			}
			if (tiposDeGestosDeBoca.HasValue)
			{
				flag = m_ControladorDeGestosDeBoca.Gestuar(tiposDeGestosDeBoca.Value, num3 * modPorExpresividad, prioridad, ControllerPrioridadConfig.prioridad, num11, puedePonerEnCola: false, NoEstaHalando, bocaInVelocityMod, bocaOutVelocityMod) || flag;
			}
			if (num10 != 0)
			{
				if (tipoDeGestoDeHombro.HasValue)
				{
					flag = m_ControladorDeGestosConHombros.Gestuar(tipoDeGestoDeHombro.Value, num6 * modPorExpresividad, num7, ControllerPrioridadConfig.prioridad, puedePonerEnCola: true) || flag;
				}
				if (tipoDeGestoDeCabeza.HasValue)
				{
					flag = m_ControladorDeGestosConCabeza.Gestuar(tipoDeGestoDeCabeza.Value, num4 * modPorExpresividad, num5, ControllerPrioridadConfig.prioridad, puedePonerEnCola: true) || flag;
				}
			}
			if (tipoDeExpresion.HasValue)
			{
				float supresion = num8 * 0.9f;
				if (!tipoDeExpresion2.HasValue)
				{
					m_ControlladorDeGestosFaciales.ExagerarYSuprimirOtros(tipoDeExpresion.Value, num11, 1f, supresion, num8 * modPorExpresividad, 10f);
				}
				else
				{
					m_ControlladorDeGestosFaciales.ExagerarYSuprimirOtros(tipoDeExpresion.Value, tipoDeExpresion2.Value, num11, 1f, 1f, supresion, num8 * modPorExpresividad, 10f);
				}
			}
			return flag;
		}
	}
}
