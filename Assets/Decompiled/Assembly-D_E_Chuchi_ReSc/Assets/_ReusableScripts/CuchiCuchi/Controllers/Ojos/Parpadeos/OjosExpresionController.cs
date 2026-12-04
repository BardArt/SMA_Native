using System;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos
{
	public sealed class OjosExpresionController : ControllerColaDePrioridadBase<OjosExpresionController.Estado, OjosExpresionController.Orden, OjosExpresionController.Cola, OjosExpresionController, OjosExpresionController.Tipo>
	{
		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public float tiempoModIn;

			public float tiempoModOut;

			public float target;

			private ControlDeParpadeo.ModsDeModificadoresHolder m_holderDeMods;

			public Orden(Tipo tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float target, float velocidadModIn, float velocidadModOut)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				this.target = target;
				tiempoModIn = velocidadModIn;
				tiempoModOut = velocidadModOut;
			}

			private void Primer(OjosExpresionController dataUpdate)
			{
				switch (base.tipoId)
				{
				case Tipo.cerrar:
					m_holderDeMods = dataUpdate.m_modsDeParpadeo;
					break;
				case Tipo.guiñarR:
					m_holderDeMods = dataUpdate.m_modsDeGuiñoR;
					break;
				case Tipo.guiñarL:
					m_holderDeMods = dataUpdate.m_modsDeGuiñoL;
					break;
				case Tipo.achiquitar:
					m_holderDeMods = dataUpdate.m_modsDeAchiquitar;
					break;
				case Tipo.agrandar:
					m_holderDeMods = dataUpdate.m_modsDeAgrandar;
					break;
				default:
					throw new ArgumentOutOfRangeException(base.tipoId.ToString());
				}
			}

			protected override void OnDetenidaPorUsuario(OjosExpresionController dataUpdate)
			{
			}

			protected override bool OnTerminando(OjosExpresionController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (Get(dataUpdate, base.tipoId) <= 0f)
				{
					if (m_holderDeMods != null)
					{
						m_holderDeMods.Reset();
					}
					return true;
				}
				Set(dataUpdate, 0f, base.tipoId);
				return false;
			}

			protected override void OnTerminada(OjosExpresionController dataUpdate, bool abruptamente)
			{
			}

			protected override bool UpdateOrden(OjosExpresionController dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					Set(dataUpdate, 0f, base.tipoId);
					return false;
				}
				if (esPrimerUpdate)
				{
					Primer(dataUpdate);
				}
				m_holderDeMods.tiempoIn.valor.valor = tiempoModIn;
				m_holderDeMods.tiempoOut.valor.valor = tiempoModOut;
				Set(dataUpdate, target, base.tipoId);
				return true;
			}

			private static float Get(OjosExpresionController dataUpdate, Tipo tipoId)
			{
				ControlDeParpadeoValores currents = dataUpdate.m_control.currents;
				return tipoId switch
				{
					Tipo.cerrar => currents.blink, 
					Tipo.guiñarR => currents.winkR, 
					Tipo.guiñarL => currents.winkL, 
					Tipo.achiquitar => currents.squint, 
					Tipo.agrandar => currents.enlarge, 
					_ => throw new ArgumentOutOfRangeException(tipoId.ToString()), 
				};
			}

			private static void Set(OjosExpresionController dataUpdate, float target, Tipo tipoId)
			{
				ControlDeParpadeoValores targets = dataUpdate.m_control.targets;
				switch (tipoId)
				{
				case Tipo.cerrar:
					targets.blink = target;
					break;
				case Tipo.guiñarR:
					targets.winkR = target;
					break;
				case Tipo.guiñarL:
					targets.winkL = target;
					break;
				case Tipo.achiquitar:
					targets.squint = target;
					break;
				case Tipo.agrandar:
					targets.enlarge = target;
					break;
				default:
					throw new ArgumentOutOfRangeException(tipoId.ToString());
				}
				dataUpdate.m_control.targets = targets;
			}

			protected override void OnStart(OjosExpresionController dataUpdate)
			{
			}
		}

		public enum Tipo
		{
			cerrar,
			guiñarR,
			guiñarL,
			achiquitar,
			agrandar
		}

		private int? m_cantidadDeEstados;

		private IControlDeParpadeo m_control;

		[SerializeField]
		private ControlDeParpadeo.ModsDeModificadoresHolder m_modsDeParpadeo = new ControlDeParpadeo.ModsDeModificadoresHolder();

		[SerializeField]
		private ControlDeParpadeo.ModsDeModificadoresHolder m_modsDeGuiñoR = new ControlDeParpadeo.ModsDeModificadoresHolder();

		[SerializeField]
		private ControlDeParpadeo.ModsDeModificadoresHolder m_modsDeGuiñoL = new ControlDeParpadeo.ModsDeModificadoresHolder();

		[SerializeField]
		private ControlDeParpadeo.ModsDeModificadoresHolder m_modsDeAchiquitar = new ControlDeParpadeo.ModsDeModificadoresHolder();

		[SerializeField]
		private ControlDeParpadeo.ModsDeModificadoresHolder m_modsDeAgrandar = new ControlDeParpadeo.ModsDeModificadoresHolder();

		[Header("***Debbuging")]
		[SerializeField]
		private Tipo m_gestuarDebug;

		[SerializeField]
		private float m_duracionDebug = 3f;

		[SerializeField]
		private float m_weightDebug = 1f;

		[SerializeField]
		private float m_inTiempoModDebug = 1f;

		[SerializeField]
		private float m_outTiempoModDebug = 1f;

		protected override int cantidadDeEstados
		{
			get
			{
				if (!m_cantidadDeEstados.HasValue)
				{
					m_cantidadDeEstados = typeof(Tipo).GetEnumCount();
				}
				return m_cantidadDeEstados.Value;
			}
		}

		protected sealed override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.lateUpdate2;

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_control = this.GetComponentEnCharacter<IControlDeParpadeo>();
			m_modsDeParpadeo.Init(m_control.modificableDeParpadeo, this);
			m_modsDeGuiñoR.Init(m_control.modificableDeGuiñoR, this);
			m_modsDeGuiñoL.Init(m_control.modificableDeGuiñoL, this);
			m_modsDeAchiquitar.Init(m_control.modificableDeAchiquitamiento, this);
			m_modsDeAgrandar.Init(m_control.modificableDeAgrandamiento, this);
		}

		public bool Cancelar(Tipo tipoId)
		{
			return base.currentStado.DetenerOrdenEnSlot(tipoId);
		}

		public bool Cambiar(Tipo tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float target = 100f, float tiempoModIn = 1f, float tiempoModOut = 1f)
		{
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, tipoId, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			target = Mathf.Clamp(target, 0f, 100f);
			if (PuedeAcumularse(ordenOcupandoSlot, priConfig, tipoId))
			{
				ordenOcupandoSlot.target = target;
				ordenOcupandoSlot.tiempoModIn = tiempoModIn;
				ordenOcupandoSlot.tiempoModOut = tiempoModOut;
				ResusarOrden(ordenOcupandoSlot, duracion, prioridad);
				return true;
			}
			if (!puedePonerEnCola && entraraACola)
			{
				return false;
			}
			Orden o = new Orden(tipoId, prioridad, duracion, priConfig, target, tiempoModIn, tiempoModOut);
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

		protected override OjosExpresionController ObtenerUpdateData()
		{
			return this;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (m_duracionDebug <= 0f)
			{
				return base.Boton2();
			}
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "GestuarDebug"
			};
		}

		protected override void OnAplicar2()
		{
			Cambiar(m_gestuarDebug, int.MaxValue, m_duracionDebug, ControllerPrioridadConfig.prioridad, m_weightDebug * 100f, m_inTiempoModDebug, m_outTiempoModDebug);
		}
	}
}
