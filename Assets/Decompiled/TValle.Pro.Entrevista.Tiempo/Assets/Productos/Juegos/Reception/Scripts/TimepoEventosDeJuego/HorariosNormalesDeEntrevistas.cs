using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego
{
	public class HorariosNormalesDeEntrevistas : Singleton<HorariosNormalesDeEntrevistas>
	{
		[SerializeField]
		private ListaDeEventosDiariosHorarios eventos = new ListaDeEventosDiariosHorarios
		{
			new EventoDiarioHorario
			{
				id = "MondayMorning",
				nombre = "Monday Morning",
				horaStart = 9,
				horaEnd = 11,
				startDay = DayOfWeek.Monday,
				endDay = DayOfWeek.Monday
			},
			new EventoDiarioHorario
			{
				id = "MondayAfternoon",
				nombre = "Monday Afternoon",
				horaStart = 15,
				horaEnd = 17,
				startDay = DayOfWeek.Monday,
				endDay = DayOfWeek.Monday
			},
			new EventoDiarioHorario
			{
				id = "TuesdayMorning",
				nombre = "Tuesday Morning",
				horaStart = 9,
				horaEnd = 11,
				startDay = DayOfWeek.Tuesday,
				endDay = DayOfWeek.Tuesday
			},
			new EventoDiarioHorario
			{
				id = "TuesdayAfternoon",
				nombre = "Tuesday Afternoon",
				horaStart = 15,
				horaEnd = 17,
				startDay = DayOfWeek.Tuesday,
				endDay = DayOfWeek.Tuesday
			},
			new EventoDiarioHorario
			{
				id = "WednesdayMorning",
				nombre = "Wednesday Morning",
				horaStart = 9,
				horaEnd = 11,
				startDay = DayOfWeek.Wednesday,
				endDay = DayOfWeek.Wednesday
			},
			new EventoDiarioHorario
			{
				id = "WednesdayAfternoon",
				nombre = "Wednesday Afternoon",
				horaStart = 15,
				horaEnd = 17,
				startDay = DayOfWeek.Wednesday,
				endDay = DayOfWeek.Wednesday
			},
			new EventoDiarioHorario
			{
				id = "ThursdayMorning",
				nombre = "Thursday Morning",
				horaStart = 9,
				horaEnd = 11,
				startDay = DayOfWeek.Thursday,
				endDay = DayOfWeek.Thursday
			},
			new EventoDiarioHorario
			{
				id = "ThursdayAfternoon",
				nombre = "Thursday Afternoon",
				horaStart = 15,
				horaEnd = 17,
				startDay = DayOfWeek.Thursday,
				endDay = DayOfWeek.Thursday
			},
			new EventoDiarioHorario
			{
				id = "FridayMorning",
				nombre = "Friday Morning",
				horaStart = 9,
				horaEnd = 11,
				startDay = DayOfWeek.Friday,
				endDay = DayOfWeek.Friday
			},
			new EventoDiarioHorario
			{
				id = "FridayAfternoon",
				nombre = "Friday Afternoon",
				horaStart = 15,
				horaEnd = 17,
				startDay = DayOfWeek.Friday,
				endDay = DayOfWeek.Friday
			},
			new EventoDiarioHorario
			{
				id = "SaturdayMorning",
				nombre = "Saturday Morning",
				horaStart = 9,
				horaEnd = 11,
				startDay = DayOfWeek.Saturday,
				endDay = DayOfWeek.Saturday
			}
		};

		[SerializeField]
		private ListaDeEventosDiarios m_eventosDiarios = new ListaDeEventosDiarios
		{
			new EventoDiario
			{
				id = "Monday",
				nombre = "Monday",
				showMessageOnStart = true,
				startDay = DayOfWeek.Monday,
				endDay = DayOfWeek.Monday
			},
			new EventoDiario
			{
				id = "Tuesday",
				nombre = "Tuesday",
				showMessageOnStart = true,
				startDay = DayOfWeek.Tuesday,
				endDay = DayOfWeek.Tuesday
			},
			new EventoDiario
			{
				id = "Wednesday",
				nombre = "Wednesday",
				showMessageOnStart = true,
				startDay = DayOfWeek.Wednesday,
				endDay = DayOfWeek.Wednesday
			},
			new EventoDiario
			{
				id = "Thursday",
				nombre = "Thursday",
				showMessageOnStart = true,
				startDay = DayOfWeek.Thursday,
				endDay = DayOfWeek.Thursday
			},
			new EventoDiario
			{
				id = "Friday",
				nombre = "Friday",
				showMessageOnStart = true,
				startDay = DayOfWeek.Friday,
				endDay = DayOfWeek.Friday
			},
			new EventoDiario
			{
				id = "Saturday",
				nombre = "Saturday",
				showMessageOnStart = true,
				startDay = DayOfWeek.Saturday,
				endDay = DayOfWeek.Saturday
			}
		};

		private HashSet<string> m_ultimasEntrevistasDelDiaEventoID = new HashSet<string>();

		public IReadOnlyList<EventoDiarioHorario> eventosDeEntrevistas => eventos;

		public IReadOnlyList<EventoDiario> eventosDiarios => m_eventosDiarios;

		protected override void Initiating()
		{
			base.Initiating();
		}

		protected override void InitData(bool esEditorTime)
		{
		}

		protected override void Awaking()
		{
			base.Awaking();
			esGlobal = false;
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			eventos.Sort();
			DayOfWeek? dayOfWeek = null;
			for (int num = eventos.Count - 1; num >= 0; num--)
			{
				EventoDiarioHorario eventoDiarioHorario = eventos[num];
				if (!dayOfWeek.HasValue || eventoDiarioHorario.endDay != dayOfWeek.Value)
				{
					dayOfWeek = eventoDiarioHorario.endDay;
					m_ultimasEntrevistasDelDiaEventoID.Add(eventoDiarioHorario.id);
				}
			}
			foreach (EventoDiarioHorario evento in eventos)
			{
				Singleton<EventosDeJuego>.instance.eventos.diariosHorarios.Add(evento, sortAfter: false);
			}
			Singleton<EventosDeJuego>.instance.eventos.diariosHorarios.Sort();
			foreach (EventoDiario eventosDiario in m_eventosDiarios)
			{
				Singleton<EventosDeJuego>.instance.eventos.diarios.Add(eventosDiario, sortAfter: false);
			}
			Singleton<EventosDeJuego>.instance.eventos.diarios.Sort();
		}

		public void SortEventos()
		{
			eventos.Sort();
		}

		public Evento SiguienteEntrevista(out DateTime nextDateTime)
		{
			Evento next = null;
			nextDateTime = default(DateTime);
			DateTime tiempoActual = Singleton<TiempoDeJuego>.instance.tiempoActual;
			EventosDeJuego.Siguiente(ref next, ref nextDateTime, tiempoActual, eventos);
			return next;
		}

		public Coroutine AvanzarTiempoHastaSiguienteEntrevista()
		{
			if (SiguienteEntrevista(out var nextDateTime) == null)
			{
				throw new InvalidOperationException();
			}
			Singleton<TiempoDeJuego>.instance.changeTimeTo_Flag = nextDateTime;
			return Singleton<TiempoDeJuego>.instance.ChangeTimeTo();
		}

		public IEnumerator AvanzarTiempoHastaSiguienteEntrevistaRutine()
		{
			if (SiguienteEntrevista(out var nextDateTime) == null)
			{
				throw new InvalidOperationException();
			}
			Singleton<TiempoDeJuego>.instance.changeTimeTo_Flag = nextDateTime;
			yield return Singleton<TiempoDeJuego>.instance.ChangeTimeToRoutine();
		}

		public void LoadAllEventos(List<EventoDiarioHorario> eventosResult)
		{
			eventosResult.AddRange(eventos);
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public void LoadAllEventos(int nivel, List<EventoDiarioHorario> eventosResult)
		{
			HashSet<EventoDiarioHorario> hashSet = new HashSet<EventoDiarioHorario>();
			for (int i = 0; i < eventos.Count; i++)
			{
				EventoDiarioHorario currentEvento = eventos[i];
				hashSet.Add(ObtenerEntrevistaEventoSegunNivel(nivel, currentEvento));
			}
			eventosResult.AddRange(hashSet);
		}

		public EventoDiarioHorario ObtenerCurrentEntrevistaEvento()
		{
			EventosDeJuego.DiariosHorariosAconteciendo diariosHorarios = Singleton<EventosDeJuego>.instance.acontiecionedo.diariosHorarios;
			for (int i = 0; i < diariosHorarios.eventos.Count; i++)
			{
				EventoDiarioHorario eventoDiarioHorario = diariosHorarios.eventos[i];
				if (eventos.Contains(eventoDiarioHorario))
				{
					return eventoDiarioHorario;
				}
			}
			return null;
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public EventoDiarioHorario ObtenerCurrentEntrevistaEvento(int nivel)
		{
			EventoDiarioHorario currentEvento = ObtenerCurrentEntrevistaEvento();
			return ObtenerEntrevistaEventoSegunNivel(nivel, currentEvento);
		}

		[Obsolete("solo va a haber una sola regla, todos los eventos usan pool de mondayMorning", true)]
		public EventoDiarioHorario ObtenerEntrevistaEventoSegunNivel(int nivel, EventoDiarioHorario currentEvento)
		{
			DateTime startDateTime = currentEvento.StartDateTime;
			string eventoID = ReglasDeHorariosSegunNivel.GetEventoID(nivel, startDateTime);
			return ObtenerEntrevistaEvento(eventoID);
		}

		public EventoDiarioHorario ObtenerEntrevistaSegunGrupoIndex(int grupoIndex)
		{
			string entrevistaIDFromGrupoIndex = HorariosNormalesDeEntrevistasIDs.GetEntrevistaIDFromGrupoIndex(grupoIndex);
			return ObtenerEntrevistaEvento(entrevistaIDFromGrupoIndex);
		}

		public EventoDiarioHorario ObtenerEntrevistaEvento(string id)
		{
			for (int i = 0; i < eventos.Count; i++)
			{
				EventoDiarioHorario eventoDiarioHorario = eventos[i];
				if (eventoDiarioHorario.id == id)
				{
					return eventoDiarioHorario;
				}
			}
			Debug.LogWarning("Event not found: " + id, this);
			return null;
		}

		public bool EsUltimaEntrevistaDelDia()
		{
			EventoDiarioHorario eventoDiarioHorario = ObtenerCurrentEntrevistaEvento();
			if (eventoDiarioHorario == null)
			{
				throw new ArgumentNullException("aconteciendo", "aconteciendo null reference.");
			}
			return m_ultimasEntrevistasDelDiaEventoID.Contains(eventoDiarioHorario.id);
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Avanzar Hasta Siguiente Entrevista",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			AvanzarTiempoHastaSiguienteEntrevista();
		}
	}
}
