using System;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public sealed class UsableDeConversationTrigger : CustomUpdatedMonobehaviourBase, IUsable
	{
		public int prioridad;

		public string overrideUseMessage;

		public float maxUseDistance = 5f;

		private ConversationTrigger m_trigger;

		string IUsable.overrideUseMessage => overrideUseMessage;

		float IUsable.maxUseDistance => maxUseDistance;

		public bool puedeUsarse
		{
			get
			{
				return true;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public bool UseMessages => true;

		int IUsable.prioridad => prioridad;

		public event Action<Transform> onUsado;

		void IUsable.OnUsado(Transform actor)
		{
			this.onUsado?.Invoke(actor);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_trigger = GetComponent<ConversationTrigger>();
			if (m_trigger == null)
			{
				throw new ArgumentNullException("m_trigger", "m_trigger null reference.");
			}
		}

		public string GetName()
		{
			string text = m_trigger?.conversant?.name;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return base.name;
		}

		GameObject IUsable.gameObject => base.gameObject;

		void IUsable.SendMessage(string methodName)
		{
			SendMessage(methodName);
		}

		void IUsable.SendMessage(string methodName, object value)
		{
			SendMessage(methodName, value);
		}

		void IUsable.SendMessage(string methodName, SendMessageOptions options)
		{
			SendMessage(methodName, options);
		}

		void IUsable.SendMessage(string methodName, object value, SendMessageOptions options)
		{
			SendMessage(methodName, value, options);
		}

		void IUsable.SendMessageUpwards(string methodName)
		{
			SendMessageUpwards(methodName);
		}

		void IUsable.SendMessageUpwards(string methodName, object value)
		{
			SendMessageUpwards(methodName, value);
		}

		void IUsable.SendMessageUpwards(string methodName, SendMessageOptions options)
		{
			SendMessageUpwards(methodName, options);
		}

		void IUsable.SendMessageUpwards(string methodName, object value, SendMessageOptions options)
		{
			SendMessageUpwards(methodName, value, options);
		}

		void IUsable.BroadcastMessage(string methodName)
		{
			BroadcastMessage(methodName);
		}

		void IUsable.BroadcastMessage(string methodName, object parameter)
		{
			BroadcastMessage(methodName, parameter);
		}

		void IUsable.BroadcastMessage(string methodName, SendMessageOptions options)
		{
			BroadcastMessage(methodName, options);
		}

		void IUsable.BroadcastMessage(string methodName, object parameter, SendMessageOptions options)
		{
			BroadcastMessage(methodName, parameter, options);
		}

		bool IUsable.enabled => base.enabled;
	}
}
