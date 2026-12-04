using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Mensajes;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	public abstract class CollecionDeEventosActualizable<T> : IAddRemoveEventosInternal<T> where T : Evento
	{
		[NonSerialized]
		private bool m_isInit;

		[NonSerialized]
		private TiempoDeJuego tiempoDeJuego;

		[NonSerialized]
		private IComponentStartable m_owner;

		[NonSerialized]
		protected CollecionDeEventos<T> aconteciendo;

		public abstract IReadOnlyList<T> eventos { get; }

		public IComponentStartable owner => m_owner;

		public void Init(TiempoDeJuego tiempoDeJuego, IComponentStartable Owner, CollecionDeEventos<T> aconteciendo)
		{
			if (aconteciendo == null)
			{
				throw new ArgumentNullException("aconteciendo", "aconteciendo null reference.");
			}
			if (tiempoDeJuego == null)
			{
				throw new ArgumentNullException("tiempoDeJuego", "tiempoDeJuego null reference.");
			}
			if (Owner == null)
			{
				throw new ArgumentNullException("Owner", "Owner null reference.");
			}
			this.tiempoDeJuego = tiempoDeJuego;
			this.aconteciendo = aconteciendo;
			m_owner = Owner;
			m_isInit = true;
		}

		public bool AddDEBUG(T evento, Stopwatch OnAddEventoTotal, Stopwatch ActualizarEventoTotal, Stopwatch SortTotal)
		{
			OnAddEventoTotal.Start();
			bool num = OnAddEvento(evento);
			OnAddEventoTotal.Stop();
			if (num)
			{
				ActualizarEventoTotal.Start();
				ActualizarEvento(evento, removiendo: false);
				ActualizarEventoTotal.Stop();
				SortTotal.Start();
				Sort();
				SortTotal.Stop();
				return true;
			}
			return false;
		}

		bool IAddRemoveEventosInternal<T>.AddInternal(T evento, bool sortAfter)
		{
			if (OnAddEvento(evento))
			{
				ActualizarEvento(evento, removiendo: false);
				if (sortAfter)
				{
					Sort();
				}
				return true;
			}
			return false;
		}

		bool IAddRemoveEventosInternal<T>.RemoverInternal(T evento)
		{
			if (OnRemoverEvento(evento))
			{
				ActualizarEvento(evento, removiendo: true);
				return true;
			}
			return false;
		}

		public bool Add(T evento, bool sortAfter)
		{
			if (!owner.isStared)
			{
				UnityEngine.Debug.LogError("Events added before starting the component may cause problems");
			}
			return ((IAddRemoveEventosInternal<T>)this).AddInternal(evento, sortAfter);
		}

		public bool Remover(T evento)
		{
			if (!owner.isStared)
			{
				UnityEngine.Debug.LogError("Events removed before starting the component may cause problems");
			}
			return ((IAddRemoveEventosInternal<T>)this).RemoverInternal(evento);
		}

		protected abstract bool OnAddEvento(T evento);

		protected abstract bool OnRemoverEvento(T evento);

		public void Actualizar()
		{
			if (!m_isInit)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < eventos.Count; i++)
			{
				T evento = eventos[i];
				ActualizarEvento(evento, removiendo: false);
			}
		}

		public IEnumerator ActualizarRutine()
		{
			if (!m_isInit)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < eventos.Count; i++)
			{
				T evento = eventos[i];
				ActualizarEvento(evento, removiendo: false);
				if (i % 50 == 0)
				{
					yield return null;
				}
			}
		}

		private void ActualizarEvento(T evento, bool removiendo)
		{
			DateTime tiempoActual = tiempoDeJuego.tiempoActual;
			if (tiempoActual >= evento.StartDateTime && tiempoActual < evento.EndDateTime)
			{
				if (removiendo)
				{
					if (aconteciendo.eventos.Contains(evento))
					{
						OnEventEnd(evento);
					}
				}
				else if (!aconteciendo.eventos.Contains(evento))
				{
					OnEventStart(evento);
				}
				else
				{
					OnEventStay(evento);
				}
			}
			else if (aconteciendo.eventos.Contains(evento))
			{
				OnEventEnd(evento);
			}
		}

		public abstract void Sort();

		private void OnEventStart(T evento)
		{
			aconteciendo.eventos.Add(evento);
			if (evento.showMessageOnStart && Singleton<MensajesDeEventos>.IsInScene)
			{
				MensajesDeEventosController broadcaster = MensajesDeEventos.broadcaster;
				Func<string> msg = () => (evento.mainMsg != null) ? evento.mainMsg(evento) : evento.nombre;
				Func<string> subMsg = () => (evento.subMsg != null) ? evento.subMsg(evento) : string.Empty;
				broadcaster.Mostrar(MensajesDeEventos.Tipo.main, msg, 1f, ControllerPrioridadConfig.interrumpir, int.MaxValue, subMsg, 3f, 0.333f);
			}
			((IEventoCallBacks)evento).Stared(m_owner as Component);
		}

		private void OnEventStay(T evento)
		{
			((IEventoCallBacks)evento).Stayed();
		}

		private void OnEventEnd(T evento)
		{
			aconteciendo.eventos.Remove(evento);
			((IEventoCallBacks)evento).Ended();
		}
	}
}
