using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public abstract class Interaccion : AplicableBehaviour, IInteraccion, InteraccionAddingEvents, InteraccionEstado.InteractionCallBacks
	{
		[Serializable]
		public class StartConfig
		{
			public float duracionMod = 1f;

			public float velocidadMod = 1f;

			public float velocidadIn = 1f;

			public float velocidadOut = 1f;

			public InteraccionStartParamsModificadores modificadores => new InteraccionStartParamsModificadores
			{
				duracion = duracionMod,
				velocidadIn = velocidadIn * velocidadMod,
				velocidadOut = velocidadOut * velocidadMod
			};
		}

		private interface IArgs
		{
			void Poblar(Interaccion interaccion);

			void PoblarConParametros(Interaccion interaccion, InteraccionStartParams parametros);
		}

		[Serializable]
		public class Args : IClearable, IArgs
		{
			[ReadOnlyUI]
			[SerializeField]
			private Interaccion m_Interaccion;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_parametrosEsEmpty;

			[ReadOnlyUI]
			[SerializeField]
			private InteraccionStartParams m_parametros;

			public Interaccion interaccion => m_Interaccion;

			public bool parametrosEsEmpty => m_parametrosEsEmpty;

			public InteraccionStartParams parametros => m_parametros;

			protected virtual void OnCleared()
			{
			}

			protected virtual void OnPoblado()
			{
			}

			void IClearable.Clear()
			{
				m_Interaccion = null;
				m_parametros = default(InteraccionStartParams);
				m_parametrosEsEmpty = true;
				OnCleared();
			}

			void IArgs.Poblar(Interaccion interaccion)
			{
				m_Interaccion = interaccion;
				m_parametrosEsEmpty = true;
				OnPoblado();
			}

			void IArgs.PoblarConParametros(Interaccion interaccion, InteraccionStartParams parametros)
			{
				m_Interaccion = interaccion;
				m_parametros = parametros;
				m_parametrosEsEmpty = false;
				OnPoblado();
			}
		}

		[Serializable]
		public class AbortingArgs : Args
		{
			[ReadOnlyUI]
			[SerializeField]
			private bool m_aborted;

			public bool isAborted => m_aborted;

			public void Abort()
			{
				m_aborted = true;
			}

			protected override void OnCleared()
			{
				base.OnCleared();
				m_aborted = false;
			}
		}

		[SerializeField]
		[ReadOnlyUI]
		private int m_lastInteractionSystemID = -1;

		public bool printDebug;

		public bool loop;

		public StartConfig startConfig = new StartConfig();

		private AbortingArgs m_onPuedeEjecutarseArgs = new AbortingArgs();

		[SerializeField]
		protected InteraccionInfo m_datos = new InteraccionInfo();

		[SerializeField]
		protected InteraccionEstado m_currentEstado;

		private IInteraccionesDeCharacter m_owner;

		public InteraccionTryEjecutarHanlder tryEjecutarHandler;

		private InteractionCallBackHandler m_justBeforeEjecucionCallBack;

		public int lastInteractionSystemID => m_lastInteractionSystemID;

		public InteraccionInfo datosDeParesDeEfecctors => m_datos;

		public InteraccionEstado currentEstado => m_currentEstado;

		public bool algunaEstaEjecutandose => user?.AlgunaEstaInteractuando(m_datos, interactionLayer) ?? false;

		public bool ejecutandose => m_currentEstado.ejecutandose;

		public int interactionLayer => Tipo;

		public abstract int Tipo { get; }

		protected abstract bool detenerTodasDelMismoLayer { get; }

		public abstract IInteractionController user { get; }

		public IInteraccionesDeCharacter owner => m_owner;

		public sealed override string aplicarButtonString => "Ejecutar: interrumpiendo 10 seg";

		public event Action<Interaccion> checkingPuedeEjecutarse;

		public event InteraccionAbortHanlder onPuedeEjecutarse;

		public event InteraccionAbortHanlder checkObstacles;

		public event InteraccionAbortHanlder onPuedeEjecutarseConParametros;

		public event Action<Interaccion> checkedPuedeEjecutarse;

		public event Action<Interaccion> justAntesDeEjecutar;

		public event Action<Interaccion> comenzada;

		public event Action<Interaccion> justAntesDeDetener;

		public event Action<Interaccion> terminada;

		public event Action<Interaccion, IInteraccionesDeCharacter> addedTo;

		public event Action<Interaccion, IInteraccionesDeCharacter> removingFrom;

		public event Action<Interaccion, IInteraccionesDeCharacter> removedFrom;

		public bool EsperandoEjecutarse()
		{
			return m_currentEstado.EsperandoEjecucion();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_justBeforeEjecucionCallBack = justoAntesDeEjecutarse;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_datos.Init();
			m_currentEstado = new InteraccionEstado(m_datos, this, this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Detener();
		}

		public float ObtenerDuracionPorDefecto()
		{
			return m_datos.ObtenerDuracion();
		}

		public void Detener(bool force = false)
		{
			if ((algunaEstaEjecutandose || force) && (AntesDeDetenerse() || force))
			{
				this.justAntesDeDetener?.Invoke(this);
				m_currentEstado.DetenerTodos();
				if (printDebug)
				{
					MonoBehaviour.print("Interaccion " + base.name + " detenida.");
				}
				DespuesDeDetenerse();
			}
		}

		protected abstract bool AntesDeDetenerse();

		protected abstract void DespuesDeDetenerse();

		private bool ejecutar(IInteractionController CurrentUser, bool terminarDeInmediatoEjecutandosen)
		{
			bool num = CurrentUser.InteractuarTodos(m_currentEstado, terminarDeInmediatoEjecutandosen, m_justBeforeEjecucionCallBack);
			if (num)
			{
				DespuesDeEjecutarse(m_currentEstado.parametros);
			}
			if (printDebug)
			{
				MonoBehaviour.print("Interaccion " + base.name + " ejecutada.");
			}
			return num;
		}

		public bool EjecutarConHandler()
		{
			if (!base.isActiveAndEnabled)
			{
				return false;
			}
			if (tryEjecutarHandler == null)
			{
				return false;
			}
			if (!tryEjecutarHandler(this, out var prioridad, out var duracion, out var priConfig, out var velocidadMod, out var usarTransicionEntreInteracionesEnMismoLayerSiDisponible))
			{
				return false;
			}
			InteraccionStartParams parametros = new InteraccionStartParams(prioridad, duracion, priConfig, velocidadMod, velocidadMod, velocidadMod, usarTransicionEntreInteracionesEnMismoLayerSiDisponible);
			if (!puedeEjecutarseConParametros(parametros))
			{
				return false;
			}
			return Ejecutar(prioridad, duracion, priConfig, velocidadMod, velocidadMod, usarTransicionEntreInteracionesEnMismoLayerSiDisponible);
		}

		public void ForzarEjecucion(float duracion, float initialVelocidadInMod, float velocidadInMod, float velocidadOutMod, bool terminarDeInmediatoEjecutandosen, bool usarTransicionEntreInteracionesEnMismoLayerSiDisponible)
		{
			if (!base.isActiveAndEnabled)
			{
				throw new InvalidOperationException();
			}
			OnForzada();
			IInteractionController interactionController = user;
			if (interactionController == null)
			{
				throw new InvalidOperationException();
			}
			m_currentEstado.interactionLayer = interactionLayer;
			m_currentEstado.detenerDelMismoLayer = detenerTodasDelMismoLayer;
			InteraccionStartParams parametros = new InteraccionStartParams(int.MaxValue, duracion, ControllerPrioridadConfig.interrumpir, initialVelocidadInMod, velocidadInMod, velocidadOutMod, usarTransicionEntreInteracionesEnMismoLayerSiDisponible);
			m_currentEstado.parametros = parametros;
			m_currentEstado.parametrosModificadores = startConfig.modificadores;
			if (!ejecutar(interactionController, terminarDeInmediatoEjecutandosen))
			{
				Debug.LogError("No funciono ForzarEjecucion por alguna razon.");
			}
		}

		public bool EjecutarConEstadoActual()
		{
			if (!base.isActiveAndEnabled)
			{
				return false;
			}
			if (!puedeEjecutarseConParametros(m_currentEstado.parametros))
			{
				return false;
			}
			IInteractionController interactionController = user;
			if (interactionController == null)
			{
				return false;
			}
			return ejecutar(interactionController, terminarDeInmediatoEjecutandosen: false);
		}

		public bool EjecutarWhile<T_Args>(GlobalUpdater.UpdateType updateType, T_Args argumentos, Func<Interaccion, T_Args, bool> whileDelegate, float interval, int prioridad, float maxDuracion, ControllerPrioridadConfig priConfig, float velocidadMod = 1f)
		{
			if (!Ejecutar(prioridad, maxDuracion, priConfig, velocidadMod, velocidadMod, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				return false;
			}
			this.RemoveComponents<InteractionExecuteWhile>();
			base.gameObject.AddComponent<InteractionExecuteWhile>().Init(updateType, argumentos, whileDelegate, interval);
			return true;
		}

		public bool Ejecutar(int prioridad, float duracion, ControllerPrioridadConfig priConfig, float velocidadInMod, float velocidadOutMod, bool usarTransicionEntreInteracionesEnMismoLayerSiDisponible)
		{
			if (!base.isActiveAndEnabled)
			{
				return false;
			}
			InteraccionStartParams parametros = new InteraccionStartParams(prioridad, duracion, priConfig, velocidadInMod, velocidadInMod, velocidadOutMod, usarTransicionEntreInteracionesEnMismoLayerSiDisponible);
			if (!puedeEjecutarseConParametros(parametros))
			{
				return false;
			}
			IInteractionController interactionController = user;
			if (interactionController == null)
			{
				return false;
			}
			m_currentEstado.interactionLayer = interactionLayer;
			m_currentEstado.detenerDelMismoLayer = detenerTodasDelMismoLayer;
			m_currentEstado.parametros = parametros;
			m_currentEstado.parametrosModificadores = startConfig.modificadores;
			return ejecutar(interactionController, terminarDeInmediatoEjecutandosen: false);
		}

		public void EjecutarMaxPrioridadTiempoIndefinido()
		{
			Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: true);
		}

		public bool PuedeEjecutarseSinObstaculos()
		{
			if (!PuedeEjecutarse())
			{
				return false;
			}
			try
			{
				if (this.checkObstacles != null)
				{
					((IArgs)m_onPuedeEjecutarseArgs).Poblar(this);
					this.checkObstacles(m_onPuedeEjecutarseArgs, this);
				}
				return !m_onPuedeEjecutarseArgs.isAborted;
			}
			finally
			{
				((IClearable)m_onPuedeEjecutarseArgs).Clear();
			}
		}

		public bool PuedeEjecutarse()
		{
			try
			{
				if (!OnPuedeEjecutarse())
				{
					return false;
				}
				this.checkingPuedeEjecutarse?.Invoke(this);
				try
				{
					if (this.onPuedeEjecutarse != null)
					{
						((IArgs)m_onPuedeEjecutarseArgs).Poblar(this);
						this.onPuedeEjecutarse(m_onPuedeEjecutarseArgs, this);
					}
				}
				finally
				{
					this.checkedPuedeEjecutarse?.Invoke(this);
				}
				return !m_onPuedeEjecutarseArgs.isAborted;
			}
			finally
			{
				((IClearable)m_onPuedeEjecutarseArgs).Clear();
			}
		}

		private bool puedeEjecutarseConParametros(InteraccionStartParams parametros)
		{
			if (!PuedeEjecutarse())
			{
				return false;
			}
			try
			{
				if (!OnPuedeEjecutarseConParametros(parametros))
				{
					return false;
				}
				this.checkingPuedeEjecutarse?.Invoke(this);
				try
				{
					if (this.onPuedeEjecutarseConParametros != null)
					{
						((IArgs)m_onPuedeEjecutarseArgs).PoblarConParametros(this, parametros);
						this.onPuedeEjecutarseConParametros(m_onPuedeEjecutarseArgs, this);
					}
				}
				finally
				{
					this.checkedPuedeEjecutarse?.Invoke(this);
				}
				return !m_onPuedeEjecutarseArgs.isAborted;
			}
			finally
			{
				((IClearable)m_onPuedeEjecutarseArgs).Clear();
			}
		}

		protected virtual bool OnPuedeEjecutarse()
		{
			return true;
		}

		protected abstract void OnForzada();

		protected abstract bool OnPuedeEjecutarseConParametros(InteraccionStartParams parametros);

		protected abstract void JustoAntesDeEjecutarse(ref InteraccionStartParams parametros);

		protected abstract void DespuesDeEjecutarse(InteraccionStartParams parametros);

		private void justoAntesDeEjecutarse(int id, int layer, ref InteraccionStartParams parametros)
		{
			m_lastInteractionSystemID = id;
			this.justAntesDeEjecutar?.Invoke(this);
			JustoAntesDeEjecutarse(ref parametros);
		}

		public void FolloweOwnerCharacterPose(bool followScale)
		{
			if (owner?.character != null)
			{
				base.transform.SetPositionAndRotation(owner.character.posicion, owner.character.rotacion);
				if (followScale)
				{
					float escala = owner.character.escala;
					float num = base.transform.lossyScale.Escala();
					float num2 = base.transform.localScale.Escala() * (escala / num);
					base.transform.localScale = new Vector3(num2, num2, num2);
				}
			}
		}

		[Obsolete]
		private void ComienzaOrden(IInteractionOrden orden)
		{
			if (printDebug)
			{
				MonoBehaviour.print("Interaccion " + base.name + " comienza.");
			}
			Comienza();
			this.comenzada?.Invoke(this);
		}

		[Obsolete]
		private void TerminaOrden(IInteractionOrden orden)
		{
			if (printDebug)
			{
				MonoBehaviour.print("Interaccion " + base.name + " termina.");
			}
			this.terminada?.Invoke(this);
			Termina();
		}

		protected abstract void Comienza();

		protected abstract void Termina();

		protected override void OnAplicar()
		{
			base.OnAplicar();
			if (Ejecutar(int.MaxValue, 10f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (Ejecutar(int.MaxValue, 60f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			if (Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			if (Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: true))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Ejecutar: interrumpiendo 60 seg"
			};
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Ejecutar: interrumpiendo Permanente"
			};
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Transicionar: Permanente"
			};
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Detener"
			};
		}

		protected override void OnAplicar6()
		{
			base.OnAplicar6();
			Detener(force: true);
		}

		protected virtual void OnAdded(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
		}

		protected virtual void OnRemoved(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
		}

		void InteraccionAddingEvents.AddedTo(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			if (interaccionesDeCharacter == null)
			{
				throw new ArgumentNullException("interaccionesDeCharacter", "sominteraccionesDeCharactereObject null reference.");
			}
			m_owner = interaccionesDeCharacter;
			OnAdded(interaccionesDeCharacter);
			this.addedTo?.Invoke(this, interaccionesDeCharacter);
		}

		void InteraccionAddingEvents.RemovingFrom(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			this.removingFrom?.Invoke(this, m_owner);
		}

		void InteraccionAddingEvents.RemovedFrom(IInteraccionesDeCharacter interaccionesDeCharacter)
		{
			IInteraccionesDeCharacter interaccionesDeCharacter2 = m_owner;
			m_owner = null;
			OnRemoved(interaccionesDeCharacter2);
			this.removedFrom?.Invoke(this, interaccionesDeCharacter2);
		}

		void InteraccionEstado.InteractionCallBacks.InteraccionComienza()
		{
			if (printDebug)
			{
				MonoBehaviour.print("Interaccion " + base.name + " comienza.");
			}
			Comienza();
			this.comenzada?.Invoke(this);
		}

		void InteraccionEstado.InteractionCallBacks.InteraccionTermina()
		{
			if (printDebug)
			{
				MonoBehaviour.print("Interaccion " + base.name + " termina.");
			}
			this.terminada?.Invoke(this);
			Termina();
			if (loop)
			{
				EjecutarConEstadoActual();
			}
		}
	}
}
