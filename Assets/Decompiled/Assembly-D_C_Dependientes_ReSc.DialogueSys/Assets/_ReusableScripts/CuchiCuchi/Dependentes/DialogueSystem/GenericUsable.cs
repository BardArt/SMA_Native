using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class GenericUsable : CustomUpdatedMonobehaviourBase, IUsable, INombrable, IActivableModificable, IActivable
	{
		public bool usarUnityMessages = true;

		public float maxUseDistance;

		public string overrideUseMessage;

		public bool puedeUsarse;

		public string usableName;

		public bool useAnimatorName;

		public int prioridad;

		[ReadOnlyUI]
		[SerializeField]
		private Animator m_Animator;

		[ReadOnlyUI]
		[SerializeField]
		private string m_name;

		[SerializeField]
		private UnityEvent m_onUsadoUnity = new UnityEvent();

		[SerializeField]
		private ModificableDeBool m_activadoModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		public ModificableDeBool activadoModificable => m_activadoModificable;

		public bool activado
		{
			get
			{
				return m_activadoModificable.And(puedeUsarse);
			}
			set
			{
				puedeUsarse = value;
			}
		}

		int IUsable.prioridad => prioridad;

		float IUsable.maxUseDistance => maxUseDistance;

		string IUsable.overrideUseMessage => overrideUseMessage;

		bool IUsable.puedeUsarse
		{
			get
			{
				return m_activadoModificable.And(puedeUsarse);
			}
			set
			{
				puedeUsarse = value;
			}
		}

		public bool UseMessages => usarUnityMessages;

		public string nombre => GetName();

		public event Action<Transform> onUsado;

		void IUsable.OnUsado(Transform actor)
		{
			this.onUsado?.Invoke(actor);
			m_onUsadoUnity.Invoke();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			UpdateName();
		}

		public void UpdateName()
		{
			if (useAnimatorName)
			{
				m_Animator = this.GetComponentEnRoot<Character>()?.bodyAnimator;
				if ((bool)m_Animator)
				{
					m_name = m_Animator.name;
					if (!string.IsNullOrEmpty(m_name))
					{
						return;
					}
				}
			}
			if (string.IsNullOrEmpty(usableName))
			{
				m_name = base.name;
			}
			else
			{
				m_name = usableName;
			}
			if (Application.isPlaying)
			{
				m_name = m_name.GetLocalizedText();
			}
		}

		public string GetName()
		{
			if (!Application.isPlaying)
			{
				UpdateName();
			}
			return m_name;
		}

		public bool TryGetNombre(out string nombre)
		{
			nombre = GetName();
			return true;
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
