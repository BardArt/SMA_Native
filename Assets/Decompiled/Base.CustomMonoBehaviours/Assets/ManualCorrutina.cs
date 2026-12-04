using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Assets
{
	[Serializable]
	public class ManualCorrutina
	{
		public delegate void OnEndedHandler(MonoBehaviour owner, ManualCorrutina ended, Exception error);

		public abstract class TValleYieldInstruction : CustomYieldInstruction
		{
			[ReadOnlyUI]
			[SerializeField]
			protected float m_startTime;

			internal void UpdateStartTime()
			{
				m_startTime = Time.time;
			}
		}

		[Serializable]
		public sealed class TValleWaitForSeconds : TValleYieldInstruction
		{
			[SerializeField]
			private float m_seconds;

			public override bool keepWaiting => Time.time - m_startTime < m_seconds;

			public TValleWaitForSeconds(float seconds)
			{
				m_seconds = seconds;
			}
		}

		[Serializable]
		public sealed class TValleWaitForCorrutina : TValleYieldInstruction
		{
			[SerializeField]
			private ManualCorrutina m_corrutina;

			public override bool keepWaiting
			{
				get
				{
					if (m_corrutina == null)
					{
						return false;
					}
					return !m_corrutina.finalizada;
				}
			}

			public TValleWaitForCorrutina(ManualCorrutina corrutina)
			{
				m_corrutina = corrutina;
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private bool m_alive;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_stared;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_finalizada;

		[SerializeReference]
		private TValleYieldInstruction m_yieldInstruction;

		[ReadOnlyUI]
		[SerializeField]
		private MonoBehaviour m_owner;

		private IEnumerator m_mainRoutine;

		private Stack<IEnumerator> m_rutineStack;

		private OnEndedHandler m_onEndedCallback;

		public bool ejecutandose
		{
			get
			{
				if (m_alive && m_stared)
				{
					return !m_finalizada;
				}
				return false;
			}
		}

		public bool alive => m_alive;

		public bool stared => m_stared;

		public bool finalizada
		{
			get
			{
				if (alive)
				{
					return m_finalizada;
				}
				return true;
			}
		}

		public MonoBehaviour owner => m_owner;

		public ManualCorrutina(IEnumerator routine, MonoBehaviour owner)
		{
			if (routine == null)
			{
				throw new ArgumentNullException("routine", "routine null reference.");
			}
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_alive = true;
			m_mainRoutine = routine;
			m_owner = owner;
			m_rutineStack = new Stack<IEnumerator>();
			m_rutineStack.Push(m_mainRoutine);
		}

		public ManualCorrutina(IEnumerator routine, MonoBehaviour owner, OnEndedHandler onEndedCallback)
			: this(routine, owner)
		{
			m_onEndedCallback = onEndedCallback;
		}

		public void Update()
		{
			m_stared = true;
			if (m_yieldInstruction != null && m_yieldInstruction.keepWaiting)
			{
				return;
			}
			IEnumerator enumerator = null;
			if (m_rutineStack.Count > 0)
			{
				enumerator = m_rutineStack.Pop();
			}
			if (enumerator == null)
			{
				Stop();
				return;
			}
			if (!enumerator.MoveNext())
			{
				if (m_rutineStack.Count == 0)
				{
					Stop();
					return;
				}
				if (enumerator is AsyncOperationHandle<SceneInstance>)
				{
					return;
				}
			}
			else
			{
				m_rutineStack.Push(enumerator);
			}
			object obj = null;
			try
			{
				obj = enumerator.Current;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			if (obj != null)
			{
				m_yieldInstruction = obj as TValleYieldInstruction;
				if (m_yieldInstruction != null)
				{
					m_yieldInstruction.UpdateStartTime();
				}
				else if (obj is IEnumerator)
				{
					m_rutineStack.Push((IEnumerator)obj);
				}
			}
		}

		public void Stop(Exception error)
		{
			stop(error);
		}

		public void Stop()
		{
			stop(null);
		}

		private void stop(Exception error)
		{
			if (m_finalizada || !m_alive)
			{
				return;
			}
			m_alive = false;
			m_finalizada = true;
			try
			{
				OnStopped();
				m_onEndedCallback?.Invoke(m_owner, this, error);
				OnStoppedCallback(m_owner, this, error);
			}
			catch (Exception exception)
			{
				Debug.LogError("error deteniendo corutina de " + m_owner?.name + " de tipo " + m_owner?.GetType()?.Name);
				Debug.LogException(exception);
			}
			finally
			{
				Clear();
			}
		}

		protected virtual void OnStoppedCallback(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
		}

		protected virtual void OnStopped()
		{
		}

		protected virtual void Clear()
		{
			m_alive = false;
			m_yieldInstruction = null;
			m_owner = null;
			m_mainRoutine = null;
			m_rutineStack?.Clear();
			m_onEndedCallback = null;
		}
	}
}
