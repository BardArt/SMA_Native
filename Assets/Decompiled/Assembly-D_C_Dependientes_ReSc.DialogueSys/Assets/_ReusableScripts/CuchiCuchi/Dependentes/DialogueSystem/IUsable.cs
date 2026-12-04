using System;
using UnityEngine;
using UnityEngine.Internal;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public interface IUsable
	{
		int prioridad { get; }

		GameObject gameObject { get; }

		string overrideUseMessage { get; }

		bool enabled { get; }

		bool puedeUsarse { get; set; }

		float maxUseDistance { get; }

		bool UseMessages { get; }

		event Action<Transform> onUsado;

		void SendMessage(string methodName);

		void SendMessage(string methodName, object value);

		void SendMessage(string methodName, SendMessageOptions options);

		void SendMessage(string methodName, [DefaultValue("null")] object value, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options);

		void SendMessageUpwards(string methodName);

		void SendMessageUpwards(string methodName, object value);

		void SendMessageUpwards(string methodName, SendMessageOptions options);

		void SendMessageUpwards(string methodName, [DefaultValue("null")] object value, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options);

		void BroadcastMessage(string methodName);

		void BroadcastMessage(string methodName, object parameter);

		void BroadcastMessage(string methodName, SendMessageOptions options);

		void BroadcastMessage(string methodName, [DefaultValue("null")] object parameter, [DefaultValue("SendMessageOptions.RequireReceiver")] SendMessageOptions options);

		string GetName();

		void OnUsado(Transform actor);
	}
}
