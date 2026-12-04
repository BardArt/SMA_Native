using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public abstract class Emocion : AplicableBehaviour, IActivable
	{
		public delegate void ValueChangedHandler(float last, float current, Emocion emo);

		public class EventValueData
		{
			private float m_value;

			public Emocion emocion { get; private set; }

			public float value => m_value;

			public EventValueData(Emocion emo)
			{
				emocion = emo;
			}

			public void Add(float val)
			{
				m_value += val;
			}

			public void Clear()
			{
				m_value = 0f;
			}
		}

		[Serializable]
		[Obsolete]
		public class FrameEstimuloData
		{
			public bool currentFrameIsAtMax;

			public PorcentageModificable valueAtUpdate;

			public EstimuloTactilData data;

			[Obsolete("usar parteAi", true)]
			public PartesHumanasParaAi parte;

			public PartesHumanasParaAi parteAI;

			public EstimuloSeveridad severidad;

			public void Clear()
			{
				data = null;
				parteAI = PartesHumanasParaAi.cuerpo;
				severidad = EstimuloSeveridad.zero;
			}

			public void Copiar(FrameEstimuloData other)
			{
				data = other.data;
				parteAI = other.parteAI;
				severidad = other.severidad;
			}
		}

		[Serializable]
		[Obsolete]
		public class SessionDeEstimulo
		{
			[SerializeField]
			private Emocion m_emo;

			[SerializeField]
			private EstimuloTipo m_tipos;

			[SerializeField]
			private int m_frames;

			[SerializeField]
			private float m_duration;

			[SerializeField]
			private float m_sumaDeTodosLosEstimulosEnFrames;

			[SerializeField]
			private PartesHumanasParaAi m_maximaParteEstimuladaAlFinalizar;

			public float tiempoParaTerminarSession = 2f;

			public float severidadMod = 1f;

			private float lastTimeUpdate;

			private float timeInZero;

			private float m_estimuloAcumulado;

			private bool puedeLamarASessionEnds;

			private Dictionary<PartesHumanasParaAi, int> m_acumuladoPorPartesIndex = new Dictionary<PartesHumanasParaAi, int>();

			private Dictionary<int, PartesHumanasParaAi> m_acumuladoPorPartesIndexInvert = new Dictionary<int, PartesHumanasParaAi>();

			private List<float> m_acumulados = new List<float>();

			public EstimuloTipo tipos => m_tipos;

			public int frames => m_frames;

			public float duration => m_duration;

			public float sumaDeTodosLosEstimulosEnFrames => m_sumaDeTodosLosEstimulosEnFrames;

			public PartesHumanasParaAi maximaParteEstimuladaAlFinalizar => m_maximaParteEstimuladaAlFinalizar;

			private float delta => Time.time - lastTimeUpdate;

			public EstimuloSeveridad severidad
			{
				get
				{
					float num = sumaDeTodosLosEstimulosEnFrames * severidadMod;
					if (num <= 0f)
					{
						return EstimuloSeveridad.zero;
					}
					if (num >= 10f)
					{
						return EstimuloSeveridad.alto;
					}
					if (num >= 4f)
					{
						return EstimuloSeveridad.medio;
					}
					return EstimuloSeveridad.bajo;
				}
			}

			public SessionDeEstimulo(float tiempoParaTerminarSession, float severidadMod, Emocion emo, EstimuloTipo tipos)
				: this(severidadMod, emo, tipos)
			{
				this.tiempoParaTerminarSession = tiempoParaTerminarSession;
			}

			public SessionDeEstimulo(float severidadMod, Emocion emo, EstimuloTipo tipos)
				: this(emo, tipos)
			{
				this.severidadMod = severidadMod;
			}

			public SessionDeEstimulo(Emocion emo, EstimuloTipo tipos)
			{
				m_emo = emo;
				m_tipos = tipos;
			}

			private void Clear()
			{
				m_frames = 0;
				m_duration = 0f;
				m_sumaDeTodosLosEstimulosEnFrames = 0f;
				m_acumuladoPorPartesIndex.Clear();
				m_acumuladoPorPartesIndexInvert.Clear();
				m_acumulados.Clear();
				m_maximaParteEstimuladaAlFinalizar = PartesHumanasParaAi.cuello;
			}

			public void Acumular(float estimulo, PartesHumanasParaAi parte)
			{
				m_estimuloAcumulado += estimulo;
				if (!m_acumuladoPorPartesIndex.TryGetValue(parte, out var value))
				{
					value = m_acumulados.Count;
					m_acumuladoPorPartesIndex.Add(parte, value);
					m_acumuladoPorPartesIndexInvert.Add(value, parte);
					m_acumulados.Add(0f);
				}
				float num = m_acumulados[value];
				m_acumulados[value] = num + estimulo;
			}
		}

		public enum EstimuloSeveridad
		{
			zero = 0,
			bajo = 1,
			medio = 4,
			alto = 10
		}

		[Tooltip("false para congelar valor, exepto si se aumenta munalmente")]
		[SerializeField]
		private bool m_activado = true;

		[Tooltip("modifica el valor generado cada update")]
		[SerializeField]
		[Range(0f, 100f)]
		private float m_modificadorDeEmocion = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_cambioAddMod;

		[SerializeField]
		[ReadOnlyUI]
		private float m_cambioAumentoMod;

		[SerializeField]
		[ReadOnlyUI]
		private float m_cambioDisminucionMod;

		public bool flagToMax;

		public bool flagToOnMaxValue;

		[SerializeField]
		private PercentageInv m_Percentage;

		[SerializeField]
		private float m_valorReal;

		[ReadOnlyUI]
		[SerializeField]
		private float m_limiteMinimo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_limiteMinimoSumado;

		[ReadOnlyUI]
		[SerializeField]
		private float m_limiteMaximo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_moddedValor;

		[ReadOnlyUI]
		[SerializeField]
		private float m_clampedValor;

		[ReadOnlyUI]
		[SerializeField]
		private float m_postLimitedValor;

		[NonSerialized]
		private float m_valorRealOnUpdate;

		[SerializeField]
		[ReadOnlyUI]
		private float m_valueChangedAmount;

		[SerializeField]
		[ReadOnlyUI]
		private float m_clampedValorChangedAmount;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_valueAtMax;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_currentFrameIsValueAtMax;

		[SerializeField]
		[ReadOnlyUI]
		private float m_valorACambiar;

		[SerializeField]
		private ModificableDeFloat m_sumadorDeValor = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_multiplicadorDeValor = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_minimoLimiteValor = new ModificableDeFloat(float.MinValue);

		[SerializeField]
		private ModificableDeFloat m_minimoLimiteValorSumado = new ModificableDeFloat(float.MinValue);

		[SerializeField]
		private ModificableDeFloat m_maximoLimiteValor = new ModificableDeFloat(float.MaxValue);

		[SerializeField]
		private ModificableDeFloat m_modificarAumentosDespuesDeValorRealDe = new ModificableDeFloat(float.MinValue);

		[SerializeField]
		private ModificableDeFloat m_sumadorDeAumento = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_multiplicadorDeAumento = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_multiplicadorDeAumentoNext = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_multiplicadorDeDisminucion = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_multiplicadorDeDisminucionNext = new ModificableDeFloat(1f);

		private const float minValueReal = float.MinValue;

		private const float maxValueReal = float.MaxValue;

		private float? internal_minLimit;

		private float? internal_maxLimit;

		[SerializeField]
		private float internal_minValue;

		[SerializeField]
		private float internal_maxValue = float.MaxValue;

		private EventValueData m_EventUpdateValueData;

		private EmocionesHumanasBase m_owner;

		protected Personalidad m_Personalidad;

		public bool activado
		{
			get
			{
				return m_activado;
			}
			set
			{
				m_activado = value;
			}
		}

		[Obsolete("usar metodo especializado", true)]
		public float modificadorDeAumentoDeEmocion => modificadorDeAumentoDeEmocionPorPersonalidad * m_modificadorDeEmocion;

		[Obsolete("usar metodo especializado", true)]
		public float modificadorDeDisminucionEmocion => modificadorDeDisminucionEmocionPorPersonalidad * m_modificadorDeEmocion;

		protected abstract float modificadorDeAumentoDeEmocionPorPersonalidad { get; }

		protected abstract float modificadorDeDisminucionEmocionPorPersonalidad { get; }

		protected abstract bool limiteMinimoPuedeAlcanzar100 { get; }

		public abstract float prioridad { get; }

		public PercentageInv value => m_Percentage;

		public float valorNoLimitado => m_clampedValor;

		public float limiteMinimo1 => m_limiteMinimo;

		public float limiteMinimo2 => m_limiteMinimoSumado;

		public float limiteMaximo => m_limiteMaximo;

		public bool valueAtMax => m_valueAtMax;

		public bool currentFrameIsValueAtMax => m_currentFrameIsValueAtMax;

		protected virtual bool modificadoresPuedenSubirHastaMaxValue { get; }

		public ModificableDeFloat sumadorDeValor => m_sumadorDeValor;

		public ModificableDeFloat multiplicadorDeValor => m_multiplicadorDeValor;

		public ModificableDeFloat minimoLimiteValor => m_minimoLimiteValor;

		public ModificableDeFloat minimoLimiteValorSumado => m_minimoLimiteValorSumado;

		public ModificableDeFloat maximoLimiteValor => m_maximoLimiteValor;

		protected virtual float aumentosDespuesDeValorRealDe => float.MinValue;

		public ModificableDeFloat modificarAumentosDespuesDeValorRealDe => m_modificarAumentosDespuesDeValorRealDe;

		public ModificableDeFloat sumadorDeAumento => m_sumadorDeAumento;

		public ModificableDeFloat multiplicadorDeAumento => m_multiplicadorDeAumento;

		public ModificableDeFloat multiplicadorDeAumentoNext => m_multiplicadorDeAumentoNext;

		public ModificableDeFloat multiplicadorDeDisminucion => m_multiplicadorDeDisminucion;

		public ModificableDeFloat multiplicadorDeDisminucionNext => m_multiplicadorDeDisminucionNext;

		public float valueChangedAmount => m_valueChangedAmount;

		public float clampedValorChangedAmount => m_clampedValorChangedAmount;

		public float valueChangedAmountMayorAZero
		{
			get
			{
				if (m_valueChangedAmount < 0f)
				{
					return 0f;
				}
				return m_valueChangedAmount;
			}
		}

		public virtual float? minValue => null;

		public abstract ReaccionHumana reaccion { get; }

		public EmocionesHumanasBase owner => m_owner;

		public event ValueChangedHandler valueChanged;

		public event Action<Emocion> onMaxValue;

		public event Action<Emocion> afterUpdate;

		public event Action<Emocion> beforeUpdate;

		public event Action<EventValueData> updatingValue;

		public event Action valueUpdated;

		public static double APrioridad(Emocion emo)
		{
			if (emo == null)
			{
				return 1.0;
			}
			return emo.reaccion switch
			{
				ReaccionHumana.None => 1.0, 
				ReaccionHumana.rabia => 95.0, 
				ReaccionHumana.miedo => 100.0, 
				ReaccionHumana.dolor => 90.0, 
				ReaccionHumana.asco => 85.0, 
				ReaccionHumana.decepcion => 80.0, 
				ReaccionHumana.aburrimiento => 75.0, 
				ReaccionHumana.tristeza => 70.0, 
				ReaccionHumana.asombro => 20.0, 
				ReaccionHumana.arousal => 10.0, 
				ReaccionHumana.placer => 9.0, 
				ReaccionHumana.concentToHero => 8.0, 
				ReaccionHumana.alegria => 7.0, 
				ReaccionHumana.felicidad => 6.0, 
				ReaccionHumana.alivio => 5.0, 
				ReaccionHumana.desHielo => 4.0, 
				_ => throw new ArgumentOutOfRangeException(emo.reaccion.ToString()), 
			};
		}

		protected void DisminuirPorSegundo(ref float aumento, float minCantidadPorSegundo, float maxCantidadPorSegundo, float lerpMod)
		{
			Disminuir(ref aumento, Mathf.Lerp(minCantidadPorSegundo, maxCantidadPorSegundo, lerpMod) * Time.deltaTime);
		}

		protected void DisminuirPorSegundo(ref float aumento, float cantidadPorSegundo)
		{
			Disminuir(ref aumento, cantidadPorSegundo * Time.deltaTime);
		}

		protected void Disminuir(ref float aumento, float cantidad)
		{
			if (!(cantidad <= 0f))
			{
				float total = value.total;
				if (cantidad > total)
				{
					cantidad = total;
				}
				aumento -= cantidad;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
			m_EventUpdateValueData = new EventValueData(this);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_valorRealOnUpdate = m_valorReal;
		}

		public void Init(EmocionesHumanasBase owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_owner = owner;
			m_Personalidad = this.owner.transform.parent.GetComponentInChildren<Personalidad>();
			Initialize();
		}

		protected override void OnAfterInit()
		{
			base.OnAfterInit();
			ManualStart();
		}

		protected abstract void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar);

		public void UpdateEmotion(EmocionesHumanasBase.Config.Limite limite)
		{
			_ = owner.reportToProfiler;
			float total = value.total;
			bool flag = m_activado;
			try
			{
				this.beforeUpdate?.Invoke(this);
				m_currentFrameIsValueAtMax = false;
				bool flag2 = m_valueAtMax;
				m_valueAtMax = false;
				float b = float.MinValue;
				float b2 = float.MaxValue;
				if (minValue.HasValue)
				{
					b = minValue.Value;
				}
				b = Mathf.Max(internal_minValue, b);
				b2 = Mathf.Min(internal_maxValue, b2);
				float b3 = 0f;
				float b4 = 100f;
				if (internal_minLimit.HasValue)
				{
					b3 = Mathf.Max(internal_minLimit.Value, b);
				}
				b3 = Mathf.Max(limite.min, b3);
				b3 = Mathf.Clamp(b3, 0f, 100f);
				if (internal_maxLimit.HasValue)
				{
					b4 = Mathf.Min(internal_maxLimit.Value, b4);
				}
				b4 = Mathf.Min(limite.max, b4);
				b4 = Mathf.Clamp(b4, 0f, 100f);
				b3 = Mathf.Min(b3, b4);
				float num = m_valorReal - m_valorRealOnUpdate;
				float aumentoCrudo = 0f;
				float num2 = 0f;
				m_EventUpdateValueData.Clear();
				this.updatingValue?.Invoke(m_EventUpdateValueData);
				if (!m_activado)
				{
					m_EventUpdateValueData.Clear();
				}
				num2 += m_EventUpdateValueData.value;
				UpdateValue(ref num2, ref aumentoCrudo, ref m_valorACambiar);
				this.valueUpdated?.Invoke();
				float num3 = m_modificarAumentosDespuesDeValorRealDe.MaximoValorIncluyendo(aumentosDespuesDeValorRealDe);
				float num4;
				float num5;
				if (m_valorRealOnUpdate >= num3)
				{
					m_cambioAddMod = m_sumadorDeAumento.AdicinarValorIncluyendo(0f);
					m_cambioAumentoMod = m_multiplicadorDeAumento.ModificarValor(1f);
					num4 = m_multiplicadorDeAumentoNext.ModificarValor(1f);
					m_cambioDisminucionMod = m_multiplicadorDeDisminucion.ModificarValor(1f);
					num5 = m_multiplicadorDeDisminucionNext.ModificarValor(1f);
				}
				else
				{
					m_cambioAddMod = 0f;
					m_cambioAumentoMod = 1f;
					num4 = 1f;
					m_cambioDisminucionMod = 1f;
					num5 = 1f;
				}
				float limiteMinimo = m_minimoLimiteValor.MaximoValorIncluyendo(b3);
				float limiteMinimoSumado = m_minimoLimiteValorSumado.MaximoValorIncluyendo(b3);
				m_limiteMinimo = limiteMinimo;
				m_limiteMinimoSumado = limiteMinimoSumado;
				float num6 = m_limiteMinimo + m_limiteMinimoSumado;
				num6 = (limiteMinimoPuedeAlcanzar100 ? num6 : Mathf.Clamp(num6, float.MinValue, 99f));
				float max = (m_limiteMaximo = m_maximoLimiteValor.MinimoValorIncluyendo(b4));
				if (m_activado)
				{
					aumentoCrudo += num;
					num2 += num;
					aumentoCrudo += m_cambioAddMod;
					num2 += m_cambioAddMod;
					m_cambioAumentoMod *= modificadorDeAumentoDeEmocionPorPersonalidad * m_modificadorDeEmocion;
					m_cambioDisminucionMod *= modificadorDeDisminucionEmocionPorPersonalidad * m_modificadorDeEmocion;
					aumentoCrudo = ((!(aumentoCrudo > 0f)) ? (aumentoCrudo * m_cambioDisminucionMod) : (aumentoCrudo * m_cambioAumentoMod));
					num2 = ((!(num2 > 0f)) ? (num2 * m_cambioDisminucionMod) : (num2 * m_cambioAumentoMod));
					float num7 = ((!(m_valorACambiar > 0f)) ? (m_valorACambiar * num5) : (m_valorACambiar * num4));
					float min = 0f - m_valorRealOnUpdate - 0.01f;
					float max2 = 100.01f - m_valorRealOnUpdate;
					num7 = Mathf.Clamp(num7, min, max2);
					aumentoCrudo += num7;
					num2 += num7;
					m_valorACambiar = 0f;
				}
				else
				{
					num2 = 0f;
					aumentoCrudo = 0f;
				}
				float num8 = m_sumadorDeValor.AdicinarValorIncluyendo(0f);
				float num9 = m_multiplicadorDeValor.ModificarValor(1f);
				float num10 = Mathf.Clamp(m_valorRealOnUpdate + num2, float.MinValue, float.MaxValue);
				bool num11 = num10 < 100f;
				float num12 = (num10 + num8) * num9;
				num12 = (num11 ? Mathf.Clamp(num12, float.MinValue, modificadoresPuedenSubirHastaMaxValue ? 100f : 99f) : num12);
				float num13 = Mathf.Clamp(num12, b, b2);
				float num14 = Mathf.Clamp(Mathf.Clamp(num13, b3, b4), num6, max);
				m_Percentage = new PercentageInv(num14);
				if (num14 >= 100f)
				{
					m_valueAtMax = true;
					if (!flag2 || flagToOnMaxValue)
					{
						m_currentFrameIsValueAtMax = true;
						OnMaxValue();
					}
				}
				flagToOnMaxValue = false;
				float postLimitedValor = m_postLimitedValor;
				float num15 = num14;
				m_valueChangedAmount = num14 - m_postLimitedValor;
				m_clampedValorChangedAmount = num13 - m_clampedValor;
				m_moddedValor = num12;
				m_postLimitedValor = num14;
				m_valorRealOnUpdate = (m_valorReal = num10);
				m_clampedValor = num13;
				if (postLimitedValor != num15)
				{
					this.valueChanged?.Invoke(postLimitedValor, num15, this);
				}
				AfterUpdate();
			}
			finally
			{
				flagToMax = false;
				_ = owner.reportToProfiler;
				if (!flag && total != value.total)
				{
					Debug.LogError("Total cambio estando emocion: " + base.name + ", desactivada");
				}
			}
		}

		public void SetValueNextUpdate(float val)
		{
			ChangeValueNextUpdate(0f - (m_valorReal - val));
		}

		public void ChangeValueNextUpdate(float amount)
		{
			m_valorACambiar += amount;
		}

		public float SimularAumento(float aumento)
		{
			aumento += m_cambioAddMod;
			aumento = ((!(aumento > 0f)) ? (aumento * m_cambioDisminucionMod) : (aumento * m_cambioAumentoMod));
			return aumento;
		}

		public void ChangeValueNextUpdateModified(float amount)
		{
			m_valorACambiar += SimularAumento(amount);
		}

		public void IncreaseValueNextUpdate(float amount)
		{
			if (amount < 0f)
			{
				Debug.LogWarning("cant increase emotion value by a negative number", this);
				return;
			}
			IncreaseValueNextUpdatePostMod(ref amount);
			m_valorACambiar += amount;
		}

		public void ReduceValueNextUpdate(float amount)
		{
			if (amount < 0f)
			{
				Debug.LogWarning("cant reduce emotion value by a negative number", this);
				return;
			}
			ReduceValueNextUpdatePostMod(ref amount);
			m_valorACambiar -= amount;
		}

		protected virtual void IncreaseValueNextUpdatePostMod(ref float amount)
		{
		}

		protected virtual void ReduceValueNextUpdatePostMod(ref float amount)
		{
		}

		public void SetMinLimit(float? amount)
		{
			internal_minLimit = amount;
		}

		public void SetMaxLimit(float? amount)
		{
			internal_maxLimit = amount;
		}

		public void SetMinValue(float amount)
		{
			internal_minValue = amount;
		}

		public void SetMaxValue(float amount)
		{
			internal_maxValue = amount;
		}

		protected void OnMaxValue()
		{
			this.onMaxValue?.Invoke(this);
		}

		protected void AfterUpdate()
		{
			this.afterUpdate?.Invoke(this);
		}

		[Obsolete]
		public void ObtenerMaximoEstimuloEnFrame(FrameEstimuloData result)
		{
		}
	}
}
