using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.Base.Tiempo.Runtime.Eventos
{
	[MemoriaRelatedBehaviour]
	public abstract class EventosUnicosLocales<T_owner, T_event> : EventosUnicosLocales<T_owner, T_event, EventosLocales<T_event>, AconteciendoLocalmente<T_event>> where T_owner : MonoBehaviour, ICharacterGuardableToMemory where T_event : EventoUnico
	{
	}
	[MemoriaRelatedBehaviour]
	public abstract class EventosUnicosLocales<T_owner, T_event, T_Eventos, T_Aconteciendo> : AplicableCustomMonobehaviour where T_owner : MonoBehaviour, ICharacterGuardableToMemory where T_event : EventoUnico where T_Eventos : EventosLocales<T_event>, new() where T_Aconteciendo : AconteciendoLocalmente<T_event>, new()
	{
		[SerializeField]
		private T_Eventos m_eventos = new T_Eventos();

		[SerializeField]
		private T_Aconteciendo m_acontiecionedo = new T_Aconteciendo();

		[SerializeField]
		private T_owner m_owner;

		public T_owner owner => m_owner;

		protected abstract bool checkEndDateOnLoad { get; }

		protected abstract IJsonMemoryNode memoria { get; }

		public T_Eventos eventos => m_eventos;

		public T_Aconteciendo acontiecionedo => m_acontiecionedo;

		public static void SaveToMemory(T_event evento, IJsonMemoryNode allEventsMemory, UnityEngine.Object context)
		{
			EventoUnicoNoVolatil eventoUnicoNoVolatil = evento as EventoUnicoNoVolatil;
			if (eventoUnicoNoVolatil?.forceVolatil != true && eventoUnicoNoVolatil?.wasEnded != true)
			{
				if (EventoUnicoNoVolatil.IsCorrupted(eventoUnicoNoVolatil))
				{
					Debug.LogWarning("evento: " + eventoUnicoNoVolatil.id + " was corrupted.", context);
					return;
				}
				IJsonMemoryNode eventoMem = allEventsMemory.FindChildNotNull<IJsonMemoryNode>(evento.id);
				eventoUnicoNoVolatil?.GuardarAMemoria(eventoMem);
			}
		}

		protected abstract void ShowLoadingPanel(string msg);

		protected abstract void HideLoadingPanel();

		protected override void AwakeUnityEvent()
		{
			SetYieldStart();
			base.AwakeUnityEvent();
			m_owner = GetComponentInParent<T_owner>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			m_eventos.Init(Singleton<TiempoDeJuego>.instance, this, m_acontiecionedo);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			ShowLoadingPanel(" Events");
			while (!WasMemoryLoaded())
			{
				yield return null;
			}
			OnMemoryLoaded();
			yield return LoadFromMemoryRutine();
			ShowLoadingPanel(" Applying Events");
			yield return ActualizarRutine();
			Subscribe();
			HideLoadingPanel();
		}

		private void Subscribe()
		{
			if (Singleton<TiempoDeJuego>.IsInScene)
			{
				Singleton<TiempoDeJuego>.instance.justChanged += Instance_justChanged;
			}
			m_owner.memoryOnSave += M_owner_memoryOnSave;
			m_owner.memoryOnLoad += M_owner_memoryOnLoad;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<TiempoDeJuego>.IsInScene)
			{
				Singleton<TiempoDeJuego>.instance.justChanged -= Instance_justChanged;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_owner != null)
			{
				m_owner.memoryOnSave -= M_owner_memoryOnSave;
				m_owner.memoryOnLoad -= M_owner_memoryOnLoad;
			}
		}

		protected abstract bool WasMemoryLoaded();

		protected abstract void OnMemoryLoaded();

		public void Actualizar()
		{
			m_eventos.Actualizar();
		}

		public IEnumerator ActualizarRutine()
		{
			yield return m_eventos.ActualizarRutine();
		}

		public IEnumerator LoadFromMemoryRutine()
		{
			if (memoria == null)
			{
				yield break;
			}
			IAddRemoveEventosInternal<T_event> internalAddRemove = m_eventos;
			for (int num = m_eventos.eventos.Count - 1; num >= 0; num--)
			{
				T_event val = m_eventos.eventos[num];
				if (val is EventoUnicoNoVolatil)
				{
					internalAddRemove.RemoverInternal(val);
				}
			}
			ShowLoadingPanel(" Events From Memory");
			if (typeof(EventoUnicoNoVolatil).IsAssignableFrom(typeof(T_event)))
			{
				DateTime currentTime = Singleton<TiempoDeJuego>.instance.tiempoActual;
				int index = -1;
				foreach (IMemoryNode<string, string> child in memoria.children)
				{
					index++;
					IJsonMemoryNode jsonMemoryNode = memoria.FindChild<IJsonMemoryNode>(child.nodeID);
					if (jsonMemoryNode == null)
					{
						Debug.LogError("no se pudo cargar desde memoria evento: " + child.nodeID, this);
						continue;
					}
					if (EventoUnicoNoVolatil.IsCorrupted(jsonMemoryNode))
					{
						Debug.LogWarning("evento: " + child.nodeID + " was corrupted.", this);
						continue;
					}
					T_event val2 = ProducirInstanciaDesdeMemoria(jsonMemoryNode, child.nodeID);
					if (val2 == null)
					{
						Debug.LogException(new ArgumentNullException("evento", "evento null reference."), this);
						continue;
					}
					((val2 as EventoUnicoNoVolatil) ?? throw new ArgumentOutOfRangeException()).CargarDesdeMemoria(jsonMemoryNode, child.nodeID);
					bool flag = true;
					if (checkEndDateOnLoad && (!(currentTime >= val2.StartDateTime) || !(currentTime < val2.EndDateTime)))
					{
						flag = false;
					}
					if (flag)
					{
						internalAddRemove.AddInternal(val2, sortAfter: false);
					}
					if (index % 50 == 0)
					{
						yield return null;
					}
				}
				m_eventos.Sort();
			}
			HideLoadingPanel();
		}

		public void LoadFromMemory()
		{
			if (memoria == null)
			{
				return;
			}
			IAddRemoveEventosInternal<T_event> addRemoveEventosInternal = m_eventos;
			for (int num = m_eventos.eventos.Count - 1; num >= 0; num--)
			{
				T_event val = m_eventos.eventos[num];
				if (val is EventoUnicoNoVolatil)
				{
					addRemoveEventosInternal.RemoverInternal(val);
				}
			}
			if (!typeof(EventoUnicoNoVolatil).IsAssignableFrom(typeof(T_event)))
			{
				return;
			}
			DateTime tiempoActual = Singleton<TiempoDeJuego>.instance.tiempoActual;
			foreach (IMemoryNode<string, string> child in memoria.children)
			{
				IJsonMemoryNode jsonMemoryNode = memoria.FindChild<IJsonMemoryNode>(child.nodeID);
				if (jsonMemoryNode == null)
				{
					Debug.LogError("no se pudo cargar desde memoria evento: " + child.nodeID, this);
					continue;
				}
				if (EventoUnicoNoVolatil.IsCorrupted(jsonMemoryNode))
				{
					Debug.LogWarning("evento: " + child.nodeID + " was corrupted.", this);
					continue;
				}
				T_event val2 = ProducirInstanciaDesdeMemoria(jsonMemoryNode, child.nodeID);
				if (val2 == null)
				{
					Debug.LogException(new ArgumentNullException("evento", "evento null reference."), this);
					continue;
				}
				((val2 as EventoUnicoNoVolatil) ?? throw new ArgumentOutOfRangeException()).CargarDesdeMemoria(jsonMemoryNode, child.nodeID);
				bool flag = true;
				if (checkEndDateOnLoad && (!(tiempoActual >= val2.StartDateTime) || !(tiempoActual < val2.EndDateTime)))
				{
					flag = false;
				}
				if (flag)
				{
					addRemoveEventosInternal.AddInternal(val2, sortAfter: false);
				}
			}
			m_eventos.Sort();
		}

		protected abstract T_event ProducirInstanciaDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID);

		public void SaveToMemory()
		{
			if (memoria == null)
			{
				return;
			}
			memoria.ResetMemoria();
			foreach (T_event evento in m_eventos.eventos)
			{
				SaveToMemory(evento, memoria, this);
			}
		}

		[Obsolete("reemplazar por charater guardable", true)]
		private void Memoria_loaded(IMemoryNode<string, string> obj)
		{
			LoadFromMemory();
		}

		[Obsolete("reemplazar por charater guardable", true)]
		private void Memoria_saving(IMemoryNode<string, string> obj)
		{
			SaveToMemory();
		}

		private void M_owner_memoryOnLoad(object fromMemory, ICharacterGuardableToMemory character)
		{
			LoadFromMemory();
		}

		private void M_owner_memoryOnSave(object toMemory, ICharacterGuardableToMemory character)
		{
			SaveToMemory();
		}

		private void Instance_justChanged(TiempoDeJuego obj)
		{
			Actualizar();
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			SaveToMemory();
			LoadFromMemory();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Simular Save then Load"
			};
		}
	}
}
