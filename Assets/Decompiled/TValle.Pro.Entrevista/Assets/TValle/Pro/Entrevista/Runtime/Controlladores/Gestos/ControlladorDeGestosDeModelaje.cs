using System;
using Assets.Base.BeachGirl.Runtime;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Controlladores.Gestos
{
	public class ControlladorDeGestosDeModelaje : ControllerColaDePrioridadBase<ControlladorDeGestosDeModelaje.Estado, ControlladorDeGestosDeModelaje.Orden, ControlladorDeGestosDeModelaje.Cola, ControlladorDeGestosDeModelaje, int>
	{
		public enum TipoDeExpresion
		{
			[LabelLocalizado("Happy", "US")]
			happy,
			[LabelLocalizado("Sad", "US")]
			sad,
			[LabelLocalizado("Angry", "US")]
			angry,
			[LabelLocalizado("Naughty", "US")]
			naughty,
			[LabelLocalizado("Shy", "US")]
			shy,
			[LabelLocalizado("Attitude", "US")]
			attitude
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			private TipoDeExpresion m_tipo;

			private int m_experience;

			private IOrdenDeController m_cabezaOrden;

			private IOrdenDeController m_hombrosOrden;

			private IOrdenDeController m_gestosFacialesEmocionalesOrdenA;

			private IOrdenDeController m_gestosFacialesEmocionalesOrdenB;

			private IOrdenDeController m_ojosOrden;

			private TipoDeGestoDeCabeza tipoCabeza;

			private TipoDeGestoDeHombro tipoHombros;

			private ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipoExpresionA;

			private ControlladorDeGestosFacialesEmocionales.TipoDeExpresion? tipoExpresionB;

			private float tipoCabezaAmplitudMod;

			private float tipoHombrosAmplitudMod;

			private float tipoExpresionAW;

			private float? tipoExpresionBW;

			private bool expresarUsandoBoca;

			private float ojosSize;

			public Orden(TipoDeExpresion tipo, int experience, float duracion)
				: base(0, duracion)
			{
				m_tipo = tipo;
				m_experience = experience;
			}

			protected override void OnStart(ControlladorDeGestosDeModelaje dataUpdate)
			{
			}

			protected override bool UpdateOrden(ControlladorDeGestosDeModelaje dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				if (esPrimerUpdate)
				{
					dataUpdate.GetTiposDeAnimacion(m_tipo, m_experience, out tipoCabeza, out tipoHombros, out tipoExpresionA, out tipoExpresionB, out tipoCabezaAmplitudMod, out tipoHombrosAmplitudMod, out tipoExpresionAW, out tipoExpresionBW, out expresarUsandoBoca, out ojosSize);
				}
				if (tipoCabezaAmplitudMod > 0f && m_cabezaOrden == null && dataUpdate.m_ControladorDeGestosConCabeza.GestuarConPausa(tipoCabeza, tipoCabezaAmplitudMod, base.tiempoRestante, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false))
				{
					m_cabezaOrden = dataUpdate.m_ControladorDeGestosConCabeza.justProcesedOrder;
				}
				if (tipoHombrosAmplitudMod > 0f && m_hombrosOrden == null && dataUpdate.m_ControladorDeGestosConHombros.GestuarConPausa(tipoHombros, tipoHombrosAmplitudMod, base.tiempoRestante, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false))
				{
					m_hombrosOrden = dataUpdate.m_ControladorDeGestosConHombros.justProcesedOrder;
				}
				if (m_gestosFacialesEmocionalesOrdenA == null && dataUpdate.m_ControlladorDeGestosFacialesEmocionales.Cambiar(tipoExpresionA, base.tiempoRestante, tipoExpresionAW, altaPrioridad: true, expresarUsandoBoca, 25f))
				{
					m_gestosFacialesEmocionalesOrdenA = dataUpdate.m_ControlladorDeGestosFacialesEmocionales.justProcesedOrder;
				}
				if (tipoExpresionB.HasValue && m_gestosFacialesEmocionalesOrdenB == null && dataUpdate.m_ControlladorDeGestosFacialesEmocionales.Cambiar(tipoExpresionB.Value, base.tiempoRestante, tipoExpresionBW.Value, altaPrioridad: true, expresarUsandoBoca))
				{
					m_gestosFacialesEmocionalesOrdenB = dataUpdate.m_ControlladorDeGestosFacialesEmocionales.justProcesedOrder;
				}
				if (!tipoExpresionB.HasValue)
				{
					dataUpdate.m_ControlladorDeGestosFacialesEmocionales.ExagerarYSuprimirOtros(tipoExpresionA, base.tiempoRestante, 1f, 1f);
				}
				else
				{
					dataUpdate.m_ControlladorDeGestosFacialesEmocionales.ExagerarYSuprimirOtros(tipoExpresionA, tipoExpresionB.Value, base.tiempoRestante, 1f, 1f, 1f);
				}
				if (ojosSize != 0f && m_ojosOrden == null)
				{
					if (ojosSize > 0f)
					{
						if (dataUpdate.m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.agrandar, 999, base.tiempoRestante, ControllerPrioridadConfig.interrumpir, 100f * ojosSize, 0.5f, 0.5f))
						{
							m_ojosOrden = dataUpdate.m_OjosExpresionController.justProcesedOrder;
						}
					}
					else if (dataUpdate.m_OjosExpresionController.Cambiar(OjosExpresionController.Tipo.achiquitar, 999, base.tiempoRestante, ControllerPrioridadConfig.interrumpir, 100f * ojosSize * -1f, 0.5f, 0.5f))
					{
						m_ojosOrden = dataUpdate.m_OjosExpresionController.justProcesedOrder;
					}
				}
				return true;
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeGestosDeModelaje dataUpdate)
			{
				dataUpdate.m_ControladorDeGestosConCabeza.TryDetenerOrden(m_cabezaOrden);
				dataUpdate.m_ControladorDeGestosConHombros.TryDetenerOrden(m_hombrosOrden);
				dataUpdate.m_ControlladorDeGestosFacialesEmocionales.TryDetenerOrden(m_gestosFacialesEmocionalesOrdenA);
				dataUpdate.m_ControlladorDeGestosFacialesEmocionales.TryDetenerOrden(m_gestosFacialesEmocionalesOrdenB);
				dataUpdate.m_OjosExpresionController.TryDetenerOrden(m_ojosOrden);
			}

			protected override bool OnTerminando(ControlladorDeGestosDeModelaje dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return true;
			}

			protected override void OnTerminada(ControlladorDeGestosDeModelaje dataUpdate, bool abruptamente)
			{
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		private ControladorDeGestosConCabeza m_ControladorDeGestosConCabeza;

		private ControladorDeGestosConHombros m_ControladorDeGestosConHombros;

		private ControlladorDeGestosFacialesEmocionales m_ControlladorDeGestosFacialesEmocionales;

		private OjosExpresionController m_OjosExpresionController;

		[Header("***Debbuging")]
		[SerializeField]
		private TipoDeExpresion m_DebugearTipo;

		[SerializeField]
		private int m_exp;

		[SerializeField]
		private float m_duracion = 30f;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.lateUpdate2;

		protected override int cantidadDeEstados => 1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControladorDeGestosConCabeza = this.GetComponentEnRoot<ControladorDeGestosConCabeza>();
			m_ControladorDeGestosConHombros = this.GetComponentEnRoot<ControladorDeGestosConHombros>();
			m_ControlladorDeGestosFacialesEmocionales = this.GetComponentEnRoot<ControlladorDeGestosFacialesEmocionales>();
			m_OjosExpresionController = this.GetComponentEnRoot<OjosExpresionController>();
			if (m_ControlladorDeGestosFacialesEmocionales == null)
			{
				throw new ArgumentNullException("m_ControlladorDeGestosFacialesEmocionales", "m_ControlladorDeGestosFacialesEmocionales null reference.");
			}
			if (m_ControladorDeGestosConHombros == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosConHombros", "m_ControladorDeGestosConHombros null reference.");
			}
			if (m_ControladorDeGestosConCabeza == null)
			{
				throw new ArgumentNullException("m_ControladorDeGestosConCabeza", "m_ControladorDeGestosConCabeza null reference.");
			}
			if (m_OjosExpresionController == null)
			{
				throw new ArgumentNullException("m_OjosExpresionController", "m_OjosExpresionController null reference.");
			}
		}

		private void GetTiposDeAnimacion(TipoDeExpresion tipoDeExpresion, int experience, out TipoDeGestoDeCabeza tipoCabeza, out TipoDeGestoDeHombro tipoHombros, out ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipoExpresionA, out ControlladorDeGestosFacialesEmocionales.TipoDeExpresion? tipoExpresionB, out float tipoCabezaAmplitudMod, out float tipoHombrosAmplitudMod, out float tipoExpresionAW, out float? tipoExpresionBW, out bool expresarUsandoBoca, out float ojosSize)
		{
			experience = Mathf.Clamp(experience, 0, 2);
			tipoExpresionB = null;
			tipoExpresionBW = null;
			switch (tipoDeExpresion)
			{
			case TipoDeExpresion.happy:
				switch (experience)
				{
				case 0:
					tipoCabeza = TipoDeGestoDeCabeza.placer;
					tipoCabezaAmplitudMod = 0.1f;
					tipoHombros = TipoDeGestoDeHombro.unoArribaOtroAbajo;
					tipoHombrosAmplitudMod = 0f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria;
					tipoExpresionAW = 0.8f;
					expresarUsandoBoca = true;
					ojosSize = 0f;
					break;
				case 1:
					tipoCabeza = TipoDeGestoDeCabeza.placer;
					tipoCabezaAmplitudMod = 0.45f;
					tipoHombros = TipoDeGestoDeHombro.unoArribaOtroAbajo;
					tipoHombrosAmplitudMod = 0.25f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria;
					tipoExpresionAW = 0.9f;
					expresarUsandoBoca = false;
					ojosSize = 0.2f;
					break;
				case 2:
					tipoCabeza = TipoDeGestoDeCabeza.placer;
					tipoCabezaAmplitudMod = 0.75f;
					tipoHombros = TipoDeGestoDeHombro.unoArribaOtroAbajo;
					tipoHombrosAmplitudMod = 0.4f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria;
					tipoExpresionAW = 1f;
					expresarUsandoBoca = false;
					ojosSize = 0.4f;
					break;
				default:
					throw new ArgumentOutOfRangeException(experience.ToString());
				}
				break;
			case TipoDeExpresion.sad:
				switch (experience)
				{
				case 0:
					tipoCabeza = TipoDeGestoDeCabeza.dolor;
					tipoCabezaAmplitudMod = 0.1f;
					tipoHombros = TipoDeGestoDeHombro.achiquitar;
					tipoHombrosAmplitudMod = 0f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
					tipoExpresionAW = 0.5f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionBW = 0.5f;
					expresarUsandoBoca = false;
					ojosSize = 0f;
					break;
				case 1:
					tipoCabeza = TipoDeGestoDeCabeza.dolor;
					tipoCabezaAmplitudMod = 0.333f;
					tipoHombros = TipoDeGestoDeHombro.achiquitar;
					tipoHombrosAmplitudMod = 0.45f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
					tipoExpresionAW = 0.45f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionBW = 0.45f;
					expresarUsandoBoca = false;
					ojosSize = -0.1f;
					break;
				case 2:
					tipoCabeza = TipoDeGestoDeCabeza.dolor;
					tipoCabezaAmplitudMod = 0.666f;
					tipoHombros = TipoDeGestoDeHombro.achiquitar;
					tipoHombrosAmplitudMod = 0.75f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
					tipoExpresionAW = 0.4f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionBW = 0.4f;
					expresarUsandoBoca = false;
					ojosSize = -0.2f;
					break;
				default:
					throw new ArgumentOutOfRangeException(experience.ToString());
				}
				break;
			case TipoDeExpresion.angry:
				switch (experience)
				{
				case 0:
					tipoCabeza = TipoDeGestoDeCabeza.dolor;
					tipoCabezaAmplitudMod = 0.1f;
					tipoHombros = TipoDeGestoDeHombro.diagonales;
					tipoHombrosAmplitudMod = 0f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
					tipoExpresionAW = 1f;
					expresarUsandoBoca = true;
					ojosSize = 0f;
					break;
				case 1:
					tipoCabeza = TipoDeGestoDeCabeza.dolor;
					tipoCabezaAmplitudMod = 0.33f;
					tipoHombros = TipoDeGestoDeHombro.diagonales;
					tipoHombrosAmplitudMod = 0.1f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
					tipoExpresionAW = 0.833f;
					expresarUsandoBoca = false;
					ojosSize = -0.2f;
					break;
				case 2:
					tipoCabeza = TipoDeGestoDeCabeza.dolor;
					tipoCabezaAmplitudMod = 0.5f;
					tipoHombros = TipoDeGestoDeHombro.diagonales;
					tipoHombrosAmplitudMod = 0.25f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
					tipoExpresionAW = 0.666f;
					expresarUsandoBoca = false;
					ojosSize = -0.4f;
					break;
				default:
					throw new ArgumentOutOfRangeException(experience.ToString());
				}
				break;
			case TipoDeExpresion.naughty:
				switch (experience)
				{
				case 0:
					tipoCabeza = TipoDeGestoDeCabeza.traviesa;
					tipoCabezaAmplitudMod = 0.1f;
					tipoHombros = TipoDeGestoDeHombro.unoAtrasOtroAdelante;
					tipoHombrosAmplitudMod = 0f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionAW = 0.5f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
					tipoExpresionBW = 0.05f;
					expresarUsandoBoca = true;
					ojosSize = 0f;
					break;
				case 1:
					tipoCabeza = TipoDeGestoDeCabeza.traviesa;
					tipoCabezaAmplitudMod = 0.45f;
					tipoHombros = TipoDeGestoDeHombro.unoAtrasOtroAdelante;
					tipoHombrosAmplitudMod = 0.333f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionAW = 0.75f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
					tipoExpresionBW = 0.1f;
					expresarUsandoBoca = false;
					ojosSize = -0.15f;
					break;
				case 2:
					tipoCabeza = TipoDeGestoDeCabeza.traviesa;
					tipoCabezaAmplitudMod = 0.8f;
					tipoHombros = TipoDeGestoDeHombro.unoAtrasOtroAdelante;
					tipoHombrosAmplitudMod = 0.5f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionAW = 1f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
					tipoExpresionBW = 0.2f;
					expresarUsandoBoca = false;
					ojosSize = -0.3f;
					break;
				default:
					throw new ArgumentOutOfRangeException(experience.ToString());
				}
				break;
			case TipoDeExpresion.shy:
				switch (experience)
				{
				case 0:
					tipoCabeza = TipoDeGestoDeCabeza.timidez;
					tipoCabezaAmplitudMod = 0.1f;
					tipoHombros = TipoDeGestoDeHombro.achiquitar;
					tipoHombrosAmplitudMod = 0f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
					tipoExpresionAW = 0.4f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
					tipoExpresionBW = 0.6f;
					expresarUsandoBoca = true;
					ojosSize = 0f;
					break;
				case 1:
					tipoCabeza = TipoDeGestoDeCabeza.timidez;
					tipoCabezaAmplitudMod = 0.45f;
					tipoHombros = TipoDeGestoDeHombro.achiquitar;
					tipoHombrosAmplitudMod = 0.1f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
					tipoExpresionAW = 0.5f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
					tipoExpresionBW = 0.5f;
					expresarUsandoBoca = false;
					ojosSize = -0.1f;
					break;
				case 2:
					tipoCabeza = TipoDeGestoDeCabeza.timidez;
					tipoCabezaAmplitudMod = 0.75f;
					tipoHombros = TipoDeGestoDeHombro.achiquitar;
					tipoHombrosAmplitudMod = 0.33f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
					tipoExpresionAW = 0.6f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo;
					tipoExpresionBW = 0.4f;
					expresarUsandoBoca = false;
					ojosSize = -0.2f;
					break;
				default:
					throw new ArgumentOutOfRangeException(experience.ToString());
				}
				break;
			case TipoDeExpresion.attitude:
				switch (experience)
				{
				case 0:
					tipoCabeza = TipoDeGestoDeCabeza.grandeza;
					tipoCabezaAmplitudMod = 0.1f;
					tipoHombros = TipoDeGestoDeHombro.diagonales;
					tipoHombrosAmplitudMod = 0f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
					tipoExpresionAW = 0.25f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionBW = 0.75f;
					expresarUsandoBoca = false;
					ojosSize = 0f;
					break;
				case 1:
					tipoCabeza = TipoDeGestoDeCabeza.grandeza;
					tipoCabezaAmplitudMod = 0.4f;
					tipoHombros = TipoDeGestoDeHombro.diagonales;
					tipoHombrosAmplitudMod = 0.2f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
					tipoExpresionAW = 0.3f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionBW = 0.83f;
					expresarUsandoBoca = false;
					ojosSize = -0.25f;
					break;
				case 2:
					tipoCabeza = TipoDeGestoDeCabeza.grandeza;
					tipoCabezaAmplitudMod = 0.75f;
					tipoHombros = TipoDeGestoDeHombro.diagonales;
					tipoHombrosAmplitudMod = 0.4f;
					tipoExpresionA = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
					tipoExpresionAW = 0.35f;
					tipoExpresionB = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					tipoExpresionBW = 1f;
					expresarUsandoBoca = true;
					ojosSize = -0.5f;
					break;
				default:
					throw new ArgumentOutOfRangeException(experience.ToString());
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeExpresion.ToString());
			}
		}

		public bool Gestuar(TipoDeExpresion tipo, float duracion, int experience)
		{
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, 0, 0, ControllerPrioridadConfig.interrumpir, out var _, ref puedePonerEnCola))
			{
				return false;
			}
			Orden o = new Orden(tipo, experience, duracion);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, ControllerPrioridadConfig.interrumpir, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return tipoId;
		}

		protected override ControlladorDeGestosDeModelaje ObtenerUpdateData()
		{
			return this;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Gestuar DebugearTipo"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Gestuar(m_DebugearTipo, m_duracion, m_exp);
		}
	}
}
