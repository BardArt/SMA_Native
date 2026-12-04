using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	public class EventosDeJuego : Singleton<EventosDeJuego>, IComponentStartable
	{
		[Serializable]
		public class Eventos
		{
			public Unicos unicos = new Unicos();

			public Diarios diarios = new Diarios();

			public Horarios horarios = new Horarios();

			public DiariosHorarios diariosHorarios = new DiariosHorarios();
		}

		[Serializable]
		public class EventosAconteciendo
		{
			public UnicosAconteciendo unicos = new UnicosAconteciendo();

			public DiariosAconteciendo diarios = new DiariosAconteciendo();

			public HorariosAconteciendo horarios = new HorariosAconteciendo();

			public DiariosHorariosAconteciendo diariosHorarios = new DiariosHorariosAconteciendo();
		}

		[Serializable]
		public class Unicos : CollecionDeEventosActualizable<EventoUnico>
		{
			[SerializeField]
			private ListaDeEventosUnicos m_eventos = new ListaDeEventosUnicos();

			public override IReadOnlyList<EventoUnico> eventos => m_eventos;

			protected override bool OnAddEvento(EventoUnico evento)
			{
				return m_eventos.Add(evento);
			}

			protected override bool OnRemoverEvento(EventoUnico evento)
			{
				return m_eventos.Remove(evento);
			}

			public override void Sort()
			{
				m_eventos.Sort();
			}
		}

		[Serializable]
		public class UnicosAconteciendo : CollecionDeEventos<EventoUnico>
		{
			[SerializeField]
			private ListaDeEventosUnicos m_eventos = new ListaDeEventosUnicos();

			public override IList<EventoUnico> eventos => m_eventos;
		}

		[Serializable]
		public class Horarios : CollecionDeEventosActualizable<EventoHorario>
		{
			[SerializeField]
			private ListaDeEventosHorarios m_eventos = new ListaDeEventosHorarios();

			public override IReadOnlyList<EventoHorario> eventos => m_eventos;

			protected override bool OnAddEvento(EventoHorario evento)
			{
				return m_eventos.Add(evento);
			}

			protected override bool OnRemoverEvento(EventoHorario evento)
			{
				return m_eventos.Remove(evento);
			}

			public override void Sort()
			{
				m_eventos.Sort();
			}
		}

		[Serializable]
		public class HorariosAconteciendo : CollecionDeEventos<EventoHorario>
		{
			[SerializeField]
			private ListaDeEventosHorarios m_eventos = new ListaDeEventosHorarios();

			public override IList<EventoHorario> eventos => m_eventos;
		}

		[Serializable]
		public class Diarios : CollecionDeEventosActualizable<EventoDiario>
		{
			[SerializeField]
			private ListaDeEventosDiarios m_eventos = new ListaDeEventosDiarios();

			public override IReadOnlyList<EventoDiario> eventos => m_eventos;

			protected override bool OnAddEvento(EventoDiario evento)
			{
				return m_eventos.Add(evento);
			}

			protected override bool OnRemoverEvento(EventoDiario evento)
			{
				return m_eventos.Remove(evento);
			}

			public override void Sort()
			{
				m_eventos.Sort();
			}
		}

		[Serializable]
		public class DiariosAconteciendo : CollecionDeEventos<EventoDiario>
		{
			[SerializeField]
			private ListaDeEventosDiarios m_eventos = new ListaDeEventosDiarios();

			public override IList<EventoDiario> eventos => m_eventos;
		}

		[Serializable]
		public class DiariosHorarios : CollecionDeEventosActualizable<EventoDiarioHorario>
		{
			[SerializeField]
			private ListaDeEventosDiariosHorarios m_eventos = new ListaDeEventosDiariosHorarios();

			public override IReadOnlyList<EventoDiarioHorario> eventos => m_eventos;

			protected override bool OnAddEvento(EventoDiarioHorario evento)
			{
				return m_eventos.Add(evento);
			}

			protected override bool OnRemoverEvento(EventoDiarioHorario evento)
			{
				return m_eventos.Remove(evento);
			}

			public override void Sort()
			{
				m_eventos.Sort();
			}
		}

		[Serializable]
		public class DiariosHorariosAconteciendo : CollecionDeEventos<EventoDiarioHorario>
		{
			[SerializeField]
			private ListaDeEventosDiariosHorarios m_eventos = new ListaDeEventosDiariosHorarios();

			public override IList<EventoDiarioHorario> eventos => m_eventos;
		}

		[SerializeField]
		private Eventos m_eventos = new Eventos();

		[SerializeField]
		private EventosAconteciendo m_acontiecionedo = new EventosAconteciendo();

		public Eventos eventos => m_eventos;

		public EventosAconteciendo acontiecionedo => m_acontiecionedo;

		public bool isStared => base.isAwaken;

		public event CustomMonobehaviourEventHandler staring;

		public event CustomMonobehaviourEventHandler justStared;

		public event CustomMonobehaviourEventHandler stared;

		public void ManualStart()
		{
			ManualAwake();
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				if (!Singleton<TiempoDeJuego>.IsInScene)
				{
					Singleton<TiempoDeJuego>.TryIniciar();
				}
				TiempoDeJuego tiempoDeJuego = Singleton<TiempoDeJuego>.instance;
				tiempoDeJuego.justChanged += Instance_justChanged;
				m_eventos.unicos.Init(tiempoDeJuego, this, m_acontiecionedo.unicos);
				m_eventos.diarios.Init(tiempoDeJuego, this, m_acontiecionedo.diarios);
				m_eventos.horarios.Init(tiempoDeJuego, this, m_acontiecionedo.horarios);
				m_eventos.diariosHorarios.Init(tiempoDeJuego, this, m_acontiecionedo.diariosHorarios);
			}
		}

		protected override void Initiated()
		{
			base.Initiated();
			Actualizar();
		}

		protected override void Awaking()
		{
			base.Awaking();
			this.staring?.Invoke(this);
		}

		protected override void OnAwaked()
		{
			base.OnAwaked();
			this.justStared?.Invoke(this);
			this.justStared = null;
			this.stared?.Invoke(this);
			this.stared = null;
		}

		private void Instance_justChanged(TiempoDeJuego obj)
		{
			Actualizar();
		}

		public void Actualizar()
		{
			m_eventos.unicos.Actualizar();
			m_eventos.diarios.Actualizar();
			m_eventos.horarios.Actualizar();
			m_eventos.diariosHorarios.Actualizar();
		}

		public Evento Siguiente(out DateTime nextDateTime)
		{
			Evento next = null;
			nextDateTime = default(DateTime);
			DateTime tiempoActual = Singleton<TiempoDeJuego>.instance.tiempoActual;
			for (int i = 0; i < m_eventos.unicos.eventos.Count; i++)
			{
				EventoUnico eventoUnico = m_eventos.unicos.eventos[i];
				if (eventoUnico.StartDateTime > tiempoActual && (next == null || eventoUnico.StartDateTime < nextDateTime))
				{
					nextDateTime = eventoUnico.StartDateTime;
					next = eventoUnico;
				}
			}
			Siguiente(ref next, ref nextDateTime, tiempoActual, m_eventos.diarios.eventos);
			Siguiente(ref next, ref nextDateTime, tiempoActual, m_eventos.diariosHorarios.eventos);
			Siguiente(ref next, ref nextDateTime, tiempoActual, m_eventos.horarios.eventos);
			return next;
		}

		public static void Siguiente(ref Evento next, ref DateTime nextDateTime, DateTime current, IReadOnlyList<EventoTemporal> eventos)
		{
			for (int i = 0; i < eventos.Count; i++)
			{
				EventoTemporal eventoTemporal = eventos[i];
				DateTime dateTime = eventoTemporal.StartDateTime;
				if (current > dateTime)
				{
					dateTime = eventoTemporal.NextStartDateTime;
					if (dateTime < current)
					{
						throw new InvalidOperationException();
					}
				}
				if (dateTime > current && (next == null || dateTime < nextDateTime))
				{
					nextDateTime = dateTime;
					next = eventoTemporal;
				}
			}
		}

		public Coroutine AvanzarTiempoHastaSiguienteEvento()
		{
			if (Siguiente(out var nextDateTime) == null)
			{
				throw new InvalidOperationException();
			}
			Singleton<TiempoDeJuego>.instance.changeTimeTo_Flag = nextDateTime;
			return Singleton<TiempoDeJuego>.instance.ChangeTimeTo();
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (Singleton<TiempoDeJuego>.IsInScene)
			{
				Singleton<TiempoDeJuego>.instance.justChanged -= Instance_justChanged;
			}
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Avanzar Hasta Siguiente Evento",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			AvanzarTiempoHastaSiguienteEvento();
		}
	}
}
