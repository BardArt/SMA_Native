using System;
using System.Collections;
using UnityEngine;

namespace Assets
{
	public abstract class BaseCoroutineCapsule<TMono> where TMono : MonoBehaviour
	{
		[Serializable]
		public class Contexto
		{
			private BaseCoroutineCapsule<TMono> m_owner;

			public bool isFlagedToStop;

			public float? maxDuration;

			public float startTime;

			public event Action<Exception, object> onExeption;

			public event Action onDone;

			public Contexto(BaseCoroutineCapsule<TMono> owner, float? MaxDuration = null)
			{
				m_owner = owner;
				maxDuration = MaxDuration;
				startTime = Time.time;
			}

			public bool IsTimeOver()
			{
				if (!maxDuration.HasValue)
				{
					return false;
				}
				return Time.time - startTime >= maxDuration.Value;
			}

			public void OnDone(Exception ex)
			{
				if (ex != null)
				{
					OnExeption(ex);
				}
				Action action = this.onDone;
				BaseCoroutineCapsule<TMono> owner = m_owner;
				Clear();
				action?.Invoke();
				owner?.onDone();
			}

			public void Stopped()
			{
				Clear();
				isFlagedToStop = true;
			}

			private void OnExeption(Exception ex)
			{
				Debug.LogException(ex, m_owner.m_mono);
				this.onExeption?.Invoke(ex, this);
			}

			public void Clear()
			{
				this.onExeption = null;
				this.onDone = null;
				m_owner = null;
				maxDuration = null;
				isFlagedToStop = false;
			}
		}

		protected TMono m_mono;

		protected Coroutine m_Coroutine;

		protected IEnumerator m_routine;

		protected Contexto m_currentContexto;

		public bool ejecutandose
		{
			get
			{
				if (m_Coroutine == null)
				{
					return m_currentContexto != null;
				}
				return true;
			}
		}

		public BaseCoroutineCapsule(TMono mono)
		{
			if (mono == null)
			{
				throw new ArgumentNullException("mono", "mono null reference.");
			}
			m_mono = mono;
			OnConstruct();
		}

		protected abstract void OnConstruct();

		public Contexto Start(IEnumerator routine, float? maxDuration = null, Action<Contexto> onContextoCreated = null)
		{
			if (m_Coroutine != null)
			{
				Debug.LogError("Coroutine Ya estaba iniciada, no se iniciara ninguna ejecucion", m_mono);
				return m_currentContexto;
			}
			Clear();
			m_routine = routine;
			m_currentContexto = new Contexto(this, maxDuration);
			onContextoCreated?.Invoke(m_currentContexto);
			m_Coroutine = m_mono.StartCoroutine(RunThrowingIterator(routine, m_currentContexto));
			return m_currentContexto;
		}

		public void Stop()
		{
			if (m_Coroutine != null)
			{
				m_mono.StopCoroutine(m_Coroutine);
				Clear();
			}
			else if (m_currentContexto != null)
			{
				Clear();
			}
			else
			{
				Debug.LogError("coroutine no existe o no se esta iniciando", m_mono);
			}
		}

		public virtual void Destroy()
		{
			if (ejecutandose)
			{
				Stop();
			}
			Clear();
			m_mono = null;
			m_routine = null;
		}

		private void Clear()
		{
			m_currentContexto?.Stopped();
			m_currentContexto = null;
			m_Coroutine = null;
		}

		private void onDone()
		{
			if (ejecutandose)
			{
				Stop();
			}
		}

		protected static IEnumerator RunThrowingIterator(IEnumerator enumerator, Contexto contexto)
		{
			Exception e = null;
			while (true)
			{
				object current;
				try
				{
					if (contexto.isFlagedToStop || !enumerator.MoveNext())
					{
						break;
					}
					current = enumerator.Current;
					goto IL_0055;
				}
				catch (Exception ex)
				{
					e = ex;
				}
				break;
				IL_0055:
				yield return current;
			}
			contexto.OnDone(e);
		}
	}
	public abstract class BaseCoroutineCapsule<TMono, TCoroutineCapsuleConfig> : BaseCoroutineCapsule<TMono> where TMono : MonoBehaviour, IComponentEnabable, IComponentStartable where TCoroutineCapsuleConfig : CoroutineCapsuleConfig, new()
	{
		private TCoroutineCapsuleConfig m_config = new TCoroutineCapsuleConfig();

		public Coroutine current => m_Coroutine;

		public TCoroutineCapsuleConfig config => m_config;

		protected override void OnConstruct()
		{
			m_mono.onEnabled += M_mono_onEnable;
			m_mono.onDisabled += M_mono_onDisable;
			if (!m_mono.isStared)
			{
				m_mono.stared += M_mono_stared;
			}
		}

		public BaseCoroutineCapsule(TMono mono, TCoroutineCapsuleConfig config)
			: base(mono)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config", "config null reference.");
			}
			m_config = config;
		}

		public BaseCoroutineCapsule(IEnumerator routine, TMono mono, TCoroutineCapsuleConfig config)
			: this(mono, config)
		{
			m_routine = routine;
			if (m_mono.isStared)
			{
				M_mono_stared(m_mono);
			}
		}

		public void Start()
		{
			if (m_routine == null)
			{
				throw new ArgumentNullException("m_routine", "m_routine null reference.");
			}
			Start(m_routine);
		}

		public override void Destroy()
		{
			TMono mono = m_mono;
			base.Destroy();
			if ((object)mono != null)
			{
				mono.onEnabled -= M_mono_onEnable;
				mono.onDisabled -= M_mono_onDisable;
				mono.stared -= M_mono_stared;
			}
		}

		private void M_mono_onEnable(object obj)
		{
			if (m_mono.isStared && m_config.autoRestart && m_routine != null && m_Coroutine == null && m_currentContexto != null)
			{
				m_Coroutine = m_mono.StartCoroutine(BaseCoroutineCapsule<TMono>.RunThrowingIterator(m_routine, m_currentContexto));
			}
		}

		private void M_mono_stared(object sender)
		{
			if (m_config.autoStart && m_routine != null)
			{
				Start(m_routine);
			}
		}

		private void M_mono_onDisable(object obj)
		{
			if (m_Coroutine != null)
			{
				m_mono.StopCoroutine(m_Coroutine);
			}
			m_Coroutine = null;
		}
	}
}
