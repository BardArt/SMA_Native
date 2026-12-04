using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public abstract class SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> : SessionDeEstimulo, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculador : ICalculadorDeEstimuloConCalculos, IActivable where TSelf : SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> where TResultWrapper : SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario>.ResultadoDeSession, IClearable, new() where T_TipoDeEstimuloSegundario : struct
	{
		private interface IResultado : IClearable
		{
			void Acumular(ICalculoDeEstimulo calculo, SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> productor);

			void SetEstado(ResultadoDeSessionBase.Estado stado);
		}

		[Serializable]
		public abstract class ResultadoDeSession : ResultadoDeSessionBase, IResultado, IClearable
		{
			protected TSelf m_parent;

			private Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> m_calculoAcumuladosDeCalculador = new Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado>();

			[SerializeReference]
			private List<ICalculoDeInteracionEstimulanteConEstado> m_calculosAcumulados = new List<ICalculoDeInteracionEstimulanteConEstado>();

			public IReadOnlyList<ICalculoDeInteracionEstimulanteConEstado> calculosAcumulados => m_calculosAcumulados;

			public virtual void Init(TSelf parent)
			{
				m_parent = parent;
			}

			protected virtual void OnPropiaInstanciaCreada(ICalculoDeEstimulo creada)
			{
			}

			protected void Acumular(ICalculoDeEstimulo calculo, SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> productor)
			{
				if (calculo == null)
				{
					throw new ArgumentNullException("calculo", "calculo null reference.");
				}
				if (productor.emocion == null)
				{
					throw new ArgumentNullException("productor.emocion", "productor.emocion null reference.");
				}
				if (!TryGetCalculoResultSegunCalculador(calculo, out var resultado))
				{
					Debug.LogError("Todos los calculos deberian ser compatibles");
					return;
				}
				m_parent.Acumuladondo((TResultWrapper)this, resultado, calculo);
				if (resultado.emocion == null)
				{
					(calculo as ICopiableA).CopiarA(resultado);
				}
				else
				{
					resultado.emocion = productor.emocion;
					if (calculo is ICalculoDeEstimuloDeParteEstimulante)
					{
						(resultado as ICalculoDeEstimuloDeParteEstimulante).estimulanteParte = (calculo as ICalculoDeEstimuloDeParteEstimulante).estimulanteParte;
					}
					IConvinable obj = (IConvinable)resultado;
					if (!obj.Convinable(calculo))
					{
						throw new NotSupportedException("calculos no son convinables");
					}
					obj.Convinar(calculo);
					ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante = resultado;
					ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante2 = (ICalculoDeInteracionEstimulante)calculo;
					calculoDeInteracionEstimulante.estimuloBasico.ClearIgnorandoPartesEstimuladas();
					calculoDeInteracionEstimulante2.estimuloBasico.CopiarA(calculoDeInteracionEstimulante.estimuloBasico, convinarPartesEstimuladas: true);
					if (calculoDeInteracionEstimulante2.estimuloBasico.tieneCopiaInvertida)
					{
						calculoDeInteracionEstimulante.estimuloInvertidoBasico.ClearIgnorandoPartesEstimuladas();
						calculoDeInteracionEstimulante2.estimuloInvertidoBasico.CopiarA(calculoDeInteracionEstimulante.estimuloInvertidoBasico, convinarPartesEstimuladas: true);
					}
				}
				resultado.producidoPorSegundario = calculo.producidoPor;
				resultado.producidoPor = productor;
				if (!m_calculosAcumulados.Contains(resultado))
				{
					m_calculosAcumulados.Add(resultado);
				}
				m_parent.Acumulado((TResultWrapper)this, resultado, calculo);
				OnAcumulado(calculo, resultado, productor);
			}

			private bool TryGetCalculoResultSegunCalculador(ICalculoDeEstimulo calculo, out ICalculoDeInteracionEstimulanteConEstado resultado)
			{
				resultado = null;
				ICalculadorDeEstimuloConCalculos calculadorDeEstimuloConCalculos = (calculo.producidoPorSegundario as ICalculadorDeEstimuloConCalculos) ?? (calculo.producidoPor as ICalculadorDeEstimuloConCalculos);
				if (calculadorDeEstimuloConCalculos == null)
				{
					Debug.LogError("Todos los calculos deberian ser compatibles");
					return false;
				}
				if (!m_calculoAcumuladosDeCalculador.TryGetValue(calculadorDeEstimuloConCalculos, out resultado))
				{
					if (calculadorDeEstimuloConCalculos.TryInstantiateCalculoBase(out var calculo2) && calculo2 is ICopiableA && calculo2 is ICalculoDeInteracionEstimulanteConEstado && calculo2 is IClearable)
					{
						resultado = (ICalculoDeInteracionEstimulanteConEstado)calculo2;
						m_calculoAcumuladosDeCalculador.Add(calculadorDeEstimuloConCalculos, resultado);
						((IClearable)resultado).Clear();
						OnPropiaInstanciaCreada(resultado);
					}
					else
					{
						Debug.LogError("Todos los calculos deberian ser compatibles");
					}
				}
				return resultado != null;
			}

			protected virtual void OnCleared()
			{
			}

			protected virtual void OnAcumulado(ICalculoDeEstimulo calculo, ICalculoDeEstimulo acumulado, SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> productor)
			{
			}

			protected override void Clear()
			{
				base.Clear();
				for (int i = 0; i < m_calculosAcumulados.Count; i++)
				{
					ICalculoDeInteracionEstimulanteConEstado calculoDeInteracionEstimulanteConEstado = m_calculosAcumulados[i];
					calculoDeInteracionEstimulanteConEstado?.estimuloBasico?.Clear();
					calculoDeInteracionEstimulanteConEstado?.estimuloInvertidoBasico?.Clear();
					((IClearable)calculoDeInteracionEstimulanteConEstado).Clear();
				}
				m_calculosAcumulados.Clear();
				OnCleared();
			}

			void IResultado.Acumular(ICalculoDeEstimulo calculo, SessionDeCalculosDeEstimuloPromiscua<TCalculador, TSelf, TResultWrapper, T_TipoDeEstimuloSegundario> productor)
			{
				Acumular(calculo, productor);
			}

			void IClearable.Clear()
			{
				Clear();
			}

			void IResultado.SetEstado(Estado stado)
			{
				TipoDeCalculoDeEstimulo tipo = TipoDeCalculoDeEstimulo.None;
				float num = 1f;
				switch (stado)
				{
				case Estado.fuera:
					tipo = TipoDeCalculoDeEstimulo.None;
					num = 0f;
					break;
				case Estado.comenzando:
					tipo = TipoDeCalculoDeEstimulo.sesionComienza;
					num = 10f;
					break;
				case Estado.activa:
					tipo = TipoDeCalculoDeEstimulo.sesionEnCurso;
					num = 1.5f;
					break;
				case Estado.terminando:
					tipo = TipoDeCalculoDeEstimulo.sesionTermina;
					num = 15f;
					break;
				}
				m_estado = stado;
				for (int i = 0; i < m_calculosAcumulados.Count; i++)
				{
					ICalculoDeInteracionEstimulanteConEstado calculoDeInteracionEstimulanteConEstado = m_calculosAcumulados[i];
					calculoDeInteracionEstimulanteConEstado.tipo = tipo;
					(calculoDeInteracionEstimulanteConEstado as ICalculoDeEstimuloPrioridadModificable).prioridadMod = num;
				}
			}
		}

		[SerializeField]
		[ReadOnlyUI]
		private bool m_enSession;

		[SerializeField]
		[ReadOnlyUI]
		private float m_duracionDebug;

		[SerializeField]
		private bool debugPrint;

		private float? m_tiempoDeInicioDeSession;

		private float? m_tiempoDelPrimerEstimulo;

		private float? m_tiempoDelUltimoEstimulo;

		public Action<TSelf> sessionStared;

		public Action<TSelf> sessionStayed;

		public Action<TSelf> sessionEnded;

		[SerializeField]
		[ReadOnlyUI]
		private TCalculador calculador;

		[SerializeField]
		private TResultWrapper m_result = new TResultWrapper();

		private List<ICalculoDeEstimulo> m_calculosTemp = new List<ICalculoDeEstimulo>();

		[Obsolete("", true)]
		public bool estimuloExisteEnFrame
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		[Obsolete("", true)]
		ICalculoDeEstimulo ICalculadorDeEstimuloConCalculos.calculoMasFuerteBase => null;

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil => current.calculosAcumulados.Count;

		public int cantidadDeCalculosEnFrame => current.calculosAcumulados.Count;

		public bool enSession => m_enSession;

		public float duracion
		{
			get
			{
				if (!m_tiempoDeInicioDeSession.HasValue)
				{
					return 0f;
				}
				return Time.time - m_tiempoDeInicioDeSession.Value;
			}
		}

		public abstract TipoDeCalculadorDeEstimulo tipo { get; }

		public abstract T_TipoDeEstimuloSegundario tipoDeEstimuloSegundario { get; }

		public TResultWrapper current => m_result;

		public Emocion emo => emocion;

		double ICalculadorDeEstimulo.prioridad => m_prioridad * ObtenerPrioridad() * Emocion.APrioridad(emocion);

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			return current.calculosAcumulados[index];
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(index);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			calculador = LoadCalculador();
			if (calculador == null)
			{
				throw new ArgumentNullException("calculador", "calculador null reference.");
			}
		}

		protected virtual TCalculador LoadCalculador()
		{
			return base.transform.parent.GetComponentInParent<TCalculador>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_result.Init((TSelf)this);
		}

		protected override void OnEmocionesUpdating()
		{
			if (Application.isEditor)
			{
				m_duracionDebug = 0f;
			}
			IResultado result = m_result;
			if (!m_enSession)
			{
				m_result.Clear();
				if (SessionPuedeComenzar(out var calculo))
				{
					m_enSession = true;
					m_tiempoDeInicioDeSession = Time.time;
					result.Acumular(calculo, this);
					result.SetEstado(ResultadoDeSessionBase.Estado.comenzando);
					onSesionStart();
				}
				return;
			}
			if (SessionFinaliza())
			{
				m_enSession = false;
				m_tiempoDeInicioDeSession = null;
				result.SetEstado(ResultadoDeSessionBase.Estado.terminando);
				onSesionEnd();
				return;
			}
			ICalculoDeEstimulo calculo2 = null;
			if (calculador.activado && calculador.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil > 0 && AlgunCalculoAcumulable(out calculo2))
			{
				result.Acumular(calculo2, this);
				if (debugPrint)
				{
					MonoBehaviour.print(" sesion " + base.name + " de calculador " + calculador.name + " ha acumulado");
				}
			}
			result.SetEstado(ResultadoDeSessionBase.Estado.activa);
			onSesionStay(calculo2);
			if (Application.isEditor)
			{
				m_duracionDebug = duracion;
			}
		}

		private bool SessionPuedeComenzar(out ICalculoDeEstimulo calculo)
		{
			calculo = null;
			if (m_enSession)
			{
				throw new InvalidOperationException();
			}
			if (!calculador.activado || calculador.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil == 0)
			{
				m_tiempoDelPrimerEstimulo = null;
				return false;
			}
			if (!AlgunCalculoAcumulable(out calculo))
			{
				m_tiempoDelPrimerEstimulo = null;
				return false;
			}
			if (!m_tiempoDelPrimerEstimulo.HasValue)
			{
				m_tiempoDelPrimerEstimulo = Time.time;
				if (base.baseConfig.tiempoNecesarioParaComenzarSession > 0f)
				{
					return false;
				}
			}
			if (Time.time - m_tiempoDelPrimerEstimulo.Value >= base.baseConfig.tiempoNecesarioParaComenzarSession)
			{
				m_tiempoDelPrimerEstimulo = null;
				return true;
			}
			return false;
		}

		private bool SessionFinaliza()
		{
			if (!m_enSession)
			{
				throw new InvalidOperationException();
			}
			if (!m_tiempoDeInicioDeSession.HasValue)
			{
				throw new InvalidOperationException();
			}
			if (Time.time - m_tiempoDeInicioDeSession.Value >= base.baseConfig.maximoTiempoDeDuracion)
			{
				m_tiempoDelUltimoEstimulo = null;
				return true;
			}
			if (!calculador.activado || calculador.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil == 0 || !AlgunCalculoAcumulable(out var _))
			{
				if (!m_tiempoDelUltimoEstimulo.HasValue)
				{
					m_tiempoDelUltimoEstimulo = Time.time;
					return false;
				}
				if (Time.time - m_tiempoDelUltimoEstimulo.Value >= base.baseConfig.maximoTiempoDeInactividadParaTerminarSesion)
				{
					m_tiempoDelUltimoEstimulo = null;
					return true;
				}
				return false;
			}
			m_tiempoDelUltimoEstimulo = Time.time;
			return false;
		}

		private bool AlgunCalculoAcumulable(out ICalculoDeEstimulo calculo)
		{
			try
			{
				for (int i = 0; i < calculador.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil; i++)
				{
					m_calculosTemp.Add(calculador.GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(i));
				}
				return AlgunCalculoAcumulable(m_calculosTemp, out calculo);
			}
			finally
			{
				m_calculosTemp.Clear();
			}
		}

		protected virtual bool AlgunCalculoAcumulable(List<ICalculoDeEstimulo> calculos, out ICalculoDeEstimulo calculo)
		{
			for (int i = 0; i < m_calculosTemp.Count; i++)
			{
				ICalculoDeEstimulo calculoDeEstimulo = m_calculosTemp[i];
				if (CalculoEsAcumulable(calculoDeEstimulo))
				{
					calculo = calculoDeEstimulo;
					return true;
				}
			}
			calculo = null;
			return false;
		}

		protected bool CalculoEsAcumulable(ICalculoDeEstimulo calculo)
		{
			if (calculo == null)
			{
				return false;
			}
			if (!EsAcumulable(calculo))
			{
				return false;
			}
			if (!CalculoEsDeTipoEnumerable(tipoDeEstimuloSegundario, calculo))
			{
				return false;
			}
			return true;
		}

		protected abstract double ObtenerPrioridad();

		protected abstract bool CalculoEsDeTipoEnumerable(T_TipoDeEstimuloSegundario tipoDeEstimuloSegundario, ICalculoDeEstimulo calculo);

		protected abstract bool EsAcumulable(ICalculoDeEstimulo calculo);

		protected abstract void Acumuladondo(TResultWrapper resultado, ICalculoDeEstimulo resultadoAcumulado, ICalculoDeEstimulo acumulando);

		protected abstract void Acumulado(TResultWrapper resultado, ICalculoDeEstimulo resultadoAcumulado, ICalculoDeEstimulo acumulando);

		private void onSesionStart()
		{
			if (debugPrint)
			{
				MonoBehaviour.print(" sesion " + base.name + " de calculador " + calculador.name + " ha comenzado");
			}
			OnSesionStarted();
			sessionStared?.Invoke((TSelf)this);
		}

		private void onSesionStay(ICalculoDeEstimulo acumulable)
		{
			if (debugPrint)
			{
				MonoBehaviour.print(" sesion: " + base.name + " de cal: " + calculador.name + " stay. Acu: " + (acumulable as ICalculoDeEstimuloGenerando)?.estimuloGeneradoEnFrame);
			}
			OnSesionStayed();
			sessionStayed?.Invoke((TSelf)this);
		}

		private void onSesionEnd()
		{
			if (debugPrint)
			{
				MonoBehaviour.print(" sesion " + base.name + " de calculador " + calculador.name + " ha terminado");
			}
			OnSesionEnded();
			sessionEnded?.Invoke((TSelf)this);
		}

		protected abstract void OnSesionStarted();

		protected abstract void OnSesionStayed();

		protected abstract void OnSesionEnded();

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			return calculador.TryInstantiateCalculoBase(out calculo);
		}

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
