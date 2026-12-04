using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Globales;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Genetica.Eventos
{
	[Obsolete("Now on, ther will be only a single pool", true)]
	public class ReorganizacionDePiscinasDelDomingo : AplicableCustomMonobehaviour
	{
		[SerializeField]
		private PiscinasDeEventosDeEntrevista m_PiscinasDeEventosDeEntrevista;

		[ReadOnlyUI]
		[SerializeField]
		private EventoDiario m_evento;

		[SerializeField]
		private ModificadorDeBool m_hidingLoadingUI;

		public bool activado = true;

		public event Action<ReorganizacionDePiscinasDelDomingo> reorganizando;

		public event Action<ReorganizacionDePiscinasDelDomingo> reorganizado;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_PiscinasDeEventosDeEntrevista == null)
			{
				m_PiscinasDeEventosDeEntrevista = GetComponent<PiscinasDeEventosDeEntrevista>();
				if (m_PiscinasDeEventosDeEntrevista == null)
				{
					throw new ArgumentNullException("m_PiscinasDeEventosDeEntrevista", "m_PiscinasDeEventosDeEntrevista null reference.");
				}
			}
			m_evento = new EventoDiario
			{
				endDay = DayOfWeek.Sunday,
				startDay = DayOfWeek.Sunday,
				id = "Evento_ReorganizacionPiscinas",
				nombre = "Reorganizacion de piscinas",
				showMessageOnStart = false
			};
			m_evento.stared += M_evento_stared;
			Singleton<EventosDeJuego>.instance.eventos.diarios.Add(m_evento, sortAfter: true);
			m_hidingLoadingUI = (Singleton<LoadingPanel>.IsInScene ? Singleton<LoadingPanel>.instance.hidingModificable.ObtenerModificadorNotNull(this) : null);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_hidingLoadingUI?.TryRemoverDeOwner();
		}

		private void M_evento_stared(Evento obj)
		{
			this.reorganizando?.Invoke(this);
			if (!activado)
			{
				Debug.Log("****Sunday Event Not Activated", this);
				return;
			}
			Debug.Log("****Sunday Event Stared", this);
			if (m_hidingLoadingUI != null)
			{
				m_hidingLoadingUI.valor.valor = false;
			}
			if (Singleton<LoadingPanel>.IsInScene)
			{
				Singleton<LoadingPanel>.instance.Update();
			}
			try
			{
				try
				{
					Singleton<PiscinasDeEventosDeEntrevista>.instance.LoadAllPares();
					Singleton<PiscinasReproduccionYReorganizacion>.instance.CheckReproduccionYReorganizacion((string id) => Singleton<PiscinasDeEventosDeEntrevista>.instance.ParcePiscinaIDToEventoID(id));
				}
				catch (Exception ex)
				{
					throw ex;
				}
				Debug.Log("-Re asignacion De Piscinas A Eventos", this);
				m_PiscinasDeEventosDeEntrevista.ReasignacionDePiscinasAEventos(puedeInstanciarNuevasPiscinasManagers: true);
			}
			catch (Exception ex2)
			{
				Debug.LogError("ERROR: Sunday Event", this);
				throw ex2;
			}
			finally
			{
				if (m_hidingLoadingUI != null)
				{
					m_hidingLoadingUI.valor.valor = true;
				}
				Debug.Log("****Sunday Event Ended", this);
				this.reorganizado?.Invoke(this);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Ejecutar Domingo Logic",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			M_evento_stared(m_evento);
		}
	}
}
