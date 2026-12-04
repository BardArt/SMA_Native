using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion
{
	public class RespiracionEngine : AplicableBehaviour, ICharacterRespirador, ICharacterPuedeHablar
	{
		[Serializable]
		public class Config
		{
			public float saturacionThreshold = 0.5f;

			public float demandaDeOxigenoPorSegundoPorDefecto = 0.1666f;

			public float cantidadDeOxigenoPorInhalacion = 1.75f;

			public float velocidadDeCambioDeFrecuenciaV2 = 2f / 3f;
		}

		[Serializable]
		public struct ModoManualConfig
		{
			public ModoDeRespiracion modo;

			public TipoDeRespiracion tipo;

			public float frequenciaDeRespiracion;

			public float duracionDeTipoDeRespiracion;
		}

		public const float saturacionNormal = 97.5f;

		public const float preHypoxemia = 94.5f;

		public const float hypoxemia = 90f;

		public const float ahogamiento = 87f;

		public const float minFreqRespiracion = 0.5f;

		public const float maxFreqRespiracion = 20f;

		[SerializeField]
		private bool m_overrideFreq;

		[SerializeField]
		private float m_overridedFreq = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private CanzancioEstado m_CansancioEstado;

		[SerializeField]
		[ReadOnlyUI]
		private AhogadoEstado m_AhogadoEstado;

		public bool puedeRespirar = true;

		public RespiracionesConfigs.Tipo tipo;

		[NonSerialized]
		[Obsolete("", true)]
		public float frecuenciaDeRespiracionPorDefecto = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_currentPuedeRespirar;

		[SerializeField]
		private float m_saturacionDeOxigenoChangeNext;

		[SerializeField]
		[ReadOnlyUI]
		private float m_saturacionDeOxigeno = 100f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastSaturacionDeOxigeno;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentDemandaDeOxigenoPorSegundo;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentCantidadDeOxigenoPorInhalacion;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentFrecuenciaDeRespiracionCalculada = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentFrecuenciaDeRespiracionFrozada = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentVelocidadDeCambioDeFrecuencia = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private ModoDeRespiracion m_inhalacionModo;

		[SerializeField]
		[ReadOnlyUI]
		private ModoDeRespiracion m_exhalacionModo;

		[SerializeField]
		[ReadOnlyUI]
		private ModoDeRespiracion m_inhalacionModoUsando;

		[SerializeField]
		[ReadOnlyUI]
		private ModoDeRespiracion m_exhalacionModoUsando;

		[SerializeField]
		private ModificableDeBool m_puedeRespirarPorNarizAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_puedeRespirarPorBocaAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeBool m_puedeRespirarAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeFloat m_demandaDeOxigenoAntesDeCansanrseModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_demandaDeOxigenoModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_demandaDeOxigenoModificableNext = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_cantidadDeOxigenoPorInhalacionModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_forzadorDeFrecuenciaDeRespiracionModificableMax = new ModificableDeFloat(20f);

		[SerializeField]
		private ModificableDeFloat m_forzadorDeFrecuenciaDeRespiracionModificableMin = new ModificableDeFloat(0.5f);

		[SerializeField]
		private ModificableDeFloat m_velocidadDeCambioDeFrecuenciaModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_velocidadDeCambioDeFrecuenciaModificableNext = new ModificableDeFloat(1f);

		public const float minMod = 0.001f;

		[NonSerialized]
		[Obsolete("", true)]
		public bool ignorarReposoFlag;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentTarget = 1f;

		[NonSerialized]
		private float m_lastFrecuenciaDeRespiracion = float.MinValue;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentRandomVelocidadOffset;

		private float? m_reposoTime;

		[SerializeField]
		private RespiracionConfigMap m_currentConfig;

		public Config config = new Config();

		[Header("Capacidad")]
		public float capacidad;

		public float capacidadStep;

		public float capacidadVelocity;

		[Header("Estado")]
		public TipoDeRespiracion estado;

		public TipoDeRespiracion? cambioDeEstadoA;

		[Header("Modo Manual")]
		public bool modoManualActivado;

		public ModoManualConfig modoManualConfig;

		[Obsolete("", true)]
		private IControladorDeJaw m_jawController;

		private ICharacterGestuable m_ICharacterGestuable;

		public CanzancioEstado cansancioEstado => m_CansancioEstado;

		public AhogadoEstado ahogadoEstado => m_AhogadoEstado;

		public bool canzado => saturacionDeOxigeno < 90f;

		public bool descanzado => saturacionDeOxigeno >= 94.5f;

		public bool ahogado => saturacionDeOxigeno < 87f;

		public bool desahogado => saturacionDeOxigeno >= 90f;

		public float cansamientoWeight => Mathf.InverseLerp(94.5f, 90f, saturacionDeOxigeno);

		public float ahogadoWeight => Mathf.InverseLerp(90f, 87f, saturacionDeOxigeno);

		public float saturacionDeOxigenoWeigth => MathfExtension.InverseLerpConMedio(87f, 90f, 94.5f, saturacionDeOxigeno);

		public float saturacionDeOxigeno => m_saturacionDeOxigeno;

		public float currentFrecuenciaDeRespiracion => m_currentFrecuenciaDeRespiracionFrozada;

		public float currentVelocidadDeCambioDeFrecuencia => m_currentVelocidadDeCambioDeFrecuencia;

		public bool currentCanBreath => m_currentPuedeRespirar;

		public float currentBreathFreq => m_currentFrecuenciaDeRespiracionCalculada;

		public ModoDeRespiracion inhalacionModo
		{
			set
			{
				m_inhalacionModo = value;
			}
		}

		public ModoDeRespiracion exhalacionModo
		{
			set
			{
				m_exhalacionModo = value;
			}
		}

		public ModoDeRespiracion inhalacionModoUsando => m_inhalacionModoUsando;

		public ModoDeRespiracion exhalacionModoUsando => m_exhalacionModoUsando;

		public ModificableDeBool puedeRespirarPorNarizAND => m_puedeRespirarPorNarizAND;

		public ModificableDeBool puedeRespirarPorBocaAND => m_puedeRespirarPorBocaAND;

		public ModificableDeBool puedeRespirarAND => m_puedeRespirarAND;

		public ModificableDeFloat demandaDeOxigenoAntesDeCansanrseModificable => m_demandaDeOxigenoAntesDeCansanrseModificable;

		public ModificableDeFloat demandaDeOxigenoModificable => m_demandaDeOxigenoModificable;

		public ModificableDeFloat demandaDeOxigenoModificableNext => m_demandaDeOxigenoModificableNext;

		public ModificableDeFloat cantidadDeOxigenoPorInhalacionModificable => m_cantidadDeOxigenoPorInhalacionModificable;

		public ModificableDeFloat forzadorDeFrecuenciaDeRespiracionModificableMax => m_forzadorDeFrecuenciaDeRespiracionModificableMax;

		public ModificableDeFloat forzadorDeFrecuenciaDeRespiracionModificableMin => m_forzadorDeFrecuenciaDeRespiracionModificableMin;

		public ModificableDeFloat velocidadDeCambioDeFrecuenciaModificable => m_velocidadDeCambioDeFrecuenciaModificable;

		public ModificableDeFloat velocidadDeCambioDeFrecuenciaModificableNext => m_velocidadDeCambioDeFrecuenciaModificableNext;

		public override int updateEvent1Index => 13;

		public RespiracionConfigMap currentConfig => m_currentConfig;

		public event RespiracionEngineUpdateHandler updated;

		public event RespiracionEngineModoOverrideHandler inalacionOverride;

		public event RespiracionEngineModoOverrideHandler exhalacionOverride;

		bool ICharacterPuedeHablar.PuedeIntentarHablar(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			return true;
		}

		bool ICharacterPuedeHablar.PuedeHablarConClaridad(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			return PuedeRespirarPorBoca();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_currentConfig = ScriptableObject.CreateInstance<RespiracionConfigMap>();
			m_ICharacterGestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			if (m_ICharacterGestuable == null)
			{
				throw new ArgumentNullException("m_ICharacterGestuable", "m_ICharacterGestuable null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			UnityEngine.Object.Destroy(m_currentConfig);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Clear();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Clear();
		}

		public void Clear()
		{
			estado = TipoDeRespiracion.reposo;
			m_reposoTime = null;
			m_currentTarget = 1f;
			capacidad = 0f;
			capacidadStep = 0f;
			capacidadVelocity = 0f;
			m_lastFrecuenciaDeRespiracion = float.MinValue;
			m_currentVelocidadDeCambioDeFrecuencia = config.velocidadDeCambioDeFrecuenciaV2;
			m_saturacionDeOxigenoChangeNext = 0f;
			m_lastSaturacionDeOxigeno = (m_saturacionDeOxigeno = 100f);
			m_currentFrecuenciaDeRespiracionCalculada = 1f;
			m_currentFrecuenciaDeRespiracionFrozada = 1f;
			m_currentCantidadDeOxigenoPorInhalacion = config.cantidadDeOxigenoPorInhalacion;
			m_currentDemandaDeOxigenoPorSegundo = config.demandaDeOxigenoPorSegundoPorDefecto;
			m_CansancioEstado = CanzancioEstado.descanzado;
			modoManualActivado = false;
			modoManualConfig = default(ModoManualConfig);
		}

		private float GetModAumentoPorSaturacionDeOxigeno()
		{
			return Mathf.Lerp(8f, 1f, Mathf.InverseLerp(0f, 100f, m_saturacionDeOxigeno).OutPow(2f));
		}

		private float GetModDisminucionPorSaturacionDeOxigeno()
		{
			return Mathf.Lerp(0.125f, 1f, Mathf.InverseLerp(0f, 100f, m_saturacionDeOxigeno).OutPow(2f));
		}

		public override void OnUpdateEvent1()
		{
			cambioDeEstadoA = null;
			m_currentDemandaDeOxigenoPorSegundo = m_demandaDeOxigenoModificable.ModificarValor(config.demandaDeOxigenoPorSegundoPorDefecto * GetModDisminucionPorSaturacionDeOxigeno());
			m_currentDemandaDeOxigenoPorSegundo = m_demandaDeOxigenoModificableNext.ModificarValor(m_currentDemandaDeOxigenoPorSegundo);
			if (!ahogado && !canzado)
			{
				m_currentDemandaDeOxigenoPorSegundo = m_demandaDeOxigenoAntesDeCansanrseModificable.ModificarValor(m_currentDemandaDeOxigenoPorSegundo);
			}
			m_saturacionDeOxigeno -= m_currentDemandaDeOxigenoPorSegundo * Time.fixedDeltaTime;
			m_saturacionDeOxigeno += m_saturacionDeOxigenoChangeNext;
			m_saturacionDeOxigeno = Mathf.Clamp(m_saturacionDeOxigeno, 0f, 100f);
			m_saturacionDeOxigenoChangeNext = 0f;
			m_currentCantidadDeOxigenoPorInhalacion = Mathf.Clamp(m_cantidadDeOxigenoPorInhalacionModificable.ModificarValor(config.cantidadDeOxigenoPorInhalacion), 0.0001f, float.MaxValue);
			UpdateModoDeRespiracion(out var respiracionBlockeada);
			m_currentPuedeRespirar = m_puedeRespirarAND.And(puedeRespirar && !respiracionBlockeada);
			m_currentVelocidadDeCambioDeFrecuencia = m_velocidadDeCambioDeFrecuenciaModificable.ModificarValor(config.velocidadDeCambioDeFrecuenciaV2);
			m_currentVelocidadDeCambioDeFrecuencia = m_velocidadDeCambioDeFrecuenciaModificableNext.ModificarValor(m_currentVelocidadDeCambioDeFrecuencia);
			float num2;
			if (m_currentPuedeRespirar)
			{
				float num = m_saturacionDeOxigeno - 97.5f;
				if (Mathf.Abs(num) > config.saturacionThreshold)
				{
					if (num > 0f)
					{
						num2 = config.saturacionThreshold / num;
					}
					else
					{
						num2 = -1f * num / config.saturacionThreshold;
						num2 = Mathf.Pow(num2, 1.5f);
					}
				}
				else
				{
					num2 = 1f;
				}
			}
			else
			{
				num2 = 0f;
			}
			m_currentFrecuenciaDeRespiracionCalculada = Mathf.MoveTowards(m_currentFrecuenciaDeRespiracionCalculada, num2, Mathf.Abs(num2 - m_currentFrecuenciaDeRespiracionCalculada) * Time.fixedDeltaTime * m_currentVelocidadDeCambioDeFrecuencia);
			m_currentFrecuenciaDeRespiracionFrozada = m_forzadorDeFrecuenciaDeRespiracionModificableMin.MaximoValorIncluyendo(m_currentFrecuenciaDeRespiracionCalculada);
			m_currentFrecuenciaDeRespiracionFrozada = m_forzadorDeFrecuenciaDeRespiracionModificableMax.MinimoValorIncluyendo(m_currentFrecuenciaDeRespiracionFrozada);
			m_currentFrecuenciaDeRespiracionFrozada = Mathf.Clamp(m_currentFrecuenciaDeRespiracionFrozada, 0.5f, 20f);
			m_currentFrecuenciaDeRespiracionFrozada = Mathf.Clamp(m_currentFrecuenciaDeRespiracionFrozada * GetModDisminucionPorSaturacionDeOxigeno(), 0.5f, 20f);
			if (m_overrideFreq && m_currentPuedeRespirar)
			{
				m_currentFrecuenciaDeRespiracionCalculada = (m_currentFrecuenciaDeRespiracionFrozada = m_overridedFreq);
			}
			if (modoManualActivado)
			{
				m_currentFrecuenciaDeRespiracionCalculada = (m_currentFrecuenciaDeRespiracionFrozada = modoManualConfig.frequenciaDeRespiracion);
			}
			if (!Mathf.Approximately(m_lastFrecuenciaDeRespiracion, m_currentFrecuenciaDeRespiracionFrozada))
			{
				OnVelocidadChanged(m_currentFrecuenciaDeRespiracionFrozada);
			}
			float currentFrecuenciaDeRespiracionFrozada = m_currentFrecuenciaDeRespiracionFrozada;
			currentFrecuenciaDeRespiracionFrozada += m_currentRandomVelocidadOffset;
			float num3 = Mathf.Clamp01(capacidad);
			try
			{
				if (!m_currentPuedeRespirar)
				{
					return;
				}
				if (modoManualActivado)
				{
					float vel = 1f / modoManualConfig.duracionDeTipoDeRespiracion;
					m_exhalacionModoUsando = (m_inhalacionModoUsando = (m_exhalacionModo = (m_inhalacionModo = modoManualConfig.modo)));
					switch (modoManualConfig.tipo)
					{
					case TipoDeRespiracion.reposo:
						if (!m_reposoTime.HasValue)
						{
							ComenzarReposo(m_currentConfig.reposoTimeDespuesDeIn / currentFrecuenciaDeRespiracionFrozada);
						}
						estado = TipoDeRespiracion.reposo;
						UpdateReposo(Time.fixedDeltaTime);
						break;
					case TipoDeRespiracion.inhalacion:
						cambioDeEstadoA = TipoDeRespiracion.inhalacion;
						ComenzarLlenado();
						estado = TipoDeRespiracion.inhalacion;
						UpdateLlenando(Time.fixedDeltaTime, vel);
						break;
					case TipoDeRespiracion.exhalacion:
						cambioDeEstadoA = TipoDeRespiracion.exhalacion;
						ComenzarVaciado();
						estado = TipoDeRespiracion.exhalacion;
						UpdateVaciado(Time.fixedDeltaTime, vel);
						break;
					default:
						throw new ArgumentOutOfRangeException(modoManualConfig.tipo.ToString());
					}
				}
				else if (EstaEnReposo())
				{
					estado = TipoDeRespiracion.reposo;
					UpdateReposo(Time.fixedDeltaTime);
					bool flag = ReposoTermino();
					bool num4 = m_currentTarget <= 0f && flag && m_currentFrecuenciaDeRespiracionCalculada >= 0.5f;
					bool flag2 = m_currentTarget >= 1f && flag;
					if (num4 || flag2)
					{
						TerminarReposo();
						OnStadoTermino();
						OnReposoTermino();
						if (m_currentTarget >= 1f)
						{
							cambioDeEstadoA = TipoDeRespiracion.exhalacion;
							ComenzarVaciado();
						}
						else
						{
							cambioDeEstadoA = TipoDeRespiracion.inhalacion;
							ComenzarLlenado();
						}
					}
				}
				else if (EstaLlenando())
				{
					estado = TipoDeRespiracion.inhalacion;
					float vel2 = m_currentConfig.velovidadMaximaLlenado * currentFrecuenciaDeRespiracionFrozada;
					UpdateLlenando(Time.fixedDeltaTime, vel2);
					if (LlenadoTermino())
					{
						cambioDeEstadoA = TipoDeRespiracion.reposo;
						float reposoTimeDespuesDeIn = m_currentConfig.reposoTimeDespuesDeIn;
						reposoTimeDespuesDeIn /= currentFrecuenciaDeRespiracionFrozada;
						OnStadoTermino();
						ComenzarReposo(reposoTimeDespuesDeIn);
					}
				}
				else if (EstaVaciando())
				{
					estado = TipoDeRespiracion.exhalacion;
					float vel3 = m_currentConfig.velovidadMaximaVaciado * currentFrecuenciaDeRespiracionFrozada;
					UpdateVaciado(Time.fixedDeltaTime, vel3);
					if (VaciadoTermino())
					{
						cambioDeEstadoA = TipoDeRespiracion.reposo;
						float reposoTimeDespuesDeOut = m_currentConfig.reposoTimeDespuesDeOut;
						reposoTimeDespuesDeOut /= currentFrecuenciaDeRespiracionFrozada;
						OnStadoTermino();
						ComenzarReposo(reposoTimeDespuesDeOut);
					}
				}
				else if (capacidad >= 1f)
				{
					ForzarVaciado();
				}
				else
				{
					ForzarLlenado();
				}
			}
			finally
			{
				m_lastFrecuenciaDeRespiracion = m_currentFrecuenciaDeRespiracionFrozada;
				capacidad = Mathf.Clamp01(capacidad);
				capacidadStep = capacidad - num3;
				if (Time.fixedDeltaTime == 0f)
				{
					capacidadVelocity = 0f;
				}
				else
				{
					capacidadVelocity = capacidadStep / Time.fixedDeltaTime;
				}
				if (capacidadStep > 0f)
				{
					m_saturacionDeOxigeno += m_currentCantidadDeOxigenoPorInhalacion * capacidadStep;
					m_saturacionDeOxigeno = Mathf.Clamp(m_saturacionDeOxigeno, 0f, 100f);
				}
				UpdateCanzancioEstado();
				UpdateAhogadoEstado();
				m_lastSaturacionDeOxigeno = m_saturacionDeOxigeno;
				this.updated?.Invoke(Time.fixedDeltaTime, this);
			}
		}

		private void UpdateCanzancioEstado()
		{
			if (m_saturacionDeOxigeno > m_lastSaturacionDeOxigeno && (canzado || m_CansancioEstado == CanzancioEstado.canzado))
			{
				m_CansancioEstado = CanzancioEstado.estaDescanzandose;
				return;
			}
			if (m_saturacionDeOxigeno < m_lastSaturacionDeOxigeno && (descanzado || m_CansancioEstado == CanzancioEstado.descanzado))
			{
				m_CansancioEstado = CanzancioEstado.estaCanzandonse;
			}
			if (canzado)
			{
				m_CansancioEstado = CanzancioEstado.canzado;
			}
			else if (descanzado)
			{
				m_CansancioEstado = CanzancioEstado.descanzado;
			}
		}

		private void UpdateAhogadoEstado()
		{
			if (!canzado)
			{
				m_AhogadoEstado = AhogadoEstado.desahogado;
				return;
			}
			if (m_saturacionDeOxigeno > m_lastSaturacionDeOxigeno && (ahogado || m_AhogadoEstado == AhogadoEstado.ahogado))
			{
				m_AhogadoEstado = AhogadoEstado.estaDesahogandose;
				return;
			}
			if (m_saturacionDeOxigeno < m_lastSaturacionDeOxigeno && (desahogado || m_AhogadoEstado == AhogadoEstado.desahogado))
			{
				m_AhogadoEstado = AhogadoEstado.estaAhogadose;
			}
			if (ahogado)
			{
				m_AhogadoEstado = AhogadoEstado.ahogado;
			}
			else if (desahogado)
			{
				m_AhogadoEstado = AhogadoEstado.desahogado;
			}
		}

		public bool PuedeRespirarPorBoca()
		{
			return m_puedeRespirarPorBocaAND.And(valor: true);
		}

		public bool PuedeRespirarPorNariz()
		{
			return m_puedeRespirarPorNarizAND.And(valor: true);
		}

		private void UpdateModoDeRespiracion(out bool respiracionBlockeada)
		{
			bool flag = PuedeRespirarPorNariz();
			bool flag2 = PuedeRespirarPorBoca();
			bool flag3;
			switch (m_ICharacterGestuable.estadoDeBocaReal)
			{
			case CharacterEstadoDeBoca.None:
				flag3 = false;
				break;
			case CharacterEstadoDeBoca.sellada:
				flag3 = false;
				break;
			case CharacterEstadoDeBoca.abierta:
			case CharacterEstadoDeBoca.abiertaSinEnergia:
				flag3 = true;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_ICharacterGestuable.estadoDeBocaReal.ToString());
			}
			this.inalacionOverride?.Invoke(ref m_inhalacionModo, this);
			this.exhalacionOverride?.Invoke(ref m_exhalacionModo, this);
			if (!flag && !flag2)
			{
				m_inhalacionModoUsando = m_inhalacionModo;
				m_exhalacionModoUsando = m_exhalacionModo;
				respiracionBlockeada = true;
			}
			else if ((flag3 && flag2) || (!flag && flag2))
			{
				m_inhalacionModoUsando = ModoDeRespiracion.boca;
				m_exhalacionModoUsando = ModoDeRespiracion.boca;
				respiracionBlockeada = false;
			}
			else if (!flag2 && flag)
			{
				m_inhalacionModoUsando = ModoDeRespiracion.nasal;
				m_exhalacionModoUsando = ModoDeRespiracion.nasal;
				respiracionBlockeada = false;
			}
			else
			{
				m_inhalacionModoUsando = m_inhalacionModo;
				m_exhalacionModoUsando = m_exhalacionModo;
				respiracionBlockeada = false;
			}
		}

		public void ChangeSaturacionNext(float chageValue)
		{
			m_saturacionDeOxigenoChangeNext += chageValue;
		}

		public void ForzarLlenado()
		{
			TerminarReposo();
			ComenzarLlenado();
			if (capacidad >= 1f)
			{
				capacidad = 0.9999f;
			}
		}

		public void ForzarVaciado()
		{
			TerminarReposo();
			ComenzarVaciado();
			if (capacidad <= 0f)
			{
				capacidad = 0.0001f;
			}
		}

		private void OnVelocidadChanged(float nuevaVelocidad)
		{
			Singleton<RespiracionesConfigs>.instance.LoadConfig(tipo, m_currentConfig, nuevaVelocidad);
		}

		private void ComenzarReposo(float time)
		{
			m_reposoTime = time;
		}

		private void ComenzarLlenado()
		{
			m_currentTarget = 1f;
		}

		private void ComenzarVaciado()
		{
			m_currentTarget = 0f;
		}

		private bool EstaEnReposo()
		{
			return m_reposoTime.HasValue;
		}

		private bool EstaLlenando()
		{
			if (m_currentTarget == 0f || capacidad >= 1f)
			{
				return false;
			}
			return true;
		}

		private bool EstaVaciando()
		{
			if (m_currentTarget == 1f || capacidad <= 0f)
			{
				return false;
			}
			return true;
		}

		private bool ReposoTermino()
		{
			return m_reposoTime.Value <= 0f;
		}

		private bool LlenadoTermino()
		{
			return capacidad >= m_currentTarget;
		}

		private bool VaciadoTermino()
		{
			return capacidad <= m_currentTarget;
		}

		private void OnStadoTermino()
		{
			m_demandaDeOxigenoModificableNext.SetAllTo(1f);
			m_velocidadDeCambioDeFrecuenciaModificableNext.SetAllTo(1f);
		}

		private void OnReposoTermino()
		{
		}

		private void TerminarReposo()
		{
			float num = currentFrecuenciaDeRespiracion;
			float num2 = Mathf.Lerp(0.0015f, 0.15f, Mathf.InverseLerp(0.5f, 20f, num));
			float num3 = num * num2;
			m_currentRandomVelocidadOffset = UnityEngine.Random.Range(0f - num3, num3);
			m_reposoTime = null;
		}

		private static float CalcularMod(TipoDeRespiracion tipo, RespiracionConfigMap config, float currentValue)
		{
			RespiracionConfigMap.Smooth smoothIn;
			RespiracionConfigMap.Smooth smoothOut;
			switch (tipo)
			{
			case TipoDeRespiracion.inhalacion:
				smoothIn = config.smoothInLlenado;
				smoothOut = config.smoothOutLlenado;
				break;
			case TipoDeRespiracion.exhalacion:
				smoothIn = config.smoothInVaciado;
				smoothOut = config.smoothOutVaciado;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			return CalcularMod(smoothIn, smoothOut, currentValue);
		}

		private static float CalcularMod(RespiracionConfigMap.Smooth smoothIn, RespiracionConfigMap.Smooth smoothOut, float currentValue)
		{
			return Mathf.Clamp(1f * CalcularModIn(smoothIn, currentValue) * CalcularModOut(smoothOut, currentValue), 0.001f, float.MaxValue);
		}

		private static float CalcularModIn(RespiracionConfigMap.Smooth smooth, float currentValue)
		{
			if (currentValue < smooth.distacia && smooth.usar)
			{
				return Mathf.InverseLerp(0f, smooth.distacia, currentValue).InPow(smooth.powerIn).OutPow(smooth.powerOut);
			}
			return 1f;
		}

		private static float CalcularModOut(RespiracionConfigMap.Smooth smooth, float currentValue)
		{
			if (currentValue > 1f - smooth.distacia && smooth.usar)
			{
				return Mathf.InverseLerp(1f, 1f - smooth.distacia, currentValue).InPow(smooth.powerIn).OutPow(smooth.powerOut);
			}
			return 1f;
		}

		private void UpdateLlenando(float deltaTime, float vel)
		{
			float num = CalcularMod(m_currentConfig.smoothInLlenado, m_currentConfig.smoothOutLlenado, capacidad);
			capacidad = Mathf.MoveTowards(capacidad, m_currentTarget, deltaTime * vel * num);
		}

		private void UpdateVaciado(float deltaTime, float vel)
		{
			float num = CalcularMod(m_currentConfig.smoothInVaciado, m_currentConfig.smoothOutVaciado, 1f - capacidad);
			capacidad = Mathf.MoveTowards(capacidad, m_currentTarget, deltaTime * vel * num);
		}

		private void UpdateReposo(float deltaTime)
		{
			m_reposoTime = m_reposoTime.Value - deltaTime;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar Config",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			float nuevaVelocidad = currentFrecuenciaDeRespiracion;
			OnVelocidadChanged(nuevaVelocidad);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Forzar Llenado",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			ForzarLlenado();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Forzar Vaciado",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			ForzarVaciado();
		}
	}
}
