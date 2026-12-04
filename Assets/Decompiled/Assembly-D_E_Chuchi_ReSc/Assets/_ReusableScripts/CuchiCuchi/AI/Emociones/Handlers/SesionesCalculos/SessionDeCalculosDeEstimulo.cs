using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public abstract class SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable> : SessionDeEstimulo, ICalculadorDeEstimulo<TCalculoResult>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeSessionDeTipoConResultado<TCalculoResult, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable>, ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable>, ICalculadorDeSession, ICalculadorDeSessionConResultadoDeCalculosDeEstimulo<TCalculoResult, TEstimulo>, ICalculadorDeSessionConResultado<TCalculoResult, TEstimulo>, ICalculadorDeSessionDeCalculosDeEstimulo<TEstimulo> where TCalculador : ICalculadorDeEstimulo<TCalculoResult>, IActivable where TCalculoResult : ICalculoDeEstimulo<TEstimulo>, ICalculoDeEstimuloGenerando, IConvinable, IClearable, ICopiableA, ICalculoDeEstimuloDeParteEstimulante, ICalculoDeEstimuloPrioridadModificable, new() where TSelf : SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable> where TResultWrapper : SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable>.ResultadoDeSession, IClearable, new() where TEstimulo : InteracionEstimulanteBasica where T_TipoDeEstimuloEnumerable : struct where T_DireccionDeEstimuloEnumerable : struct
	{
		private interface IResultado : IClearable
		{
			void Acumular(TCalculoResult calculo, SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable> productor);

			void SetEstado(ResultadoDeSessionBase.Estado stado);
		}

		public abstract class ResultadoDeSession : ResultadoDeSessionBase, IResultado, IClearable
		{
			protected TSelf m_parent;

			[SerializeField]
			private TCalculoResult m_calculoAcumulado;

			public TCalculoResult calculoAcumulado => m_calculoAcumulado;

			public virtual void Init(TSelf parent)
			{
				m_parent = parent;
				m_calculoAcumulado = new TCalculoResult();
				OnPropiaInstanciaCreada(m_calculoAcumulado);
			}

			protected virtual void OnPropiaInstanciaCreada(TCalculoResult creada)
			{
			}

			protected void Acumular(TCalculoResult calculo, SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable> productor)
			{
				if (calculo == null)
				{
					throw new ArgumentNullException("calculo", "calculo null reference.");
				}
				if (productor.emocion == null)
				{
					throw new ArgumentNullException("productor.emocion", "productor.emocion null reference.");
				}
				m_parent.Acumuladondo((TResultWrapper)this, m_calculoAcumulado, calculo);
				if (m_calculoAcumulado.emocion == null)
				{
					object result = m_calculoAcumulado;
					calculo.CopiarA(result);
				}
				else
				{
					ref TCalculoResult reference = ref m_calculoAcumulado;
					Emocion emocion = productor.emocion;
					reference.emocion = emocion;
					ref TCalculoResult reference2 = ref m_calculoAcumulado;
					object other = calculo;
					if (!reference2.Convinable(other))
					{
						throw new NotSupportedException("calculos no son convinables");
					}
					ref TCalculoResult reference3 = ref m_calculoAcumulado;
					object other2 = calculo;
					reference3.Convinar(other2);
					m_calculoAcumulado.estimulo.ClearIgnorandoPartesEstimuladas();
					calculo.estimulo.CopiarA(m_calculoAcumulado.estimulo, convinarPartesEstimuladas: true);
					if (calculo.estimulo.tieneCopiaInvertida)
					{
						m_calculoAcumulado.estimuloInvertido.ClearIgnorandoPartesEstimuladas();
						calculo.estimuloInvertido.CopiarA(m_calculoAcumulado.estimuloInvertido, convinarPartesEstimuladas: true);
					}
				}
				ref TCalculoResult reference4 = ref m_calculoAcumulado;
				ICalculadorDeEstimulo producidoPor = calculo.producidoPor;
				reference4.producidoPorSegundario = producidoPor;
				m_calculoAcumulado.producidoPor = productor;
				m_parent.Acumulado((TResultWrapper)this, m_calculoAcumulado, calculo);
				OnAcumulado(calculo, productor);
			}

			protected virtual void OnCleared()
			{
			}

			protected virtual void OnAcumulado(TCalculoResult calculo, SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable> productor)
			{
			}

			protected override void Clear()
			{
				base.Clear();
				m_calculoAcumulado?.estimulo?.Clear();
				m_calculoAcumulado?.estimuloInvertido?.Clear();
				m_calculoAcumulado?.Clear();
				OnCleared();
			}

			void IResultado.Acumular(TCalculoResult calculo, SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable> productor)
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
				m_calculoAcumulado.tipo = tipo;
				m_calculoAcumulado.prioridadMod = num;
			}
		}

		[SerializeField]
		[ReadOnlyUI]
		private TCalculador calculador;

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
		private TResultWrapper m_result = new TResultWrapper();

		[Obsolete("Cooldown para acumulacion daña la cantidad total de estimulacion de la session", true)]
		private CoolDown m_coolDownAcumular;

		private List<TCalculoResult> m_calculosTemp = new List<TCalculoResult>();

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil
		{
			get
			{
				if (!estimuloExisteEnFrame)
				{
					return 0;
				}
				return 1;
			}
		}

		public int cantidadDeCalculosEnFrame
		{
			get
			{
				if (!estimuloExisteEnFrame)
				{
					return 0;
				}
				return 1;
			}
		}

		public TCalculoResult resultado => m_result.calculoAcumulado;

		public ICalculoDeEstimulo<TEstimulo> calculoDeEstimulo => m_result.calculoAcumulado;

		double ICalculadorDeEstimulo.prioridad => m_prioridad * ObtenerPrioridad() * Emocion.APrioridad(emocion);

		[Obsolete("", true)]
		TCalculoResult ICalculadorDeEstimulo<TCalculoResult>.calculoMasFuerte => m_result.calculoAcumulado;

		[Obsolete("", true)]
		ICalculoDeEstimulo ICalculadorDeEstimuloConCalculos.calculoMasFuerteBase => m_result.calculoAcumulado;

		Emocion ICalculadorDeEstimulo.emo => emocion;

		[Obsolete("", true)]
		bool ICalculadorDeEstimuloConCalculos.estimuloExisteEnFrame => estimuloExisteEnFrame;

		protected bool estimuloExisteEnFrame => m_result.estado != ResultadoDeSessionBase.Estado.fuera;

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

		public abstract T_TipoDeEstimuloEnumerable tipoDeEstimuloEnumerableV2 { get; }

		public abstract T_DireccionDeEstimuloEnumerable direccionDeEstimuloEnumerableV2 { get; }

		public TResultWrapper current => m_result;

		public TCalculoResult GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return (TCalculoResult)GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(index);
		}

		public TCalculoResult GetCalculoEnFrame(int index)
		{
			return (TCalculoResult)GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(index);
		}

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			if (!estimuloExisteEnFrame)
			{
				return default(TCalculoResult);
			}
			if (index == 0)
			{
				return m_result.calculoAcumulado;
			}
			return default(TCalculoResult);
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(index);
		}

		void ICalculadorDeEstimulo<TCalculoResult>.GetCalculosDelMasFuerteAlMasDebil(IList<TCalculoResult> resultado)
		{
			resultado.Add(m_result.calculoAcumulado);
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
			return GetComponentInParent<TCalculador>();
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
			TCalculoResult calculo2 = default(TCalculoResult);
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

		private bool SessionPuedeComenzar(out TCalculoResult calculo)
		{
			calculo = default(TCalculoResult);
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

		private bool AlgunCalculoAcumulable(out TCalculoResult calculo)
		{
			try
			{
				for (int i = 0; i < calculador.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil; i++)
				{
					m_calculosTemp.Add(calculador.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(i));
				}
				return AlgunCalculoAcumulable(m_calculosTemp, out calculo);
			}
			finally
			{
				m_calculosTemp.Clear();
			}
		}

		protected virtual bool AlgunCalculoAcumulable(List<TCalculoResult> calculos, out TCalculoResult calculo)
		{
			for (int i = 0; i < m_calculosTemp.Count; i++)
			{
				TCalculoResult val = m_calculosTemp[i];
				if (CalculoEsAcumulable(val))
				{
					calculo = val;
					return true;
				}
			}
			calculo = default(TCalculoResult);
			return false;
		}

		protected bool CalculoEsAcumulable(TCalculoResult calculo)
		{
			if (calculo == null)
			{
				return false;
			}
			if (!CalculoEsDeTipoEnumerable(tipoDeEstimuloEnumerableV2, direccionDeEstimuloEnumerableV2, calculo))
			{
				return false;
			}
			return EsAcumulable(calculo);
		}

		protected abstract double ObtenerPrioridad();

		protected abstract bool CalculoEsDeTipoEnumerable(T_TipoDeEstimuloEnumerable tipo, T_DireccionDeEstimuloEnumerable direccion, TCalculoResult calculo);

		protected abstract bool EsAcumulable(TCalculoResult calculo);

		protected abstract void Acumuladondo(TResultWrapper resultado, TCalculoResult resultadoAcumulado, TCalculoResult acumulando);

		protected abstract void Acumulado(TResultWrapper resultado, TCalculoResult resultadoAcumulado, TCalculoResult acumulando);

		private void onSesionStart()
		{
			if (debugPrint)
			{
				MonoBehaviour.print(" sesion " + base.name + " de calculador " + calculador.name + " ha comenzado");
			}
			OnSesionStarted();
			sessionStared?.Invoke((TSelf)this);
		}

		private void onSesionStay(TCalculoResult acumulable)
		{
			if (debugPrint)
			{
				MonoBehaviour.print(" sesion: " + base.name + " de cal: " + calculador.name + " stay. Acu: " + acumulable?.estimuloGeneradoEnFrame);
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

		public bool TryInstantiateCalculo(out TCalculoResult calculo)
		{
			return calculador.TryInstantiateCalculo(out calculo);
		}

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
