using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Sonido.Expresiones;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Orgasmo
{
	public class ReactorDeExpresionesConSonidoPorOrgasmo : ReactorACalculoDeEstimulo<ICalculoDeEstimulo>
	{
		private ControladorDeGestosDeBoca m_ControladorDeGestosDeBoca;

		private ControlladorDeExpresionesVerbalesConSonido m_ControlladorDeExpresionesVerbalesConSonido;

		private IDuracionDeOrgasmo m_DuracionDeOrgasmo;

		private Personalidad m_Personalidad;

		private EmocionesFemeninas m_emos;

		private RespiracionEngine m_RespiracionEngine;

		[ReadOnlyUI]
		[SerializeField]
		private ExpresionVerbalData m_lastOrgasmSound;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DuracionDeOrgasmo = this.GetComponentEnRoot<IDuracionDeOrgasmo>();
			if (m_DuracionDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_DuracionDeOrgasmo", "m_DuracionDeOrgasmo null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_emos = this.GetComponentEnRoot<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_ControladorDeGestosDeBoca = this.GetComponentEnRoot<ControladorDeGestosDeBoca>();
			if (m_ControladorDeGestosDeBoca == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosDeBoca", "m_ControladorDeGestosDeBoca null reference.");
			}
			m_ControlladorDeExpresionesVerbalesConSonido = this.GetComponentEnRoot<ControlladorDeExpresionesVerbalesConSonido>();
			if (m_ControlladorDeExpresionesVerbalesConSonido == null)
			{
				throw new ArgumentNullException("m_ControlladorDeExpresionesVerbalesConSonido", "m_ControlladorDeExpresionesVerbalesConSonido null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return calculo.EsOrgasmo();
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimulo calculo)
		{
			if (m_DuracionDeOrgasmo.nextOrgasmApretaraBoca)
			{
				m_RespiracionEngine.modoManualActivado = true;
				m_RespiracionEngine.modoManualConfig = new RespiracionEngine.ModoManualConfig
				{
					duracionDeTipoDeRespiracion = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo,
					modo = ModoDeRespiracion.nasal,
					tipo = TipoDeRespiracion.reposo,
					frequenciaDeRespiracion = 1f
				};
				GlobalUpdater.instancia.Invokar(delegate
				{
					m_RespiracionEngine.modoManualActivado = false;
				}, m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo);
				m_ControladorDeGestosDeBoca.Gestuar(TiposDeGestosDeBoca.aplanarApretando, 1f, int.MaxValue, ControllerPrioridadConfig.prioridad, m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo, puedePonerEnCola: false);
			}
			else
			{
				float total = m_emos.arousal.value.total;
				ExpresionVerbalData nextOrgasmSound = m_DuracionDeOrgasmo.nextOrgasmSound;
				if (m_ControlladorDeExpresionesVerbalesConSonido.Expresar(nextOrgasmSound, int.MaxValue, ControllerPrioridadConfig.prioridad, total > 66.66f))
				{
					m_lastOrgasmSound = nextOrgasmSound;
				}
			}
			return true;
		}

		protected override void Reaccionado(bool resultado)
		{
			base.Reaccionado(resultado);
			if (resultado)
			{
				m_DuracionDeOrgasmo.FlagSonidoDeOrgasmoUsado(m_DuracionDeOrgasmo.nextOrgasmSound);
			}
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}
	}
}
