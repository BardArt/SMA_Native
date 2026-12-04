using System;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	public abstract class Evento : IEventoCallBacks
	{
		public string id;

		public string nombre;

		public bool showMessageOnStart;

		[SerializeField]
		protected bool m_isRunning;

		[SerializeField]
		private Component m_owner;

		public Func<Evento, string> mainMsg;

		public Func<Evento, string> subMsg;

		public bool isRunning => m_isRunning;

		public Component owner => m_owner;

		public abstract DateTime StartDateTime { get; }

		public abstract DateTime EndDateTime { get; }

		public event Action<Evento> stared;

		public event Action<Evento> stayed;

		public event Action<Evento> ended;

		void IEventoCallBacks.Stared(Component owner)
		{
			m_owner = owner;
			m_isRunning = true;
			Stared();
			this.stared?.Invoke(this);
		}

		void IEventoCallBacks.Stayed()
		{
			m_isRunning = true;
			Stayed();
			this.stayed?.Invoke(this);
		}

		void IEventoCallBacks.Ended()
		{
			Ended();
			this.ended?.Invoke(this);
			m_isRunning = false;
			m_owner = null;
		}

		protected virtual void Stared()
		{
		}

		protected virtual void Stayed()
		{
		}

		protected virtual void Ended()
		{
		}
	}
}
