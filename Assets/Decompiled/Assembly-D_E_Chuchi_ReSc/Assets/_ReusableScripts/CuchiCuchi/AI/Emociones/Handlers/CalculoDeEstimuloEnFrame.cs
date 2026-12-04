using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public abstract class CalculoDeEstimuloEnFrame : AplicableBehaviour, ICalculadorDeEstimulo, IComponentAwakeable, IActivable, ICalculadorDeEstimuloOnCalculoCallback
	{
		public interface IPuedeActualizarse
		{
			bool puedeActualizarse { get; }
		}

		[Serializable]
		public class BaseConfiguracion
		{
			[Range(0f, 1000f)]
			public double prioridad = 1.0;

			public float cambiarValorDeEmocionDespuesDeTiempo;

			public float cambiarValorDeEmocionDespuesDeTiempoResetMod = 0.25f;
		}

		private CoolDown m_CoolDown;

		private float? tiempoDeComienzo;

		private float? tiempoDeTermiando;

		protected Emocion m_Emo;

		protected EmocionesFemeninas m_emocionesDeOwner;

		public BaseConfiguracion baseConfiguracion = new BaseConfiguracion();

		protected Dictionary<int, SmoothFloatsV2> m_diccDeSmooths = new Dictionary<int, SmoothFloatsV2>();

		protected Dictionary<int, SmoothFloatsV2> m_diccDeSmoothsBajos = new Dictionary<int, SmoothFloatsV2>();

		private List<SmoothFloatsV2> m_todosLosSmooth = new List<SmoothFloatsV2>();

		protected List<IPuedeActualizarse> m_IPuedeActualizarseCheckers = new List<IPuedeActualizarse>();

		public abstract TipoDeEstimulo tipoDeEstimulo { get; }

		public TipoDeCalculadorDeEstimulo tipo => TipoDeCalculadorDeEstimulo.frame;

		public Emocion emo
		{
			get
			{
				if (m_Emo == null)
				{
					m_Emo = GetComponentInParent<Emocion>();
				}
				return m_Emo;
			}
		}

		public ReaccionHumana reaccion => m_Emo.reaccion;

		[Obsolete("ahora todos los resultado y estados de resultados deben ser registrados", true)]
		public abstract bool puedeSerUsadoPorAI { get; }

		public double prioridad => baseConfiguracion.prioridad * Emocion.APrioridad(m_Emo);

		bool IActivable.activado
		{
			get
			{
				return base.isActiveAndEnabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		public event Action<CalculoDeEstimuloEnFrame, Emocion.EventValueData> updating;

		public event CalculoDeEstimuloEnFrameUpdatedHandler updated;

		public event CalculadorOnCalculadoTotalCallbacksHandler generadoFrame;

		[Obsolete("llmado en los override de DoUpdate, pero vuelve y se llama desde Emo_updatingValue, entonces resulta en doble call", true)]
		protected void InvokeCalculadoTotalDeFrame(float generadoNoLimitado, float generadoLimitado)
		{
			this.generadoFrame?.Invoke(generadoNoLimitado, generadoLimitado, this);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_Emo == null)
			{
				m_Emo = GetComponentInParent<Emocion>();
			}
			m_emocionesDeOwner = GetComponentInParent<EmocionesFemeninas>();
			if (m_Emo == null)
			{
				throw new ArgumentNullException("m_Emo", "m_Emo null reference.");
			}
			if (!EmocionPadreEsValida(m_Emo))
			{
				throw new InvalidOperationException();
			}
			m_CoolDown = new CoolDown();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Emo.updatingValue += Emo_updatingValue;
			UpdateCheckers();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Emo.updatingValue -= Emo_updatingValue;
			m_IPuedeActualizarseCheckers.Clear();
		}

		public void UpdateCheckers()
		{
			m_IPuedeActualizarseCheckers.Clear();
			GetComponentsInChildren(m_IPuedeActualizarseCheckers);
		}

		protected abstract bool EmocionPadreEsValida(Emocion emo);

		protected abstract float GetNextCoolDown();

		private void Emo_updatingValue(Emocion.EventValueData obj)
		{
			try
			{
				if (!base.isActiveAndEnabled || m_CoolDown.isOn)
				{
					return;
				}
				for (int i = 0; i < m_IPuedeActualizarseCheckers.Count; i++)
				{
					if (!m_IPuedeActualizarseCheckers[i].puedeActualizarse)
					{
						return;
					}
				}
			}
			finally
			{
				Updating(Time.deltaTime);
			}
			this.updating?.Invoke(this, obj);
			float generadoNoLimitado = 0f;
			float generadoLimitado = 0f;
			float cambiarValorDeEmocionDespuesDeTiempoMod = 1f;
			DoUpdate(ref generadoNoLimitado, ref generadoLimitado, ref cambiarValorDeEmocionDespuesDeTiempoMod, Time.deltaTime);
			float num = generadoLimitado;
			obj.Add(num);
			float num2 = baseConfiguracion.cambiarValorDeEmocionDespuesDeTiempo * cambiarValorDeEmocionDespuesDeTiempoMod;
			if (num != 0f)
			{
				if (!tiempoDeComienzo.HasValue)
				{
					tiempoDeComienzo = Time.time;
				}
				if (Time.time - tiempoDeComienzo.Value >= num2)
				{
					m_CoolDown.ApplyNext(GetNextCoolDown());
				}
				else
				{
					obj.Add(0f - num);
					num = 0f;
				}
				tiempoDeTermiando = null;
			}
			else
			{
				if (!tiempoDeTermiando.HasValue)
				{
					tiempoDeTermiando = Time.time;
				}
				if (Time.time - tiempoDeTermiando.Value >= num2 * baseConfiguracion.cambiarValorDeEmocionDespuesDeTiempoResetMod)
				{
					tiempoDeComienzo = null;
				}
			}
			this.updated?.Invoke(this, obj, generadoNoLimitado, generadoLimitado);
			this.generadoFrame?.Invoke(generadoNoLimitado, generadoLimitado, this);
			for (int j = 0; j < m_todosLosSmooth.Count; j++)
			{
				m_todosLosSmooth[j].Update();
			}
		}

		protected abstract void Updating(float deltaTime);

		protected abstract void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime);

		protected virtual void ModificarCambiarEmocionDespuesDeTiempo()
		{
		}

		protected SmoothFloatsV2 GetSmoothDeParte(int parte)
		{
			if (!m_diccDeSmooths.TryGetValue(parte, out var value))
			{
				value = new SmoothFloatsV2(0.333f);
				m_diccDeSmooths.Add(parte, value);
				m_todosLosSmooth.Add(value);
			}
			return value;
		}

		protected SmoothFloatsV2 GetSmoothDeParte(ParteQuePuedeEstimular parte)
		{
			return GetSmoothDeId((int)parte);
		}

		protected SmoothFloatsV2 GetSmoothDeId(int parte)
		{
			if (!m_diccDeSmooths.TryGetValue(parte, out var value))
			{
				value = new SmoothFloatsV2(0.333f);
				m_diccDeSmooths.Add(parte, value);
				m_todosLosSmooth.Add(value);
			}
			return value;
		}

		protected SmoothFloatsV2 GetSemiSmoothDeId(int parte)
		{
			if (!m_diccDeSmoothsBajos.TryGetValue(parte, out var value))
			{
				value = new SmoothFloatsV2(0.1f);
				m_diccDeSmoothsBajos.Add(parte, value);
				m_todosLosSmooth.Add(value);
			}
			return value;
		}

		protected static void ApplyBufferToEstimulado(ref bool haySignal, float bufferTime, BufferedCoolDown bufferCoolDown, ref UmbralBasico.Estado resultado)
		{
			bufferCoolDown.bufferTime = bufferTime;
			bufferCoolDown.bufferResetTime = bufferTime * 0.25f;
			bufferCoolDown.IsBuffered(haySignal, out var bufferWeigth);
			if (bufferWeigth >= 0.5f)
			{
				resultado.ModificarGenerado(0f);
				if (bufferWeigth >= 0.75f)
				{
					haySignal = false;
				}
			}
			else
			{
				float mod = Mathf.InverseLerp(0.5f, 0f, bufferWeigth);
				resultado.ModificarGenerado(mod);
			}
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
	public abstract class CalculoDeEstimuloEnFrame<TConfig> : CalculoDeEstimuloEnFrame where TConfig : new()
	{
		public TConfig config = new TConfig();
	}
	public abstract class CalculoDeEstimuloEnFrame<TConfig, TEstimuloEnFrameCollecor> : CalculoDeEstimuloEnFrame<TConfig> where TConfig : new() where TEstimuloEnFrameCollecor : MonoBehaviour
	{
		protected TEstimuloEnFrameCollecor m_EstimuloByMainInFrame;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Emo.stared += Emo_stared;
		}

		private void Emo_stared(object obj)
		{
			m_EstimuloByMainInFrame = ((Emocion)obj).owner.owner.GetComponentInChildren<TEstimuloEnFrameCollecor>();
			if (m_EstimuloByMainInFrame == null)
			{
				throw new ArgumentNullException("m_TouchesInFrame", "m_TouchesInFrame null reference.");
			}
		}
	}
}
