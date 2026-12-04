using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion.Controllers
{
	public class ControlladorDeDemandaDeOxigeno : ControllerColaDePrioridadBase<ControlladorDeDemandaDeOxigeno.Estado, ControlladorDeDemandaDeOxigeno.Orden, ControlladorDeDemandaDeOxigeno.Cola, ControlladorDeDemandaDeOxigeno, ControlladorDeDemandaDeOxigeno.Tipo>
	{
		public enum Tipo
		{
			frecuenciaDeRespiracion,
			cambioDeFrecuenciaDeRespiracion
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			private readonly ModificadorDeFloat m_modificador;

			public float target;

			public float velocidad;

			public bool terminarOnTargetAlcanzado;

			public Orden(Tipo tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, ModificadorDeFloat modificador, float target, float velocidad, bool terminarOnTargetAlcanzado)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (modificador == null)
				{
					throw new ArgumentNullException("target", "target null reference.");
				}
				m_modificador = modificador;
				this.target = target;
				this.velocidad = target;
				this.terminarOnTargetAlcanzado = terminarOnTargetAlcanzado;
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeDemandaDeOxigeno dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorDeDemandaDeOxigeno dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				m_modificador.valor.valor = Mathf.MoveTowards(m_modificador.valor.valor, 1f, velocidad * base.estadoDeltaTime);
				return m_modificador.valor.valor == 1f;
			}

			protected override void OnTerminada(ControlladorDeDemandaDeOxigeno dataUpdate, bool abruptamente)
			{
				m_modificador.valor.valor = 1f;
			}

			protected override void OnStart(ControlladorDeDemandaDeOxigeno dataUpdate)
			{
			}

			protected override bool UpdateOrden(ControlladorDeDemandaDeOxigeno dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				m_modificador.valor.valor = Mathf.MoveTowards(m_modificador.valor.valor, target, velocidad * base.estadoDeltaTime);
				if (terminarOnTargetAlcanzado && m_modificador.valor.valor == target)
				{
					return false;
				}
				return true;
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		[Serializable]
		public class Config
		{
			public float velocidadDeApplicacion = 10f;
		}

		public Config config = new Config();

		private RespiracionEngine m_RespiracionEngine;

		private ModificadorDeFloat m_cambioVel;

		private ModificadorDeFloat m_frecuencia;

		protected override int cantidadDeEstados => 1;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.fixedUpdate1;

		public RespiracionEngine respiracionEngine => m_RespiracionEngine;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_cambioVel = m_RespiracionEngine.velocidadDeCambioDeFrecuenciaModificable.ObtenerModificadorNotNull(this);
			m_frecuencia = m_RespiracionEngine.demandaDeOxigenoModificable.ObtenerModificadorNotNull(this);
		}

		public bool CambiarDemandaDeOxigeno(Tipo tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float target, bool terminarOnTargetAlcanzado, bool puedePonerEnCola, float velocidadDeApplicacionMod = 1f)
		{
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, tipoId, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			float velocidad = velocidadDeApplicacionMod * config.velocidadDeApplicacion;
			if (PuedeAcumularse(ordenOcupandoSlot, priConfig, tipoId) && ordenOcupandoSlot.terminarOnTargetAlcanzado)
			{
				ordenOcupandoSlot.target = target;
				ordenOcupandoSlot.terminarOnTargetAlcanzado = terminarOnTargetAlcanzado;
				ordenOcupandoSlot.velocidad = velocidad;
				ResusarOrden(ordenOcupandoSlot, duracion, prioridad);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(modificador: tipoId switch
			{
				Tipo.frecuenciaDeRespiracion => m_frecuencia, 
				Tipo.cambioDeFrecuenciaDeRespiracion => m_cambioVel, 
				_ => throw new ArgumentOutOfRangeException(tipoId.ToString()), 
			}, tipoId: tipoId, prioridad: prioridad, duracion: duracion, priConfig: priConfig, target: target, velocidad: velocidad, terminarOnTargetAlcanzado: terminarOnTargetAlcanzado);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public override Tipo ParseIndexToTipoId(int index)
		{
			return (Tipo)index;
		}

		public override int ParseTipoIdToindex(Tipo tipoId)
		{
			return (int)tipoId;
		}

		protected override ControlladorDeDemandaDeOxigeno ObtenerUpdateData()
		{
			return this;
		}
	}
}
