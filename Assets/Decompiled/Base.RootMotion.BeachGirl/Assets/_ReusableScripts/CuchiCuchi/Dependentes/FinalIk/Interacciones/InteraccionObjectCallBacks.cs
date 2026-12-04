using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[RequireComponent(typeof(InteractionObjectV2Base))]
	public abstract class InteraccionObjectCallBacks : AplicableBehaviour
	{
		protected InteractionObjectV2Base m_InteractionObject;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentDuration;

		public float currentDuration => m_currentDuration;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionObject = GetComponent<InteractionObjectV2Base>();
			if (m_InteractionObject == null)
			{
				throw new ArgumentNullException("m_InteractionObject", "m_InteractionObject null reference.");
			}
			m_InteractionObject.staring += M_InteractionObject_staring;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_InteractionObject.staring -= M_InteractionObject_staring;
		}

		private void M_InteractionObject_staring(InteractionObjectV2Base arg1, InteractionSystem arg2)
		{
			m_currentDuration = CurrentInteractionObjectDuracion();
			OnStaring(arg2);
		}

		protected float CurrentInteractionObjectDuracion()
		{
			InteractionObject component = GetComponent<InteractionObject>();
			if (component == null)
			{
				throw new ArgumentNullException("io", "io null reference.");
			}
			float num = 0f;
			for (int i = 0; i < component.weightCurves.Length; i++)
			{
				if (component.weightCurves[i].curve.length > 0)
				{
					float time = component.weightCurves[i].curve.keys[component.weightCurves[i].curve.length - 1].time;
					num = Mathf.Clamp(num, time, num);
				}
			}
			return num;
		}

		protected abstract void OnStaring(InteractionSystem interactionSystem);

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Set InteractionObject Eventos",
				playTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			SetCallBacks();
			TValleEditorTools.SetDirty(GetComponent<InteractionObjectV2Base>());
		}

		protected abstract void SetCallBacks();

		protected InteractionObject.InteractionEvent SetCallBack(Action callback, float time)
		{
			InteractionObject.InteractionEvent interactionEvent = null;
			InteractionObject component = GetComponent<InteractionObject>();
			if (component == null)
			{
				return interactionEvent;
			}
			if (callback.Target != this)
			{
				throw new InvalidOperationException();
			}
			string text = callback.Method.Name;
			InteractionObject.InteractionEvent[] events = component.events;
			foreach (InteractionObject.InteractionEvent interactionEvent2 in events)
			{
				if (interactionEvent != null)
				{
					break;
				}
				InteractionObject.Message[] messages = interactionEvent2.messages;
				foreach (InteractionObject.Message message in messages)
				{
					if (message.function == text)
					{
						message.recipient = base.gameObject;
						interactionEvent = interactionEvent2;
						break;
					}
				}
			}
			if (interactionEvent == null)
			{
				interactionEvent = new InteractionObject.InteractionEvent();
				InteractionObject.Message message2 = new InteractionObject.Message();
				message2.function = text;
				message2.recipient = base.gameObject;
				List<InteractionObject.Message> list = ((interactionEvent?.messages == null) ? new List<InteractionObject.Message>() : new List<InteractionObject.Message>(interactionEvent.messages));
				list.Add(message2);
				interactionEvent.messages = list.ToArray();
				List<InteractionObject.InteractionEvent> list2 = ((component.events == null) ? new List<InteractionObject.InteractionEvent>() : new List<InteractionObject.InteractionEvent>(component.events));
				list2.Add(interactionEvent);
				component.events = list2.ToArray();
			}
			interactionEvent.time = time;
			return interactionEvent;
		}
	}
}
